namespace SmileDesk.Forms
{
    partial class UserForm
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
            this.grpAccount = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblFullNameError = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblUsernameError = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new ReaLTaiizor.Controls.MetroComboBox();
            this.lblRoleError = new System.Windows.Forms.Label();
            this.grpPassword = new ReaLTaiizor.Controls.HopeGroupBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblPasswordError = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new ReaLTaiizor.Controls.MetroTextBox();
            this.lblConfirmPasswordError = new System.Windows.Forms.Label();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.btnCancel = new ReaLTaiizor.Controls.ParrotButton();
            this.btnSave = new ReaLTaiizor.Controls.ParrotButton();
            this.grpAccount.SuspendLayout();
            this.grpPassword.SuspendLayout();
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
            // grpAccount
            // 
            this.grpAccount.BackColor = System.Drawing.Color.White;
            this.grpAccount.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpAccount.Controls.Add(this.lblFullName);
            this.grpAccount.Controls.Add(this.txtFullName);
            this.grpAccount.Controls.Add(this.lblFullNameError);
            this.grpAccount.Controls.Add(this.lblUsername);
            this.grpAccount.Controls.Add(this.txtUsername);
            this.grpAccount.Controls.Add(this.lblUsernameError);
            this.grpAccount.Controls.Add(this.lblRole);
            this.grpAccount.Controls.Add(this.cboRole);
            this.grpAccount.Controls.Add(this.lblRoleError);
            this.grpAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpAccount.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpAccount.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpAccount.Location = new System.Drawing.Point(20, 56);
            this.grpAccount.Name = "grpAccount";
            this.grpAccount.ShowText = true;
            this.grpAccount.Size = new System.Drawing.Size(480, 210);
            this.grpAccount.TabIndex = 0;
            this.grpAccount.TabStop = false;
            this.grpAccount.Text = "Account";
            this.grpAccount.ThemeColor = System.Drawing.Color.White;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.BackColor = System.Drawing.Color.White;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblFullName.Location = new System.Drawing.Point(16, 52);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(60, 15);
            this.lblFullName.TabIndex = 10;
            this.lblFullName.Text = "Full name";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtFullName.Location = new System.Drawing.Point(16, 70);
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
            this.lblFullNameError.Location = new System.Drawing.Point(16, 104);
            this.lblFullNameError.Name = "lblFullNameError";
            this.lblFullNameError.Size = new System.Drawing.Size(133, 13);
            this.lblFullNameError.TabIndex = 11;
            this.lblFullNameError.Text = "Enter the user's full name.";
            this.lblFullNameError.Visible = false;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.White;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblUsername.Location = new System.Drawing.Point(16, 129);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(62, 15);
            this.lblUsername.TabIndex = 12;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtUsername.Location = new System.Drawing.Point(16, 147);
            this.txtUsername.MaxLength = 30;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(215, 30);
            this.txtUsername.TabIndex = 1;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            // 
            // lblUsernameError
            // 
            this.lblUsernameError.AutoSize = true;
            this.lblUsernameError.BackColor = System.Drawing.Color.White;
            this.lblUsernameError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblUsernameError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblUsernameError.Location = new System.Drawing.Point(16, 181);
            this.lblUsernameError.Name = "lblUsernameError";
            this.lblUsernameError.Size = new System.Drawing.Size(92, 13);
            this.lblUsernameError.TabIndex = 13;
            this.lblUsernameError.Text = "Enter a username.";
            this.lblUsernameError.Visible = false;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.White;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblRole.Location = new System.Drawing.Point(247, 129);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(29, 15);
            this.lblRole.TabIndex = 14;
            this.lblRole.Text = "Role";
            // 
            // cboRole
            // 
            this.cboRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboRole.FormattingEnabled = true;
            this.cboRole.ItemHeight = 24;
            this.cboRole.Items.AddRange(new object[] {
            "Admin",
            "Receptionist"});
            this.cboRole.Location = new System.Drawing.Point(247, 147);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(215, 30);
            this.cboRole.TabIndex = 2;
            this.cboRole.SelectedIndexChanged += new System.EventHandler(this.cboRole_SelectedIndexChanged);
            // 
            // lblRoleError
            // 
            this.lblRoleError.AutoSize = true;
            this.lblRoleError.BackColor = System.Drawing.Color.White;
            this.lblRoleError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblRoleError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblRoleError.Location = new System.Drawing.Point(247, 181);
            this.lblRoleError.Name = "lblRoleError";
            this.lblRoleError.Size = new System.Drawing.Size(78, 13);
            this.lblRoleError.TabIndex = 15;
            this.lblRoleError.Text = "Choose a role.";
            this.lblRoleError.Visible = false;
            // 
            // grpPassword
            // 
            this.grpPassword.BackColor = System.Drawing.Color.White;
            this.grpPassword.BorderColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpPassword.Controls.Add(this.lblPassword);
            this.grpPassword.Controls.Add(this.txtPassword);
            this.grpPassword.Controls.Add(this.lblPasswordError);
            this.grpPassword.Controls.Add(this.lblConfirmPassword);
            this.grpPassword.Controls.Add(this.txtConfirmPassword);
            this.grpPassword.Controls.Add(this.lblConfirmPasswordError);
            this.grpPassword.Controls.Add(this.lblPasswordHint);
            this.grpPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.grpPassword.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.grpPassword.LineColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.grpPassword.Location = new System.Drawing.Point(20, 282);
            this.grpPassword.Name = "grpPassword";
            this.grpPassword.ShowText = true;
            this.grpPassword.Size = new System.Drawing.Size(480, 150);
            this.grpPassword.TabIndex = 1;
            this.grpPassword.TabStop = false;
            this.grpPassword.Text = "Password";
            this.grpPassword.ThemeColor = System.Drawing.Color.White;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPassword.Location = new System.Drawing.Point(16, 52);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(59, 15);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtPassword.Location = new System.Drawing.Point(16, 70);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(215, 30);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // lblPasswordError
            // 
            this.lblPasswordError.AutoSize = true;
            this.lblPasswordError.BackColor = System.Drawing.Color.White;
            this.lblPasswordError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPasswordError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblPasswordError.Location = new System.Drawing.Point(16, 104);
            this.lblPasswordError.Name = "lblPasswordError";
            this.lblPasswordError.Size = new System.Drawing.Size(93, 13);
            this.lblPasswordError.TabIndex = 11;
            this.lblPasswordError.Text = "Enter a password.";
            this.lblPasswordError.Visible = false;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.White;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblConfirmPassword.Location = new System.Drawing.Point(247, 52);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(107, 15);
            this.lblConfirmPassword.TabIndex = 12;
            this.lblConfirmPassword.Text = "Confirm password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(247, 70);
            this.txtConfirmPassword.MaxLength = 50;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(215, 30);
            this.txtConfirmPassword.TabIndex = 1;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtConfirmPassword_TextChanged);
            // 
            // lblConfirmPasswordError
            // 
            this.lblConfirmPasswordError.AutoSize = true;
            this.lblConfirmPasswordError.BackColor = System.Drawing.Color.White;
            this.lblConfirmPasswordError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblConfirmPasswordError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblConfirmPasswordError.Location = new System.Drawing.Point(247, 104);
            this.lblConfirmPasswordError.Name = "lblConfirmPasswordError";
            this.lblConfirmPasswordError.Size = new System.Drawing.Size(139, 13);
            this.lblConfirmPasswordError.TabIndex = 13;
            this.lblConfirmPasswordError.Text = "The passwords don't match.";
            this.lblConfirmPasswordError.Visible = false;
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.BackColor = System.Drawing.Color.White;
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblPasswordHint.Location = new System.Drawing.Point(16, 121);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(235, 13);
            this.lblPasswordHint.TabIndex = 14;
            this.lblPasswordHint.Text = "Leave both blank to keep the current password.";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnCancel.ButtonText = "Cancel";
            this.btnCancel.CornerRadius = 6;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(300, 456);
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
            this.btnSave.Location = new System.Drawing.Point(404, 456);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // UserForm
            // 
            this.AcceptButton = this.btnSave;
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 508);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.grpAccount);
            this.Controls.Add(this.grpPassword);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MinimizeBox = false;
            this.Name = "UserForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowInTaskbar = false;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "Add user";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.UserForm_Load);
            this.grpAccount.ResumeLayout(false);
            this.grpAccount.PerformLayout();
            this.grpPassword.ResumeLayout(false);
            this.grpPassword.PerformLayout();
            this.ResumeLayout(false);
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private ReaLTaiizor.Controls.HopeGroupBox grpAccount;
        private System.Windows.Forms.Label lblFullName;
        private ReaLTaiizor.Controls.MetroTextBox txtFullName;
        private System.Windows.Forms.Label lblFullNameError;
        private System.Windows.Forms.Label lblUsername;
        private ReaLTaiizor.Controls.MetroTextBox txtUsername;
        private System.Windows.Forms.Label lblUsernameError;
        private System.Windows.Forms.Label lblRole;
        private ReaLTaiizor.Controls.MetroComboBox cboRole;
        private System.Windows.Forms.Label lblRoleError;
        private ReaLTaiizor.Controls.HopeGroupBox grpPassword;
        private System.Windows.Forms.Label lblPassword;
        private ReaLTaiizor.Controls.MetroTextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordError;
        private System.Windows.Forms.Label lblConfirmPassword;
        private ReaLTaiizor.Controls.MetroTextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblConfirmPasswordError;
        private System.Windows.Forms.Label lblPasswordHint;
        private ReaLTaiizor.Controls.ParrotButton btnCancel;
        private ReaLTaiizor.Controls.ParrotButton btnSave;
    }
}
