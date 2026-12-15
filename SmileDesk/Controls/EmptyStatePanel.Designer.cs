namespace SmileDesk.Controls
{
    partial class EmptyStatePanel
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
            this.pnlInner = new System.Windows.Forms.Panel();
            this.picEmpty = new System.Windows.Forms.PictureBox();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.lblEmptyText = new System.Windows.Forms.Label();
            this.btnEmptyAction = new ReaLTaiizor.Controls.ParrotButton();
            this.pnlInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpty)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlInner
            // 
            this.pnlInner.BackColor = System.Drawing.Color.White;
            this.pnlInner.Controls.Add(this.picEmpty);
            this.pnlInner.Controls.Add(this.lblEmptyTitle);
            this.pnlInner.Controls.Add(this.lblEmptyText);
            this.pnlInner.Controls.Add(this.btnEmptyAction);
            this.pnlInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInner.Location = new System.Drawing.Point(1, 1);
            this.pnlInner.Name = "pnlInner";
            this.pnlInner.Size = new System.Drawing.Size(562, 260);
            this.pnlInner.TabIndex = 0;
            this.pnlInner.Resize += new System.EventHandler(this.pnlInner_Resize);
            // 
            // picEmpty
            // 
            this.picEmpty.BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.picEmpty.Image = global::SmileDesk.Properties.Resources.empty_search;
            this.picEmpty.Location = new System.Drawing.Point(257, 55);
            this.picEmpty.Name = "picEmpty";
            this.picEmpty.Size = new System.Drawing.Size(48, 48);
            this.picEmpty.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picEmpty.TabIndex = 0;
            this.picEmpty.TabStop = false;
            // 
            // lblEmptyTitle
            // 
            this.lblEmptyTitle.AutoSize = true;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblEmptyTitle.Location = new System.Drawing.Point(226, 116);
            this.lblEmptyTitle.Name = "lblEmptyTitle";
            this.lblEmptyTitle.Size = new System.Drawing.Size(110, 21);
            this.lblEmptyTitle.TabIndex = 1;
            this.lblEmptyTitle.Text = "No matches";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmptyText
            // 
            this.lblEmptyText.AutoSize = true;
            this.lblEmptyText.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblEmptyText.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblEmptyText.Location = new System.Drawing.Point(196, 142);
            this.lblEmptyText.Name = "lblEmptyText";
            this.lblEmptyText.Size = new System.Drawing.Size(170, 17);
            this.lblEmptyText.TabIndex = 2;
            this.lblEmptyText.Text = "Check the spelling.";
            this.lblEmptyText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEmptyAction
            // 
            this.btnEmptyAction.BackColor = System.Drawing.Color.White;
            this.btnEmptyAction.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnEmptyAction.ButtonText = "Clear search";
            this.btnEmptyAction.CornerRadius = 6;
            this.btnEmptyAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyAction.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnEmptyAction.Location = new System.Drawing.Point(221, 174);
            this.btnEmptyAction.Name = "btnEmptyAction";
            this.btnEmptyAction.Size = new System.Drawing.Size(120, 32);
            this.btnEmptyAction.TabIndex = 3;
            this.btnEmptyAction.Click += new System.EventHandler(this.btnEmptyAction_Click);
            // 
            // EmptyStatePanel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.Controls.Add(this.pnlInner);
            this.Name = "EmptyStatePanel";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(564, 262);
            this.pnlInner.ResumeLayout(false);
            this.pnlInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpty)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlInner;
        private System.Windows.Forms.PictureBox picEmpty;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptyText;
        private ReaLTaiizor.Controls.ParrotButton btnEmptyAction;
    }
}
