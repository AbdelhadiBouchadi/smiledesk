namespace SmileDesk.Controls
{
    partial class PlaceholderControl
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

        private void InitializeComponent()
        {
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(70, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Page";
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 32);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(226, 17);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "This page is built in a later step.";
            // 
            // PlaceholderControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblPageSubtitle);
            this.Name = "PlaceholderControl";
            this.Size = new System.Drawing.Size(1006, 686);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
    }
}
