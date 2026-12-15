namespace SmileDesk.Forms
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

        private void InitializeComponent()
        {
            this.controlBox = new ReaLTaiizor.Controls.MetroControlBox();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportPayments = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlMenuLine = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarLine = new System.Windows.Forms.Panel();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.lblInitials = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.btnNavPatients = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.btnNavAppointments = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.btnNavPayments = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.btnNavTreatments = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.btnNavUsers = new ReaLTaiizor.Controls.ParrotSuperButton();
            this.lblAdminGroup = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.menuStrip.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlUser.SuspendLayout();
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
            this.controlBox.Location = new System.Drawing.Point(1172, 5);
            this.controlBox.MaximizeBox = false;
            this.controlBox.MaximizeHoverBackColor = System.Drawing.Color.White;
            this.controlBox.MaximizeHoverForeColor = System.Drawing.Color.White;
            this.controlBox.MaximizeNormalForeColor = System.Drawing.Color.White;
            this.controlBox.MinimizeBox = true;
            this.controlBox.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.controlBox.MinimizeHoverForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.controlBox.MinimizeNormalForeColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.controlBox.Name = "controlBox";
            this.controlBox.Size = new System.Drawing.Size(100, 25);
            this.controlBox.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.controlBox.TabIndex = 0;
            this.controlBox.TabStop = false;
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip.ForeColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuReports,
            this.mnuHelp});
            this.menuStrip.Location = new System.Drawing.Point(1, 40);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1278, 24);
            this.menuStrip.TabIndex = 1;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogout,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "File";
            // 
            // mnuLogout
            // 
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(180, 22);
            this.mnuLogout.Text = "Logout";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(180, 22);
            this.mnuExit.Text = "Exit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuExportPayments});
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(59, 20);
            this.mnuReports.Text = "Reports";
            // 
            // mnuExportPayments
            // 
            this.mnuExportPayments.Name = "mnuExportPayments";
            this.mnuExportPayments.Size = new System.Drawing.Size(180, 22);
            this.mnuExportPayments.Text = "Export payments…";
            this.mnuExportPayments.Click += new System.EventHandler(this.mnuExportPayments_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(44, 20);
            this.mnuHelp.Text = "Help";
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(180, 22);
            this.mnuAbout.Text = "About SmileDesk";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // pnlMenuLine
            // 
            this.pnlMenuLine.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlMenuLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuLine.Location = new System.Drawing.Point(1, 64);
            this.pnlMenuLine.Name = "pnlMenuLine";
            this.pnlMenuLine.Size = new System.Drawing.Size(1278, 1);
            this.pnlMenuLine.TabIndex = 2;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavPatients);
            this.pnlSidebar.Controls.Add(this.btnNavAppointments);
            this.pnlSidebar.Controls.Add(this.btnNavPayments);
            this.pnlSidebar.Controls.Add(this.lblAdminGroup);
            this.pnlSidebar.Controls.Add(this.btnNavTreatments);
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.pnlSidebarLine);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(1, 65);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(224, 734);
            this.pnlSidebar.TabIndex = 3;
            // 
            // pnlSidebarLine
            // 
            this.pnlSidebarLine.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlSidebarLine.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebarLine.Location = new System.Drawing.Point(223, 0);
            this.pnlSidebarLine.Name = "pnlSidebarLine";
            this.pnlSidebarLine.Size = new System.Drawing.Size(1, 734);
            this.pnlSidebarLine.TabIndex = 0;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavDashboard.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavDashboard.ButtonImage = global::SmileDesk.Properties.Resources.nav_dashboard;
            this.btnNavDashboard.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavDashboard.ButtonText = "Dashboard";
            this.btnNavDashboard.CornerRadius = 12;
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavDashboard.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavDashboard.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavDashboard.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavDashboard.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavDashboard.Location = new System.Drawing.Point(8, 12);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavDashboard.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavDashboard.Size = new System.Drawing.Size(208, 36);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnNavPatients
            // 
            this.btnNavPatients.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavPatients.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavPatients.ButtonImage = global::SmileDesk.Properties.Resources.nav_patients;
            this.btnNavPatients.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavPatients.ButtonText = "Patients";
            this.btnNavPatients.CornerRadius = 12;
            this.btnNavPatients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPatients.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavPatients.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavPatients.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavPatients.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavPatients.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavPatients.Location = new System.Drawing.Point(8, 50);
            this.btnNavPatients.Name = "btnNavPatients";
            this.btnNavPatients.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavPatients.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavPatients.Size = new System.Drawing.Size(208, 36);
            this.btnNavPatients.TabIndex = 2;
            this.btnNavPatients.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavPatients.Click += new System.EventHandler(this.btnNavPatients_Click);
            // 
            // btnNavAppointments
            // 
            this.btnNavAppointments.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavAppointments.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavAppointments.ButtonImage = global::SmileDesk.Properties.Resources.nav_appointments;
            this.btnNavAppointments.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavAppointments.ButtonText = "Appointments";
            this.btnNavAppointments.CornerRadius = 12;
            this.btnNavAppointments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAppointments.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavAppointments.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavAppointments.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavAppointments.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavAppointments.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavAppointments.Location = new System.Drawing.Point(8, 88);
            this.btnNavAppointments.Name = "btnNavAppointments";
            this.btnNavAppointments.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavAppointments.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavAppointments.Size = new System.Drawing.Size(208, 36);
            this.btnNavAppointments.TabIndex = 3;
            this.btnNavAppointments.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavAppointments.Click += new System.EventHandler(this.btnNavAppointments_Click);
            // 
            // btnNavPayments
            // 
            this.btnNavPayments.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavPayments.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavPayments.ButtonImage = global::SmileDesk.Properties.Resources.nav_payments;
            this.btnNavPayments.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavPayments.ButtonText = "Payments";
            this.btnNavPayments.CornerRadius = 12;
            this.btnNavPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPayments.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavPayments.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavPayments.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavPayments.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavPayments.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavPayments.Location = new System.Drawing.Point(8, 126);
            this.btnNavPayments.Name = "btnNavPayments";
            this.btnNavPayments.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavPayments.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavPayments.Size = new System.Drawing.Size(208, 36);
            this.btnNavPayments.TabIndex = 4;
            this.btnNavPayments.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavPayments.Click += new System.EventHandler(this.btnNavPayments_Click);
            // 
            // btnNavTreatments
            // 
            this.btnNavTreatments.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavTreatments.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavTreatments.ButtonImage = global::SmileDesk.Properties.Resources.nav_treatments;
            this.btnNavTreatments.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavTreatments.ButtonText = "Treatments";
            this.btnNavTreatments.CornerRadius = 12;
            this.btnNavTreatments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavTreatments.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavTreatments.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavTreatments.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavTreatments.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavTreatments.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavTreatments.Location = new System.Drawing.Point(8, 202);
            this.btnNavTreatments.Name = "btnNavTreatments";
            this.btnNavTreatments.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavTreatments.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavTreatments.Size = new System.Drawing.Size(208, 36);
            this.btnNavTreatments.TabIndex = 5;
            this.btnNavTreatments.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavTreatments.Click += new System.EventHandler(this.btnNavTreatments_Click);
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavUsers.BackgroundColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.btnNavUsers.ButtonImage = global::SmileDesk.Properties.Resources.nav_users;
            this.btnNavUsers.ButtonStyle = ReaLTaiizor.Controls.ParrotSuperButton.Style.RoundedEdges;
            this.btnNavUsers.ButtonText = "Users";
            this.btnNavUsers.CornerRadius = 12;
            this.btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavUsers.Horizontal_Alignment = System.Drawing.StringAlignment.Near;
            this.btnNavUsers.HoverBackgroundColor = System.Drawing.Color.FromArgb(244, 244, 245);
            this.btnNavUsers.HoverTextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.btnNavUsers.ImagePosition = ReaLTaiizor.Controls.ParrotSuperButton.ImgPosition.Left;
            this.btnNavUsers.Location = new System.Drawing.Point(8, 240);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.SelectedBackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.btnNavUsers.SelectedTextColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavUsers.Size = new System.Drawing.Size(208, 36);
            this.btnNavUsers.TabIndex = 6;
            this.btnNavUsers.TextColor = System.Drawing.Color.FromArgb(82, 82, 91);
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // lblAdminGroup
            // 
            this.lblAdminGroup.AutoSize = true;
            this.lblAdminGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblAdminGroup.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblAdminGroup.Location = new System.Drawing.Point(16, 180);
            this.lblAdminGroup.Name = "lblAdminGroup";
            this.lblAdminGroup.Size = new System.Drawing.Size(42, 13);
            this.lblAdminGroup.TabIndex = 7;
            this.lblAdminGroup.Text = "ADMIN";
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.lblUserRole);
            this.pnlUser.Controls.Add(this.lblUserName);
            this.pnlUser.Controls.Add(this.lblInitials);
            this.pnlUser.Controls.Add(this.pnlUserLine);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUser.Location = new System.Drawing.Point(0, 678);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(223, 56);
            this.pnlUser.TabIndex = 8;
            // 
            // pnlUserLine
            // 
            this.pnlUserLine.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlUserLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUserLine.Location = new System.Drawing.Point(0, 0);
            this.pnlUserLine.Name = "pnlUserLine";
            this.pnlUserLine.Size = new System.Drawing.Size(223, 1);
            this.pnlUserLine.TabIndex = 0;
            // 
            // lblInitials
            // 
            this.lblInitials.BackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.lblInitials.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblInitials.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblInitials.Location = new System.Drawing.Point(16, 13);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(32, 32);
            this.lblInitials.TabIndex = 1;
            this.lblInitials.Text = "SA";
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblUserName.Location = new System.Drawing.Point(56, 13);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(97, 17);
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "Dr. Selin Aydın";
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblUserRole.Location = new System.Drawing.Point(56, 31);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(39, 13);
            this.lblUserRole.TabIndex = 3;
            this.lblUserRole.Text = "Admin";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(225, 65);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContent.Size = new System.Drawing.Size(1054, 734);
            this.pnlContent.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AllowResize = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            this.BorderThickness = 1F;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMenuLine);
            this.Controls.Add(this.menuStrip);
            this.DropShadowEffect = false;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.HeaderColor = System.Drawing.Color.White;
            this.HeaderHeight = 40;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(1, 40, 1, 1);
            this.ShowBorder = true;
            this.ShowLeftRect = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.Text = "SmileDesk";
            this.TextColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.UseSlideAnimation = false;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuExportPayments;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.Panel pnlMenuLine;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarLine;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlUserLine;
        private System.Windows.Forms.Label lblInitials;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavDashboard;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavPatients;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavAppointments;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavPayments;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavTreatments;
        private ReaLTaiizor.Controls.ParrotSuperButton btnNavUsers;
        private System.Windows.Forms.Label lblAdminGroup;
        private System.Windows.Forms.Panel pnlContent;
    }
}
