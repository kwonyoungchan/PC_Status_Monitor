using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_StatusMonitor
{
    public partial class PcCardControl : UserControl
    {
        // PcConfig를 PcNode로 변경
        public PcNode Config { get; private set; }

        public PcCardControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        // 매개변수 타입을 PcNode로 변경
        public PcCardControl(PcNode config) : this()
        {
            this.Config = config;
            // Config.PcName 대신 Config.Name 사용
            lblName.Text = Config.Name;
            lblIp.Text = $"IP: {Config.IpAddress}";
        }

        // Ping 결과를 받아 UI를 업데이트 (크로스 스레드 대응)
        public void UpdateStatus(bool isOnline, long roundtripTime, string udpStatusText)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateStatus(isOnline, roundtripTime, udpStatusText)));
                return;
            }

            if (isOnline)
            {
                this.BackColor = Color.LightGreen;
                lblStatus.Text = $"Ping: Online ({roundtripTime}ms)";
                lblStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                this.BackColor = Color.LightCoral;
                lblStatus.Text = "Ping: Timeout";
                lblStatus.ForeColor = Color.DarkRed;
            }

            // UDP 텍스트 업데이트
            lblUdp.Text = udpStatusText;
        }
    }
}