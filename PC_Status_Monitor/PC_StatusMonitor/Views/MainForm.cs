using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PC_StatusMonitor
{
    public partial class MainForm : Form
    {
        private List<PcCardControl> allPcCards = new List<PcCardControl>();
        private bool isMonitoring = false;
        private string _xmlFilePath;

        private NotifyIcon trayIcon;
        private Dictionary<string, bool?> pcStates = new Dictionary<string, bool?>();
        // 사용자가 진짜로 프로그램을 끄려고 하는지(트레이 우클릭->종료) 확인하는 플래그
        private bool isApplicationExiting = false;
        public MainForm(string xmlFilePath)
        {
            InitializeComponent();
            _xmlFilePath = xmlFilePath;

            // 트레이 아이콘 초기화 메서드 호출
            SetupTrayIcon();
        }
        // X 버튼이나 Alt+F4를 눌렀을 때 실행되는 메서드
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1. 진짜 종료(트레이에서 종료 클릭)이거나, 윈도우 시스템 종료 상황일 경우
            if (isApplicationExiting || e.CloseReason == CloseReason.WindowsShutDown)
            {
                // 트레이 아이콘 리소스 해제 후 정상 종료 진행
                if (trayIcon != null)
                {
                    trayIcon.Visible = false;
                    trayIcon.Dispose();
                }
                return;
            }

            // 2. 사용자가 X 버튼(UserClosing)을 눌러서 닫으려 한 경우 -> 종료 취소하고 트레이로 숨김
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // 폼 종료를 취소합니다!
                this.Hide();     // 폼을 작업 표시줄과 화면에서 숨깁니다.
                trayIcon.ShowBalloonTip(2000, "백그라운드 실행", "창이 닫히지 않고 백그라운드에서 모니터링 중입니다.", ToolTipIcon.Info);
            }
        }
        private void SetupTrayIcon()
        {
            trayIcon = new NotifyIcon();
            trayIcon.Icon = SystemIcons.Application;
            trayIcon.Text = "PC Status Monitor (실행 중)";
            trayIcon.Visible = true;

            trayIcon.DoubleClick += (s, e) => RestoreWindow();

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("열기", null, (s, e) => RestoreWindow());
            menu.Items.Add("-");
            menu.Items.Add("종료", null, (s, e) =>
            {
                isApplicationExiting = true;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;

            this.FormClosing += MainForm_FormClosing;
        }
        private void RestoreWindow()
        {
            this.Show(); // 창 다시 보이기
            this.WindowState = FormWindowState.Normal; // 최소화 상태 해제
            this.Activate(); // 창을 최상단으로 포커스
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadXmlAndBuildUI(_xmlFilePath);
        }

        private void LoadXmlAndBuildUI(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath)) return;

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProjectConfig));
                using (StreamReader reader = new StreamReader(xmlFilePath))
                {
                    ProjectConfig data = (ProjectConfig)serializer.Deserialize(reader);
                    BuildKanbanBoard(data);
                    StartMonitoring();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"XML 로드 실패: {ex.Message}");
            }
        }

        private void BuildKanbanBoard(ProjectConfig data)
        {
            mainKanbanLayout.Controls.Clear();
            allPcCards.Clear();
            pcStates.Clear(); // 상태 추적 초기화

            foreach (var group in data.Groups)
            {
                Panel groupContainer = new Panel { Width = 250, Height = mainKanbanLayout.Height - 50, Margin = new Padding(0, 0, 20, 0) };

                Label lblGroupTitle = new Label
                {
                    Text = group.Name,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Dock = DockStyle.Top,
                    Height = 30,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.LightSlateGray,
                    ForeColor = Color.White
                };
                groupContainer.Controls.Add(lblGroupTitle);

                FlowLayoutPanel cardLayout = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.TopDown,
                    AutoScroll = true,
                    WrapContents = false,
                    Padding = new Padding(10, 10, 0, 0),
                    BackColor = Color.WhiteSmoke
                };
                groupContainer.Controls.Add(cardLayout);
                cardLayout.BringToFront();

                foreach (var pc in group.PcNodes)
                {
                    PcCardControl card = new PcCardControl(pc);
                    cardLayout.Controls.Add(card);
                    allPcCards.Add(card);

                    // 초기 상태는 '알 수 없음(null)'으로 세팅
                    pcStates[pc.Name] = null;
                }

                mainKanbanLayout.Controls.Add(groupContainer);
            }
        }

        private async void StartMonitoring()
        {
            isMonitoring = true;

            while (isMonitoring)
            {
                var tasks = new List<Task>();

                foreach (var card in allPcCards)
                {
                    tasks.Add(PingPcAsync(card));
                }

                await Task.WhenAll(tasks);
                await Task.Delay(3000);
            }
        }

        // 기존 PingPcAsync 메서드를 아래 코드로 완전히 교체하세요.

        private async Task PingPcAsync(PcCardControl card)
        {
            bool isCurrentOnline = false;
            long roundtripTime = 0;
            string udpStatusText = "UDP: 설정된 Endpoint 없음";

            // 1. ICMP Ping 체크
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(card.Config.IpAddress, 1000);
                    isCurrentOnline = (reply.Status == IPStatus.Success);
                    roundtripTime = reply.RoundtripTime;
                }
            }
            catch
            {
                isCurrentOnline = false;
            }

            // 2. Unicast UDP 포트 체크 (Ping이 성공했을 때만 시도하여 부하를 줄임)
            if (isCurrentOnline && card.Config.Endpoints.Count > 0)
            {
                var targetEndpoint = card.Config.Endpoints[0];
                int targetPort = targetEndpoint.RecvPort;

                try
                {
                    using (UdpClient udpClient = new UdpClient())
                    {
                        // Unicast 통신을 위해 타겟 IP와 포트로 직접 연결
                        udpClient.Connect(card.Config.IpAddress, targetPort);
                        byte[] dummyPacket = new byte[] { 0xFF }; // 1바이트 더미 데이터

                        await udpClient.SendAsync(dummyPacket, dummyPacket.Length);

                        // 에러 없이 전송되었다면, 일단 수신측에서 패킷 거부는 안 한 상태 (Open 가능성 높음)
                        udpStatusText = $"UDP Port [{targetPort}]: OK";
                    }
                }
                catch (System.Net.Sockets.SocketException)
                {
                    // 대상 PC에서 명시적으로 포트가 닫혀있다고(ICMP Port Unreachable) 응답한 경우
                    udpStatusText = $"UDP Port [{targetPort}]: Closed!";
                }
                catch (Exception ex)
                {
                    // 기타 네트워크 에러
                    udpStatusText = $"UDP: Error ({ex.Message})";
                }
            }
            else if (!isCurrentOnline && card.Config.Endpoints.Count > 0)
            {
                udpStatusText = $"UDP Port [{card.Config.Endpoints[0].RecvPort}]: Unreachable";
            }

            // --- 알림 로직 (상태 변화 감지) ---
            bool? previousState = pcStates[card.Config.Name];

            if (previousState == true && isCurrentOnline == false)
            {
                this.Invoke(new Action(() =>
                {
                    trayIcon.ShowBalloonTip(3000, "장비 연결 끊김!", $"{card.Config.Name} ({card.Config.IpAddress})의 응답이 없습니다.", ToolTipIcon.Error);
                }));
            }

            pcStates[card.Config.Name] = isCurrentOnline;

            // 3. UI 업데이트 (Ping 결과 + UDP 결과)
            card.UpdateStatus(isCurrentOnline, roundtripTime, udpStatusText);
        }
    }
}