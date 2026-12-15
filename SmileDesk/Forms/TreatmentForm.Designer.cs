namespace SmileDesk.Forms
{
    partial class TreatmentForm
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
            this.grpTreatment = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblNameError = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblPriceError = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cboDuration = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblDurationError = new System.Windows.Forms.Label();
            this.lblPriceHint = new System.Windows.Forms.Label();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnSave = new ReaLTaiizor.Controls.ParrotButton();
            this.grpTreatment.SuspendLayout();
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
            // grpTreatment
            //
            this.grpTreatment.BackColor = System.Drawing.Color.White;
            this.grpTreatment.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpTreatment.Controls.Add(this.lblName);
            this.grpTreatment.Controls.Add(this.txtName);
            this.grpTreatment.Controls.Add(this.lblNameError);
            this.grpTreatment.Controls.Add(this.lblPrice);
            this.grpTreatment.Controls.Add(this.txtPrice);
            this.grpTreatment.Controls.Add(this.lblPriceError);
            this.grpTreatment.Controls.Add(this.lblDuration);
            this.grpTreatment.Controls.Add(this.cboDuration);
            this.grpTreatment.Controls.Add(this.lblDurationError);
            this.grpTreatment.Controls.Add(this.lblPriceHint);
            this.grpTreatment.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpTreatment.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpTreatment.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpTreatment.Location = new System.Drawing.Point(20, 56);
            this.grpTreatment.Name = "grpTreatment";
            this.grpTreatment.ShowText = true;
            this.grpTreatment.Size = new System.Drawing.Size(480, 214);
            this.grpTreatment.TabIndex = 0;
            this.grpTreatment.TabStop = false;
            this.grpTreatment.Text = "Treatment";
            this.grpTreatment.ThemeColor = System.Drawing.Color.White;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblName.Location = new System.Drawing.Point(16, 50);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 15);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "Name";
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtName.Location = new System.Drawing.Point(16, 68);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(446, 30);
            this.txtName.TabIndex = 0;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            //
            // lblNameError
            //
            this.lblNameError.AutoSize = true;
            this.lblNameError.BackColor = System.Drawing.Color.White;
            this.lblNameError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNameError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblNameError.Location = new System.Drawing.Point(16, 100);
            this.lblNameError.Name = "lblNameError";
            this.lblNameError.Size = new System.Drawing.Size(140, 13);
            this.lblNameError.TabIndex = 11;
            this.lblNameError.Text = "Enter the treatment name.";
            this.lblNameError.Visible = false;
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.White;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPrice.Location = new System.Drawing.Point(16, 124);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(55, 15);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "Price (₺)";
            //
            // txtPrice
            //
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtPrice.Location = new System.Drawing.Point(16, 142);
            this.txtPrice.MaxLength = 10;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(215, 30);
            this.txtPrice.TabIndex = 1;
            this.txtPrice.TextChanged += new System.EventHandler(this.txtPrice_TextChanged);
            //
            // lblPriceError
            //
            this.lblPriceError.AutoSize = true;
            this.lblPriceError.BackColor = System.Drawing.Color.White;
            this.lblPriceError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPriceError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblPriceError.Location = new System.Drawing.Point(16, 176);
            this.lblPriceError.Name = "lblPriceError";
            this.lblPriceError.Size = new System.Drawing.Size(70, 13);
            this.lblPriceError.TabIndex = 13;
            this.lblPriceError.Text = "Enter a price.";
            this.lblPriceError.Visible = false;
            //
            // lblDuration
            //
            this.lblDuration.AutoSize = true;
            this.lblDuration.BackColor = System.Drawing.Color.White;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDuration.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblDuration.Location = new System.Drawing.Point(247, 124);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(54, 15);
            this.lblDuration.TabIndex = 14;
            this.lblDuration.Text = "Duration";
            //
            // cboDuration
            //
            this.cboDuration.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDuration.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboDuration.FormattingEnabled = true;
            this.cboDuration.ItemHeight = 24;
            this.cboDuration.Items.AddRange(new object[] {
            "15 min",
            "30 min",
            "45 min",
            "60 min",
            "75 min",
            "90 min",
            "105 min",
            "120 min"});
            this.cboDuration.Location = new System.Drawing.Point(247, 142);
            this.cboDuration.Name = "cboDuration";
            this.cboDuration.Size = new System.Drawing.Size(215, 30);
            this.cboDuration.TabIndex = 2;
            this.cboDuration.SelectedIndexChanged += new System.EventHandler(this.cboDuration_SelectedIndexChanged);
            //
            // lblDurationError
            //
            this.lblDurationError.AutoSize = true;
            this.lblDurationError.BackColor = System.Drawing.Color.White;
            this.lblDurationError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDurationError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblDurationError.Location = new System.Drawing.Point(247, 176);
            this.lblDurationError.Name = "lblDurationError";
            this.lblDurationError.Size = new System.Drawing.Size(100, 13);
            this.lblDurationError.TabIndex = 15;
            this.lblDurationError.Text = "Choose a duration.";
            this.lblDurationError.Visible = false;
            //
            // lblPriceHint
            //
            this.lblPriceHint.BackColor = System.Drawing.Color.White;
            this.lblPriceHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPriceHint.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblPriceHint.Location = new System.Drawing.Point(16, 192);
            this.lblPriceHint.Name = "lblPriceHint";
            this.lblPriceHint.Size = new System.Drawing.Size(446, 15);
            this.lblPriceHint.TabIndex = 16;
            this.lblPriceHint.Text = "Changing the price doesn't change appointments already booked.";
            this.lblPriceHint.Visible = false;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 282);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnSave.ButtonText = "Save";
            this.btnSave.CornerRadius = 6;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnSave.Location = new System.Drawing.Point(404, 282);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // TreatmentForm
            //
            this.AcceptButton = this.btnSave;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 334);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpTreatment);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "TreatmentForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Add treatment";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.TreatmentForm_Load);
            this.grpTreatment.ResumeLayout(false);
            this.grpTreatment.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpTreatment;
        private System.Windows.Forms.Label lblName;
        private ReaLTaiizor.Controls.MetroTextBox txtName;
        private System.Windows.Forms.Label lblNameError;
        private System.Windows.Forms.Label lblPrice;
        private ReaLTaiizor.Controls.MetroTextBox txtPrice;
        private System.Windows.Forms.Label lblPriceError;
        private System.Windows.Forms.Label lblDuration;
        private ReaLTaiizor.Controls.MetroComboBox cboDuration;
        private System.Windows.Forms.Label lblDurationError;
        private System.Windows.Forms.Label lblPriceHint;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnSave;
    }
}
