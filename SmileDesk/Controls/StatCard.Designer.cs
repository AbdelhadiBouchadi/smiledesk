namespace SmileDesk.Controls
{
    partial class StatCard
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(29, 15);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Title";
            //
            // lblValue
            //
            this.lblValue.AutoSize = true;
            this.lblValue.BackColor = System.Drawing.Color.White;
            this.lblValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F);
            this.lblValue.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblValue.Location = new System.Drawing.Point(14, 34);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(30, 37);
            this.lblValue.TabIndex = 1;
            this.lblValue.Text = "0";
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.BackColor = System.Drawing.Color.White;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblHint.Location = new System.Drawing.Point(16, 74);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(26, 13);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Hint";
            //
            // StatCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.lblHint);
            this.Name = "StatCard";
            this.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.Size = new System.Drawing.Size(240, 104);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.Label lblHint;
    }
}
