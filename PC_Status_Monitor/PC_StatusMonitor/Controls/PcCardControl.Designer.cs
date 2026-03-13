namespace PC_StatusMonitor
{
    partial class PcCardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblIp = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblUdp = new System.Windows.Forms.Label(); // UDP 라벨 추가
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(10, 10);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(65, 19);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "PC Name";
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.ForeColor = System.Drawing.Color.Gray;
            this.lblIp.Location = new System.Drawing.Point(10, 35);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(17, 12);
            this.lblIp.TabIndex = 1;
            this.lblIp.Text = "IP:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 55);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 12);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "대기 중...";
            // lblUdp 설정
            this.lblUdp.AutoSize = true;
            this.lblUdp.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUdp.ForeColor = System.Drawing.Color.DimGray;
            this.lblUdp.Location = new System.Drawing.Point(10, 75); // Ping 상태 아래에 배치
            this.lblUdp.Name = "lblUdp";
            this.lblUdp.Text = "UDP: 대기 중...";

            // 컨트롤 크기 증가 (80 -> 100)
            this.Size = new System.Drawing.Size(220, 100);
            this.Controls.Add(this.lblUdp);
            // 
            // PcCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblIp);
            this.Controls.Add(this.lblName);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 10);
            this.Name = "PcCardControl";
            this.Size = new System.Drawing.Size(220, 80);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblUdp; // UDP 상태 표시용 라벨
    }
}