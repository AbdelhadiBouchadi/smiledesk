namespace SmileDesk.Forms
{
    partial class ExportForm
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
            this.controlBox = new ReaLTaiizor.Controls.MetroControlBox();
            this.grpRange = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblRangeError = new System.Windows.Forms.Label();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnExport = new ReaLTaiizor.Controls.ParrotButton();
            this.grpRange.SuspendLayout();
            this.SuspendLayout();
            //
            // controlBox
            //
            this.controlBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.controlBox.BackColor = System.Drawing.Color.White;
            this.controlBox.CloseHoverBackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.controlBox.CloseHoverForeColor = System.Drawing.Color.White;
            this.controlBox.CloseNormalForeColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.controlBox.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            this.controlBox.DisabledForeColor = System.Drawing.Color.White;
            this.controlBox.IsDerivedStyle = false;
            this.controlBox.Location = new System.Drawing.Point(412, 5);
            this.controlBox.MaximizeBox = false;
            this.controlBox.MaximizeHoverBackColor = System.Drawing.Color.White;
            this.controlBox.MaximizeHoverForeColor = System.Drawing.Color.White;
            this.controlBox.MaximizeNormalForeColor = System.Drawing.Color.White;
            this.controlBox.MinimizeBox = false;
            this.controlBox.MinimizeHoverBackColor = System.Drawing.Color.White;
            this.controlBox.MinimizeHoverForeColor = System.Drawing.Color.White;
            this.controlBox.MinimizeNormalForeColor = System.Drawing.Color.White;
            this.controlBox.Name = "controlBox";
            this.controlBox.Size = new System.Drawing.Size(100, 25);
            this.controlBox.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.controlBox.TabIndex = 20;
            this.controlBox.TabStop = false;
            //
            // grpRange
            //
            this.grpRange.BackColor = System.Drawing.Color.White;
            this.grpRange.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpRange.Controls.Add(this.lblFrom);
            this.grpRange.Controls.Add(this.dtpFrom);
            this.grpRange.Controls.Add(this.lblTo);
            this.grpRange.Controls.Add(this.dtpTo);
            this.grpRange.Controls.Add(this.lblRangeError);
            this.grpRange.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpRange.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpRange.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpRange.Location = new System.Drawing.Point(20, 56);
            this.grpRange.Name = "grpRange";
            this.grpRange.ShowText = true;
            this.grpRange.Size = new System.Drawing.Size(480, 130);
            this.grpRange.TabIndex = 0;
            this.grpRange.TabStop = false;
            this.grpRange.Text = "Date range";
            this.grpRange.ThemeColor = System.Drawing.Color.White;
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.Color.White;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblFrom.Location = new System.Drawing.Point(16, 50);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(35, 15);
            this.lblFrom.TabIndex = 10;
            this.lblFrom.Text = "From";
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "dd.MM.yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(16, 68);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(215, 30);
            this.dtpFrom.TabIndex = 0;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.dtpRange_ValueChanged);
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.White;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblTo.Location = new System.Drawing.Point(247, 50);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(19, 15);
            this.lblTo.TabIndex = 11;
            this.lblTo.Text = "To";
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "dd.MM.yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(247, 68);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(215, 30);
            this.dtpTo.TabIndex = 1;
            this.dtpTo.ValueChanged += new System.EventHandler(this.dtpRange_ValueChanged);
            //
            // lblRangeError
            //
            this.lblRangeError.BackColor = System.Drawing.Color.White;
            this.lblRangeError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblRangeError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblRangeError.Location = new System.Drawing.Point(16, 102);
            this.lblRangeError.Name = "lblRangeError";
            this.lblRangeError.Size = new System.Drawing.Size(446, 15);
            this.lblRangeError.TabIndex = 12;
            this.lblRangeError.Text = "The start date can't be after the end date.";
            this.lblRangeError.Visible = false;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 206);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnExport
            //
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnExport.ButtonText = "Export";
            this.btnExport.CornerRadius = 6;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnExport.Location = new System.Drawing.Point(404, 206);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(96, 32);
            this.btnExport.TabIndex = 2;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // ExportForm
            //
            this.AcceptButton = this.btnExport;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 258);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpRange);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnExport);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "ExportForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Export payments";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.grpRange.ResumeLayout(false);
            this.grpRange.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpRange;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblRangeError;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnExport;
    }
}
