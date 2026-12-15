namespace SmileDesk.Forms
{
    partial class PaymentForm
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
            this.grpPayment = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblAmountError = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cboMethod = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblMethodError = new System.Windows.Forms.Label();
            this.lblPaidAt = new System.Windows.Forms.Label();
            this.dtpPaidAt = new System.Windows.Forms.DateTimePicker();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnSave = new ReaLTaiizor.Controls.ParrotButton();
            this.grpPayment.SuspendLayout();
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
            // grpPayment
            //
            this.grpPayment.BackColor = System.Drawing.Color.White;
            this.grpPayment.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpPayment.Controls.Add(this.lblSummary);
            this.grpPayment.Controls.Add(this.lblBalance);
            this.grpPayment.Controls.Add(this.lblAmount);
            this.grpPayment.Controls.Add(this.txtAmount);
            this.grpPayment.Controls.Add(this.lblMethod);
            this.grpPayment.Controls.Add(this.cboMethod);
            this.grpPayment.Controls.Add(this.lblMethodError);
            this.grpPayment.Controls.Add(this.lblAmountError);
            this.grpPayment.Controls.Add(this.lblPaidAt);
            this.grpPayment.Controls.Add(this.dtpPaidAt);
            this.grpPayment.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpPayment.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpPayment.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpPayment.Location = new System.Drawing.Point(20, 56);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.ShowText = true;
            this.grpPayment.Size = new System.Drawing.Size(480, 254);
            this.grpPayment.TabIndex = 0;
            this.grpPayment.TabStop = false;
            this.grpPayment.Text = "Payment";
            this.grpPayment.ThemeColor = System.Drawing.Color.White;
            //
            // lblSummary
            //
            this.lblSummary.BackColor = System.Drawing.Color.White;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblSummary.Location = new System.Drawing.Point(16, 50);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(446, 20);
            this.lblSummary.TabIndex = 10;
            this.lblSummary.Text = "Ayşe Yılmaz · Filling · 15.12.2026 10:30";
            //
            // lblBalance
            //
            this.lblBalance.BackColor = System.Drawing.Color.White;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblBalance.Location = new System.Drawing.Point(16, 72);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(446, 20);
            this.lblBalance.TabIndex = 11;
            this.lblBalance.Text = "Price ₺2,000 · Paid ₺1,200 · Remaining ₺800";
            //
            // lblAmount
            //
            this.lblAmount.AutoSize = true;
            this.lblAmount.BackColor = System.Drawing.Color.White;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblAmount.Location = new System.Drawing.Point(16, 104);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(70, 15);
            this.lblAmount.TabIndex = 12;
            this.lblAmount.Text = "Amount (₺)";
            //
            // txtAmount
            //
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAmount.Location = new System.Drawing.Point(16, 122);
            this.txtAmount.MaxLength = 10;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(215, 30);
            this.txtAmount.TabIndex = 0;
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            //
            // lblAmountError
            //
            this.lblAmountError.BackColor = System.Drawing.Color.White;
            this.lblAmountError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAmountError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblAmountError.Location = new System.Drawing.Point(16, 156);
            this.lblAmountError.Name = "lblAmountError";
            this.lblAmountError.Size = new System.Drawing.Size(446, 15);
            this.lblAmountError.TabIndex = 13;
            this.lblAmountError.Text = "Enter an amount.";
            this.lblAmountError.Visible = false;
            //
            // lblMethod
            //
            this.lblMethod.AutoSize = true;
            this.lblMethod.BackColor = System.Drawing.Color.White;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblMethod.Location = new System.Drawing.Point(247, 104);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(49, 15);
            this.lblMethod.TabIndex = 14;
            this.lblMethod.Text = "Method";
            //
            // cboMethod
            //
            this.cboMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMethod.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboMethod.FormattingEnabled = true;
            this.cboMethod.ItemHeight = 24;
            this.cboMethod.Items.AddRange(new object[] {
            "Cash",
            "Card"});
            this.cboMethod.Location = new System.Drawing.Point(247, 122);
            this.cboMethod.Name = "cboMethod";
            this.cboMethod.Size = new System.Drawing.Size(215, 30);
            this.cboMethod.TabIndex = 1;
            this.cboMethod.SelectedIndexChanged += new System.EventHandler(this.cboMethod_SelectedIndexChanged);
            //
            // lblMethodError
            //
            this.lblMethodError.AutoSize = true;
            this.lblMethodError.BackColor = System.Drawing.Color.White;
            this.lblMethodError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMethodError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblMethodError.Location = new System.Drawing.Point(247, 156);
            this.lblMethodError.Name = "lblMethodError";
            this.lblMethodError.Size = new System.Drawing.Size(130, 13);
            this.lblMethodError.TabIndex = 15;
            this.lblMethodError.Text = "Choose a payment method.";
            this.lblMethodError.Visible = false;
            //
            // lblPaidAt
            //
            this.lblPaidAt.AutoSize = true;
            this.lblPaidAt.BackColor = System.Drawing.Color.White;
            this.lblPaidAt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPaidAt.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPaidAt.Location = new System.Drawing.Point(16, 180);
            this.lblPaidAt.Name = "lblPaidAt";
            this.lblPaidAt.Size = new System.Drawing.Size(45, 15);
            this.lblPaidAt.TabIndex = 16;
            this.lblPaidAt.Text = "Paid at";
            //
            // dtpPaidAt
            //
            this.dtpPaidAt.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpPaidAt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpPaidAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPaidAt.Location = new System.Drawing.Point(16, 198);
            this.dtpPaidAt.Name = "dtpPaidAt";
            this.dtpPaidAt.ShowUpDown = true;
            this.dtpPaidAt.Size = new System.Drawing.Size(215, 30);
            this.dtpPaidAt.TabIndex = 2;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 330);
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
            this.btnSave.Location = new System.Drawing.Point(404, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // PaymentForm
            //
            this.AcceptButton = this.btnSave;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 382);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpPayment);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "PaymentForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Add payment";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpPayment;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblAmount;
        private ReaLTaiizor.Controls.MetroTextBox txtAmount;
        private System.Windows.Forms.Label lblAmountError;
        private System.Windows.Forms.Label lblMethod;
        private ReaLTaiizor.Controls.MetroComboBox cboMethod;
        private System.Windows.Forms.Label lblMethodError;
        private System.Windows.Forms.Label lblPaidAt;
        private System.Windows.Forms.DateTimePicker dtpPaidAt;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnSave;
    }
}
