using System;
using System.Data;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;
using SmileDesk.Models;

namespace SmileDesk.Controls
{
    public partial class UsersControl : UserControl
    {
        private readonly UserRepository repository = new UserRepository();

        public UsersControl()
        {
            InitializeComponent();
            Theme.StyleTextBox(txtSearch);
            Theme.StylePrimary(btnAdd);
            Theme.StyleSecondary(btnEdit);
            Theme.StyleDelete(btnToggleActive);
            Theme.StyleGrid(dgvUsers);
        }

        private void UsersControl_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            string text = txtSearch.Text.Trim();
            DataTable users = repository.Search(text);
            dgvUsers.DataSource = users;
            lblCount.Text = users.Rows.Count == 1 ? "1 user" : users.Rows.Count + " users";

            bool empty = users.Rows.Count == 0;
            pnlGridBorder.Visible = !empty;
            pnlEmpty.Visible = empty;
            if (empty)
            {
                pnlEmpty.ShowState(Properties.Resources.empty_search, "No matches for “" + text + "”",
                                   "Check the spelling, or search by username.", "Clear search", false);
            }
            UpdateButtons();
        }

        // the grid selects its first row after binding, so the selection is cleared once binding is done
        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvUsers.ClearSelection();
            UpdateButtons();
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = dgvUsers.SelectedRows.Count > 0;
            if (hasSelection && !SelectedIsActive())
            {
                btnToggleActive.ButtonText = "Activate";
                Theme.StyleSecondary(btnToggleActive);
            }
            else
            {
                btnToggleActive.ButtonText = "Deactivate";
                Theme.StyleDelete(btnToggleActive);
            }
            Theme.SetEnabled(btnEdit, hasSelection);
            Theme.SetEnabled(btnToggleActive, hasSelection);
        }

        private int SelectedId()
        {
            return Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["colId"].Value);
        }

        private bool SelectedIsActive()
        {
            return Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["colStatus"].Value) == 1;
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null && e.Value != DBNull.Value)
            {
                bool isActive = Convert.ToInt32(e.Value) == 1;
                e.Value = isActive ? "Active" : "Inactive";
                e.CellStyle.ForeColor = isActive ? Theme.Foreground : Theme.Placeholder;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                e.FormattingApplied = true;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlEmpty_ActionClicked(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (UserForm form = new UserForm())
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EditSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    EditSelected();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditSelected()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                return;
            }
            using (UserForm form = new UserForm(SelectedId()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Session.CurrentUser.IsAdmin || dgvUsers.SelectedRows.Count == 0)
                {
                    return;
                }
                int userId = SelectedId();

                if (!SelectedIsActive())
                {
                    repository.SetActive(userId, true);
                    LoadData();
                    return;
                }

                if (userId == Session.CurrentUser.Id)
                {
                    MessageBox.Show("You can't deactivate your own account.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string role = dgvUsers.SelectedRows[0].Cells["colRole"].Value.ToString();
                if (role == "Admin" && repository.CountActiveAdmins() == 1)
                {
                    MessageBox.Show("SmileDesk needs at least one active Admin.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string fullName = dgvUsers.SelectedRows[0].Cells["colFullName"].Value.ToString();
                if (ConfirmForm.Ask(this, "Deactivate user", "Deactivate " + fullName + "? They won't be able to sign in until an Admin activates the account again.", "Deactivate"))
                {
                    repository.SetActive(userId, false);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
