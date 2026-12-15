using System;
using System.Windows.Forms;
using SmileDesk.Controls;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class MainForm : ReaLTaiizor.Forms.MetroForm
    {
        // read by LoginForm when this window closes: show the login again, or end the app
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            menuStrip.Renderer = new ToolStripProfessionalRenderer(new SmileColorTable());
            ShowUser();
            ApplyRole();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session.CurrentUser.IsAdmin)
                {
                    btnNavDashboard.SuperSelected = true;
                    ShowPage(new DashboardControl());
                }
                else
                {
                    btnNavAppointments.SuperSelected = true;
                    ShowPage(new AppointmentsControl());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // roles are applied once here; hidden rather than disabled so the sidebar closes up
        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser.IsAdmin;
            btnNavDashboard.Visible = isAdmin;
            btnNavTreatments.Visible = isAdmin;
            btnNavUsers.Visible = isAdmin;
            lblAdminGroup.Visible = isAdmin;
            mnuReports.Visible = isAdmin;
            if (!isAdmin)
            {
                btnNavPatients.Top = 12;
                btnNavAppointments.Top = 50;
                btnNavPayments.Top = 88;
            }
        }

        private void ShowUser()
        {
            lblInitials.Text = GetInitials(Session.CurrentUser.FullName);
            lblUserName.Text = Session.CurrentUser.FullName;
            lblUserRole.Text = Session.CurrentUser.Role;
        }

        // "Dr. Selin Aydın" gives "SA": a title like "Dr." in first place is skipped
        private string GetInitials(string fullName)
        {
            string initials = "";
            string[] words = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length && initials.Length < 2; i++)
            {
                if (i == 0 && words[i].EndsWith("."))
                {
                    continue;
                }
                if (char.IsLetter(words[i][0]))
                {
                    initials += char.ToUpper(words[i][0]);
                }
            }
            return initials;
        }

        // Controls.Clear() alone doesn't dispose the old page, so it would leak
        private void ShowPage(UserControl page)
        {
            foreach (Control oldPage in pnlContent.Controls)
            {
                oldPage.Dispose();
            }
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new DashboardControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavPatients_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new PatientsControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavAppointments_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new AppointmentsControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavPayments_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new PaymentsControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavTreatments_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new TreatmentsControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            try
            {
                ShowPage(new UsersControl());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            try
            {
                LoggedOut = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            try
            {
                LoggedOut = false;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuExportPayments_Click(object sender, EventArgs e)
        {
            try
            {
                using (ExportForm form = new ExportForm())
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("SmileDesk 1.0" + Environment.NewLine + "A desk app for a single-dentist clinic." + Environment.NewLine + "CPE 317 Visual Programming, Karabuk University.", "About SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
