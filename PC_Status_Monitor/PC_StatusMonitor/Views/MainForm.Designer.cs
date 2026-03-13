namespace PC_StatusMonitor
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.mainKanbanLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // mainKanbanLayout
            // 
            this.mainKanbanLayout.AutoScroll = true;
            this.mainKanbanLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainKanbanLayout.Location = new System.Drawing.Point(0, 0);
            this.mainKanbanLayout.Name = "mainKanbanLayout";
            this.mainKanbanLayout.Padding = new System.Windows.Forms.Padding(20);
            this.mainKanbanLayout.Size = new System.Drawing.Size(1000, 600);
            this.mainKanbanLayout.TabIndex = 0;
            this.mainKanbanLayout.WrapContents = false; // 세로로 떨어지지 않고 가로 스크롤 생성
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.mainKanbanLayout);
            this.Name = "MainForm";
            this.Text = "PC Status Monitor (Kanban)";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel mainKanbanLayout;
    }
}