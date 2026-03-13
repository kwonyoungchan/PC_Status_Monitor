using System;
using System.Windows.Forms;

namespace PC_StatusMonitor
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string configPath = string.Empty;

            // 1. StartupForm을 먼저 다이얼로그로 띄웁니다.
            using (StartupForm startupForm = new StartupForm())
            {
                // 사용자가 '모니터링 시작' 버튼을 눌러 DialogResult.OK가 반환되면
                if (startupForm.ShowDialog() == DialogResult.OK)
                {
                    // StartupForm에서 선택한 파일 경로를 가져옵니다.
                    configPath = startupForm.SelectedFilePath;
                }
            }

            // 2. 경로가 정상적으로 전달되었다면, MainForm을 프로그램의 '진짜 메인 루프'로 실행합니다.
            if (!string.IsNullOrEmpty(configPath))
            {
                // Application.Run으로 띄워야 this.Hide()를 해도 프로그램이 안 꺼집니다!
                Application.Run(new MainForm(configPath));
            }
        }
    }
}