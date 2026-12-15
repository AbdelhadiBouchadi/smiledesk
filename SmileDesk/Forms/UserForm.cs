using System;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class UserForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly UserRepository repository = new UserRepository();
        // 0 when adding a new user
        private readonly int userId;
        private User originalUser;

        public UserForm()
        {
            InitializeComponent();
            ApplyStyles();
            Text = "Add user";
            lblPasswordHint.Visible = false;
            cboRole.SelectedIndex = -1;
        }

        public UserForm(int userId)
        {
            InitializeComponent();
            ApplyStyles();
            this.userId = userId;
            Text = "Edit user";
            lblPasswordHint.Visible = true;
        }

        private void ApplyStyles()
        {
            Theme.StyleTextBox(txtFullName);
            Theme.StyleTextBox(txtUsername);
            Theme.StyleComboBox(cboRole);
            Theme.StyleTextBox(txtPassword);
            Theme.StyleTextBox(txtConfirmPassword);
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnSave);
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (userId == 0)
                {
                    return;
                }
                originalUser = repository.GetById(userId);
                txtFullName.Text = originalUser.FullName;
                txtUsername.Text = originalUser.Username;
                cboRole.SelectedItem = originalUser.Role;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                if (!ValidateForm())
                {
                    return;
                }

                User user = new User();
                user.Id = userId;
                user.FullName = txtFullName.Text.Trim();
                user.Username = txtUsername.Text.Trim();
                user.Role = cboRole.SelectedItem.ToString();

                if (userId == 0)
                {
                    repository.Add(user, txtPassword.Text);
                }
                else
                {
                    repository.Update(user);
                    // both boxes left empty keeps the current password
                    if (txtPassword.Text != "")
                    {
                        repository.UpdatePassword(userId, txtPassword.Text);
                    }
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the user." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ParrotButton doesn't pass its DialogResult to the form, so Cancel sets it here
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult = DialogResult.Cancel;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // shows the first problem under its field and stops there
        private bool ValidateForm()
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (fullName == "")
            {
                Theme.ShowFieldError(txtFullName, lblFullNameError, "Enter the user's full name.");
                txtFullName.Focus();
                return false;
            }
            if (username == "")
            {
                Theme.ShowFieldError(txtUsername, lblUsernameError, "Enter a username.");
                txtUsername.Focus();
                return false;
            }
            if (!IsValidUsername(username))
            {
                Theme.ShowFieldError(txtUsername, lblUsernameError, "Use letters, digits and dots only.");
                txtUsername.Focus();
                return false;
            }
            if (repository.UsernameExists(username, userId))
            {
                Theme.ShowFieldError(txtUsername, lblUsernameError, "This username is already taken.");
                txtUsername.Focus();
                return false;
            }
            if (cboRole.SelectedIndex == -1)
            {
                Theme.ShowFieldError(cboRole, lblRoleError, "Choose a role.");
                cboRole.Focus();
                return false;
            }
            if (userId == 0 && password == "")
            {
                Theme.ShowFieldError(txtPassword, lblPasswordError, "Enter a password.");
                txtPassword.Focus();
                return false;
            }
            if (password != "" && password.Length < 6)
            {
                Theme.ShowFieldError(txtPassword, lblPasswordError, "Use at least 6 characters.");
                txtPassword.Focus();
                return false;
            }
            if (password != txtConfirmPassword.Text)
            {
                Theme.ShowFieldError(txtConfirmPassword, lblConfirmPasswordError, "The passwords don't match.");
                txtConfirmPassword.Focus();
                return false;
            }
            // turning the last active Admin into a Receptionist would leave nobody to manage users
            if (originalUser != null && originalUser.IsAdmin && originalUser.IsActive
                && cboRole.SelectedItem.ToString() == "Receptionist" && repository.CountActiveAdmins() == 1)
            {
                MessageBox.Show("SmileDesk needs at least one active Admin.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool IsValidUsername(string username)
        {
            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '.')
                {
                    return false;
                }
            }
            return true;
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtFullName, lblFullNameError);
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtUsername, lblUsernameError);
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(cboRole, lblRoleError);
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtPassword, lblPasswordError);
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtConfirmPassword, lblConfirmPasswordError);
        }
    }
}
