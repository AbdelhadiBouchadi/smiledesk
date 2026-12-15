namespace SmileDesk.Forms
{
    partial class PatientForm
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
            this.grpContact = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblFullNameError = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblPhoneError = new System.Windows.Forms.Label();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this.rdoMale = new ReaLTaiizor.Controls.HopeRadioButton();
            this.rdoFemale = new ReaLTaiizor.Controls.HopeRadioButton();
            this.grpMedical = new ReaLTaiizor.Controls.HopeGroupBox();
            this.chkHasAllergy = new ReaLTaiizor.Controls.HopeCheckBox();
            this.lblAllergyNotes = new System.Windows.Forms.Label();
            this.txtAllergyNotes = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblAllergyNotesError = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new ReaLTaiizor.Controls.MetroTextBox();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnSave = new ReaLTaiizor.Controls.ParrotButton();
            this.grpContact.SuspendLayout();
            this.grpMedical.SuspendLayout();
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
            // grpContact
            //
            this.grpContact.BackColor = System.Drawing.Color.White;
            this.grpContact.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpContact.Controls.Add(this.lblFullName);
            this.grpContact.Controls.Add(this.txtFullName);
            this.grpContact.Controls.Add(this.lblFullNameError);
            this.grpContact.Controls.Add(this.lblPhone);
            this.grpContact.Controls.Add(this.txtPhone);
            this.grpContact.Controls.Add(this.lblPhoneError);
            this.grpContact.Controls.Add(this.lblBirthDate);
            this.grpContact.Controls.Add(this.dtpBirthDate);
            this.grpContact.Controls.Add(this.lblGender);
            this.grpContact.Controls.Add(this.rdoMale);
            this.grpContact.Controls.Add(this.rdoFemale);
            this.grpContact.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpContact.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpContact.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpContact.Location = new System.Drawing.Point(20, 56);
            this.grpContact.Name = "grpContact";
            this.grpContact.ShowText = true;
            this.grpContact.Size = new System.Drawing.Size(480, 256);
            this.grpContact.TabIndex = 0;
            this.grpContact.TabStop = false;
            this.grpContact.Text = "Contact";
            this.grpContact.ThemeColor = System.Drawing.Color.White;
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.BackColor = System.Drawing.Color.White;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblFullName.Location = new System.Drawing.Point(16, 50);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(60, 15);
            this.lblFullName.TabIndex = 10;
            this.lblFullName.Text = "Full name";
            //
            // txtFullName
            //
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtFullName.Location = new System.Drawing.Point(16, 68);
            this.txtFullName.MaxLength = 80;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(446, 30);
            this.txtFullName.TabIndex = 0;
            this.txtFullName.TextChanged += new System.EventHandler(this.txtFullName_TextChanged);
            //
            // lblFullNameError
            //
            this.lblFullNameError.AutoSize = true;
            this.lblFullNameError.BackColor = System.Drawing.Color.White;
            this.lblFullNameError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFullNameError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblFullNameError.Location = new System.Drawing.Point(16, 100);
            this.lblFullNameError.Name = "lblFullNameError";
            this.lblFullNameError.Size = new System.Drawing.Size(150, 13);
            this.lblFullNameError.TabIndex = 11;
            this.lblFullNameError.Text = "Enter the patient's full name.";
            this.lblFullNameError.Visible = false;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.White;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPhone.Location = new System.Drawing.Point(16, 124);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(40, 15);
            this.lblPhone.TabIndex = 12;
            this.lblPhone.Text = "Phone";
            //
            // txtPhone
            //
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtPhone.Location = new System.Drawing.Point(16, 142);
            this.txtPhone.MaxLength = 15;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(215, 30);
            this.txtPhone.TabIndex = 1;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            //
            // lblPhoneError
            //
            this.lblPhoneError.AutoSize = true;
            this.lblPhoneError.BackColor = System.Drawing.Color.White;
            this.lblPhoneError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPhoneError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblPhoneError.Location = new System.Drawing.Point(16, 176);
            this.lblPhoneError.Name = "lblPhoneError";
            this.lblPhoneError.Size = new System.Drawing.Size(110, 13);
            this.lblPhoneError.TabIndex = 13;
            this.lblPhoneError.Text = "Enter a phone number.";
            this.lblPhoneError.Visible = false;
            //
            // lblBirthDate
            //
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.BackColor = System.Drawing.Color.White;
            this.lblBirthDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblBirthDate.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblBirthDate.Location = new System.Drawing.Point(247, 124);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(63, 15);
            this.lblBirthDate.TabIndex = 14;
            this.lblBirthDate.Text = "Birth date";
            //
            // dtpBirthDate
            //
            this.dtpBirthDate.CustomFormat = "dd.MM.yyyy";
            this.dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthDate.Location = new System.Drawing.Point(247, 142);
            this.dtpBirthDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(215, 30);
            this.dtpBirthDate.TabIndex = 2;
            //
            // lblGender
            //
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.White;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblGender.Location = new System.Drawing.Point(16, 200);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(46, 15);
            this.lblGender.TabIndex = 15;
            this.lblGender.Text = "Gender";
            //
            // rdoMale
            //
            this.rdoMale.BackColor = System.Drawing.Color.White;
            this.rdoMale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoMale.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rdoMale.Location = new System.Drawing.Point(16, 220);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(72, 20);
            this.rdoMale.TabIndex = 3;
            this.rdoMale.Text = "Male";
            //
            // rdoFemale
            //
            this.rdoFemale.BackColor = System.Drawing.Color.White;
            this.rdoFemale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoFemale.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rdoFemale.Location = new System.Drawing.Point(96, 220);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(88, 20);
            this.rdoFemale.TabIndex = 4;
            this.rdoFemale.Text = "Female";
            //
            // grpMedical
            //
            this.grpMedical.BackColor = System.Drawing.Color.White;
            this.grpMedical.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpMedical.Controls.Add(this.chkHasAllergy);
            this.grpMedical.Controls.Add(this.lblAllergyNotes);
            this.grpMedical.Controls.Add(this.txtAllergyNotes);
            this.grpMedical.Controls.Add(this.lblAllergyNotesError);
            this.grpMedical.Controls.Add(this.lblNotes);
            this.grpMedical.Controls.Add(this.txtNotes);
            this.grpMedical.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpMedical.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpMedical.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpMedical.Location = new System.Drawing.Point(20, 328);
            this.grpMedical.Name = "grpMedical";
            this.grpMedical.ShowText = true;
            this.grpMedical.Size = new System.Drawing.Size(480, 266);
            this.grpMedical.TabIndex = 1;
            this.grpMedical.TabStop = false;
            this.grpMedical.Text = "Medical";
            this.grpMedical.ThemeColor = System.Drawing.Color.White;
            //
            // chkHasAllergy
            //
            this.chkHasAllergy.BackColor = System.Drawing.Color.White;
            this.chkHasAllergy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHasAllergy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkHasAllergy.Location = new System.Drawing.Point(16, 52);
            this.chkHasAllergy.Name = "chkHasAllergy";
            this.chkHasAllergy.Size = new System.Drawing.Size(120, 20);
            this.chkHasAllergy.TabIndex = 0;
            this.chkHasAllergy.Text = "Has allergy";
            this.chkHasAllergy.CheckedChanged += new System.EventHandler(this.chkHasAllergy_CheckedChanged);
            //
            // lblAllergyNotes
            //
            this.lblAllergyNotes.AutoSize = true;
            this.lblAllergyNotes.BackColor = System.Drawing.Color.White;
            this.lblAllergyNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAllergyNotes.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblAllergyNotes.Location = new System.Drawing.Point(16, 84);
            this.lblAllergyNotes.Name = "lblAllergyNotes";
            this.lblAllergyNotes.Size = new System.Drawing.Size(80, 15);
            this.lblAllergyNotes.TabIndex = 10;
            this.lblAllergyNotes.Text = "Allergy notes";
            //
            // txtAllergyNotes
            //
            this.txtAllergyNotes.Enabled = false;
            this.txtAllergyNotes.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAllergyNotes.Location = new System.Drawing.Point(16, 102);
            this.txtAllergyNotes.MaxLength = 200;
            this.txtAllergyNotes.Multiline = true;
            this.txtAllergyNotes.Name = "txtAllergyNotes";
            this.txtAllergyNotes.Size = new System.Drawing.Size(446, 52);
            this.txtAllergyNotes.TabIndex = 1;
            this.txtAllergyNotes.TextChanged += new System.EventHandler(this.txtAllergyNotes_TextChanged);
            //
            // lblAllergyNotesError
            //
            this.lblAllergyNotesError.AutoSize = true;
            this.lblAllergyNotesError.BackColor = System.Drawing.Color.White;
            this.lblAllergyNotesError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAllergyNotesError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblAllergyNotesError.Location = new System.Drawing.Point(16, 158);
            this.lblAllergyNotesError.Name = "lblAllergyNotesError";
            this.lblAllergyNotesError.Size = new System.Drawing.Size(112, 13);
            this.lblAllergyNotesError.TabIndex = 11;
            this.lblAllergyNotesError.Text = "Describe the allergy.";
            this.lblAllergyNotesError.Visible = false;
            //
            // lblNotes
            //
            this.lblNotes.AutoSize = true;
            this.lblNotes.BackColor = System.Drawing.Color.White;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblNotes.Location = new System.Drawing.Point(16, 180);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(39, 15);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "Notes";
            //
            // txtNotes
            //
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtNotes.Location = new System.Drawing.Point(16, 198);
            this.txtNotes.MaxLength = 200;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(446, 52);
            this.txtNotes.TabIndex = 2;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 610);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 32);
            this.btnCancel.TabIndex = 2;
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
            this.btnSave.Location = new System.Drawing.Point(404, 610);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // PatientForm
            //
            this.AcceptButton = this.btnSave;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 662);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpContact);
            this.Controls.Add(this.grpMedical);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "PatientForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Add patient";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.PatientForm_Load);
            this.grpContact.ResumeLayout(false);
            this.grpContact.PerformLayout();
            this.grpMedical.ResumeLayout(false);
            this.grpMedical.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpContact;
        private System.Windows.Forms.Label lblFullName;
        private ReaLTaiizor.Controls.MetroTextBox txtFullName;
        private System.Windows.Forms.Label lblFullNameError;
        private System.Windows.Forms.Label lblPhone;
        private ReaLTaiizor.Controls.MetroTextBox txtPhone;
        private System.Windows.Forms.Label lblPhoneError;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblGender;
        private ReaLTaiizor.Controls.HopeRadioButton rdoMale;
        private ReaLTaiizor.Controls.HopeRadioButton rdoFemale;
        private ReaLTaiizor.Controls.HopeGroupBox grpMedical;
        private ReaLTaiizor.Controls.HopeCheckBox chkHasAllergy;
        private System.Windows.Forms.Label lblAllergyNotes;
        private ReaLTaiizor.Controls.MetroTextBox txtAllergyNotes;
        private System.Windows.Forms.Label lblAllergyNotesError;
        private System.Windows.Forms.Label lblNotes;
        private ReaLTaiizor.Controls.MetroTextBox txtNotes;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnSave;
    }
}
