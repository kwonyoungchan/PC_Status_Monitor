using System;
using System.IO;
using System.Windows.Forms;

namespace PC_StatusMonitor
{
    public partial class StartupForm : Form
    {
        // Program.cs 로 경로를 전달하기 위한 프로퍼티 추가
        public string SelectedFilePath { get; private set; }

        public StartupForm()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML 파일 (*.xml)|*.xml|모든 파일 (*.*)|*.*";
                ofd.Title = "설정 파일 열기";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string selectedPath = txtFilePath.Text;

            if (string.IsNullOrWhiteSpace(selectedPath) || !File.Exists(selectedPath))
            {
                MessageBox.Show("유효한 XML 파일을 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. 선택한 경로를 프로퍼티에 저장
            this.SelectedFilePath = selectedPath;

            // 2. 이 폼의 결과를 OK로 설정하고 폼을 닫음 (Program.cs로 제어권이 넘어감)
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}