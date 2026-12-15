using System;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class LoginForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly UserRepository repository = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            Theme.StyleTextBox(txtUsername);
            Theme.StyleTextBox(txtPassword);
            Theme.StylePrimary(btnSignIn);
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                if (username == "" || password == "")
                {
                    ShowError("Enter your username and password.");
                    if (username == "")
                    {
                        txtUsername.Focus();
                    }
                    else
                    {
                        txtPassword.Focus();
                    }
                    return;
                }

                User user = repository.Login(username, Database.HashPassword(password));
                if (user == null)
                {
                    // clear first: the TextChanged handler would hide the message again
                    txtPassword.Text = "";
                    ShowError("Wrong username or password.");
                    txtPassword.Focus();
                    return;
                }

                Session.CurrentUser = user;
                MainForm main = new MainForm();
                main.FormClosed += new FormClosedEventHandler(MainForm_FormClosed);
                Hide();
                main.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Logout comes back here; Exit or the window's close button ends the app
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            MainForm main = (MainForm)sender;
            if (main.LoggedOut)
            {
                txtUsername.Text = "";
                txtPassword.Text = "";
                lblError.Visible = false;
                Session.CurrentUser = null;
                Show();
                txtUsername.Focus();
            }
            else
            {
                Close();
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
