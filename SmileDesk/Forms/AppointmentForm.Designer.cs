namespace SmileDesk.Forms
{
    partial class AppointmentForm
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
            this.grpAppointment = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cboPatient = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblPatientError = new System.Windows.Forms.Label();
            this.lblTreatment = new System.Windows.Forms.Label();
            this.lblTreatmentInfo = new System.Windows.Forms.Label();
            this.cboTreatment = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblTreatmentError = new System.Windows.Forms.Label();
            this.lblStartsAt = new System.Windows.Forms.Label();
            this.dtpStartsAt = new System.Windows.Forms.DateTimePicker();
            this.lblStartsAtError = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new ReaLTaiizor.Controls.MetroTextBox();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnSave = new ReaLTaiizor.Controls.ParrotButton();
            this.grpAppointment.SuspendLayout();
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
            // grpAppointment
            //
            this.grpAppointment.BackColor = System.Drawing.Color.White;
            this.grpAppointment.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpAppointment.Controls.Add(this.lblPatient);
            this.grpAppointment.Controls.Add(this.cboPatient);
            this.grpAppointment.Controls.Add(this.lblPatientError);
            this.grpAppointment.Controls.Add(this.lblTreatment);
            this.grpAppointment.Controls.Add(this.lblTreatmentInfo);
            this.grpAppointment.Controls.Add(this.cboTreatment);
            this.grpAppointment.Controls.Add(this.lblTreatmentError);
            this.grpAppointment.Controls.Add(this.lblStartsAt);
            this.grpAppointment.Controls.Add(this.dtpStartsAt);
            this.grpAppointment.Controls.Add(this.lblStartsAtError);
            this.grpAppointment.Controls.Add(this.lblStatus);
            this.grpAppointment.Controls.Add(this.cboStatus);
            this.grpAppointment.Controls.Add(this.lblNotes);
            this.grpAppointment.Controls.Add(this.txtNotes);
            this.grpAppointment.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpAppointment.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpAppointment.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpAppointment.Location = new System.Drawing.Point(20, 56);
            this.grpAppointment.Name = "grpAppointment";
            this.grpAppointment.ShowText = true;
            this.grpAppointment.Size = new System.Drawing.Size(480, 362);
            this.grpAppointment.TabIndex = 0;
            this.grpAppointment.TabStop = false;
            this.grpAppointment.Text = "Appointment";
            this.grpAppointment.ThemeColor = System.Drawing.Color.White;
            //
            // lblPatient
            //
            this.lblPatient.AutoSize = true;
            this.lblPatient.BackColor = System.Drawing.Color.White;
            this.lblPatient.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPatient.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPatient.Location = new System.Drawing.Point(16, 50);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(45, 15);
            this.lblPatient.TabIndex = 10;
            this.lblPatient.Text = "Patient";
            //
            // cboPatient
            //
            this.cboPatient.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPatient.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboPatient.FormattingEnabled = true;
            this.cboPatient.ItemHeight = 24;
            this.cboPatient.Location = new System.Drawing.Point(16, 68);
            this.cboPatient.Name = "cboPatient";
            this.cboPatient.Size = new System.Drawing.Size(446, 30);
            this.cboPatient.TabIndex = 0;
            this.cboPatient.SelectedIndexChanged += new System.EventHandler(this.cboPatient_SelectedIndexChanged);
            //
            // lblPatientError
            //
            this.lblPatientError.AutoSize = true;
            this.lblPatientError.BackColor = System.Drawing.Color.White;
            this.lblPatientError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPatientError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblPatientError.Location = new System.Drawing.Point(16, 100);
            this.lblPatientError.Name = "lblPatientError";
            this.lblPatientError.Size = new System.Drawing.Size(92, 13);
            this.lblPatientError.TabIndex = 11;
            this.lblPatientError.Text = "Choose a patient.";
            this.lblPatientError.Visible = false;
            //
            // lblTreatment
            //
            this.lblTreatment.AutoSize = true;
            this.lblTreatment.BackColor = System.Drawing.Color.White;
            this.lblTreatment.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTreatment.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblTreatment.Location = new System.Drawing.Point(16, 124);
            this.lblTreatment.Name = "lblTreatment";
            this.lblTreatment.Size = new System.Drawing.Size(61, 15);
            this.lblTreatment.TabIndex = 12;
            this.lblTreatment.Text = "Treatment";
            //
            // lblTreatmentInfo
            //
            this.lblTreatmentInfo.BackColor = System.Drawing.Color.White;
            this.lblTreatmentInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblTreatmentInfo.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblTreatmentInfo.Location = new System.Drawing.Point(262, 124);
            this.lblTreatmentInfo.Name = "lblTreatmentInfo";
            this.lblTreatmentInfo.Size = new System.Drawing.Size(200, 15);
            this.lblTreatmentInfo.TabIndex = 13;
            this.lblTreatmentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboTreatment
            //
            this.cboTreatment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboTreatment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTreatment.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboTreatment.FormattingEnabled = true;
            this.cboTreatment.ItemHeight = 24;
            this.cboTreatment.Location = new System.Drawing.Point(16, 142);
            this.cboTreatment.Name = "cboTreatment";
            this.cboTreatment.Size = new System.Drawing.Size(446, 30);
            this.cboTreatment.TabIndex = 1;
            this.cboTreatment.SelectedIndexChanged += new System.EventHandler(this.cboTreatment_SelectedIndexChanged);
            //
            // lblTreatmentError
            //
            this.lblTreatmentError.AutoSize = true;
            this.lblTreatmentError.BackColor = System.Drawing.Color.White;
            this.lblTreatmentError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblTreatmentError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblTreatmentError.Location = new System.Drawing.Point(16, 176);
            this.lblTreatmentError.Name = "lblTreatmentError";
            this.lblTreatmentError.Size = new System.Drawing.Size(104, 13);
            this.lblTreatmentError.TabIndex = 14;
            this.lblTreatmentError.Text = "Choose a treatment.";
            this.lblTreatmentError.Visible = false;
            //
            // lblStartsAt
            //
            this.lblStartsAt.AutoSize = true;
            this.lblStartsAt.BackColor = System.Drawing.Color.White;
            this.lblStartsAt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStartsAt.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblStartsAt.Location = new System.Drawing.Point(16, 200);
            this.lblStartsAt.Name = "lblStartsAt";
            this.lblStartsAt.Size = new System.Drawing.Size(52, 15);
            this.lblStartsAt.TabIndex = 15;
            this.lblStartsAt.Text = "Starts at";
            //
            // dtpStartsAt
            //
            this.dtpStartsAt.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpStartsAt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpStartsAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartsAt.Location = new System.Drawing.Point(16, 218);
            this.dtpStartsAt.Name = "dtpStartsAt";
            this.dtpStartsAt.ShowUpDown = true;
            this.dtpStartsAt.Size = new System.Drawing.Size(215, 30);
            this.dtpStartsAt.TabIndex = 2;
            this.dtpStartsAt.ValueChanged += new System.EventHandler(this.dtpStartsAt_ValueChanged);
            //
            // lblStartsAtError
            //
            this.lblStartsAtError.BackColor = System.Drawing.Color.White;
            this.lblStartsAtError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblStartsAtError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblStartsAtError.Location = new System.Drawing.Point(16, 252);
            this.lblStartsAtError.Name = "lblStartsAtError";
            this.lblStartsAtError.Size = new System.Drawing.Size(446, 15);
            this.lblStartsAtError.TabIndex = 16;
            this.lblStartsAtError.Text = "This time overlaps another appointment.";
            this.lblStartsAtError.Visible = false;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.White;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblStatus.Location = new System.Drawing.Point(247, 200);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 15);
            this.lblStatus.TabIndex = 17;
            this.lblStatus.Text = "Status";
            //
            // cboStatus
            //
            this.cboStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.ItemHeight = 24;
            this.cboStatus.Items.AddRange(new object[] {
            "Scheduled",
            "Done",
            "Cancelled"});
            this.cboStatus.Location = new System.Drawing.Point(247, 218);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(215, 30);
            this.cboStatus.TabIndex = 3;
            //
            // lblNotes
            //
            this.lblNotes.AutoSize = true;
            this.lblNotes.BackColor = System.Drawing.Color.White;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblNotes.Location = new System.Drawing.Point(16, 276);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(39, 15);
            this.lblNotes.TabIndex = 18;
            this.lblNotes.Text = "Notes";
            //
            // txtNotes
            //
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtNotes.Location = new System.Drawing.Point(16, 294);
            this.txtNotes.MaxLength = 200;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(446, 52);
            this.txtNotes.TabIndex = 4;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 438);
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
            this.btnSave.Location = new System.Drawing.Point(404, 438);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // AppointmentForm
            //
            this.AcceptButton = this.btnSave;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 490);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpAppointment);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "AppointmentForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Book appointment";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.AppointmentForm_Load);
            this.grpAppointment.ResumeLayout(false);
            this.grpAppointment.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpAppointment;
        private System.Windows.Forms.Label lblPatient;
        private ReaLTaiizor.Controls.MetroComboBox cboPatient;
        private System.Windows.Forms.Label lblPatientError;
        private System.Windows.Forms.Label lblTreatment;
        private System.Windows.Forms.Label lblTreatmentInfo;
        private ReaLTaiizor.Controls.MetroComboBox cboTreatment;
        private System.Windows.Forms.Label lblTreatmentError;
        private System.Windows.Forms.Label lblStartsAt;
        private System.Windows.Forms.DateTimePicker dtpStartsAt;
        private System.Windows.Forms.Label lblStartsAtError;
        private System.Windows.Forms.Label lblStatus;
        private ReaLTaiizor.Controls.MetroComboBox cboStatus;
        private System.Windows.Forms.Label lblNotes;
        private ReaLTaiizor.Controls.MetroTextBox txtNotes;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnSave;
    }
}
