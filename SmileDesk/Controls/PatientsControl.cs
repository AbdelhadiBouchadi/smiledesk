using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;

namespace SmileDesk.Controls
{
    public partial class PatientsControl : UserControl
    {
        private readonly PatientRepository repository = new PatientRepository();

        public PatientsControl()
        {
            InitializeComponent();
            Theme.StyleTextBox(txtSearch);
            Theme.StyleDelete(btnDelete);
            Theme.StyleSecondary(btnEdit);
            Theme.StylePrimary(btnAdd);
            Theme.StyleGrid(dgvPatients);
        }

        private void PatientsControl_Load(object sender, EventArgs e)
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
            DataTable patients = repository.Search(text);
            dgvPatients.DataSource = patients;
            lblCount.Text = patients.Rows.Count == 1 ? "1 patient" : patients.Rows.Count + " patients";

            bool empty = patients.Rows.Count == 0;
            pnlGridBorder.Visible = !empty;
            pnlEmpty.Visible = empty;
            if (empty && text == "")
            {
                pnlEmpty.ShowState(Properties.Resources.empty_patients, "No patients yet",
                                   "Add the first patient to start booking appointments.", "Add patient", true);
            }
            else if (empty)
            {
                pnlEmpty.ShowState(Properties.Resources.empty_search, "No matches for “" + text + "”",
                                   "Check the spelling, or search by phone number.", "Clear search", false);
            }
            UpdateButtons();
        }

        // the grid selects its first row after binding, so the selection is cleared once binding is done
        private void dgvPatients_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvPatients.ClearSelection();
            UpdateButtons();
        }

        private void dgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = dgvPatients.SelectedRows.Count > 0;
            Theme.SetEnabled(btnEdit, hasSelection);
            Theme.SetEnabled(btnDelete, hasSelection);
        }

        private int SelectedId()
        {
            return Convert.ToInt32(dgvPatients.SelectedRows[0].Cells["colId"].Value);
        }

        // the database keeps raw values (digits, yyyy-MM-dd, 0/1); this turns them into what the board shows
        private void dgvPatients_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string column = dgvPatients.Columns[e.ColumnIndex].Name;

            if (column == "colPhone")
            {
                string phone = e.Value.ToString();
                if (phone.Length == 11)
                {
                    e.Value = phone.Substring(0, 4) + " " + phone.Substring(4, 3) + " " + phone.Substring(7, 2) + " " + phone.Substring(9, 2);
                    e.FormattingApplied = true;
                }
            }
            else if (column == "colBirthDate")
            {
                DateTime birthDate = DateTime.ParseExact(e.Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                e.Value = birthDate.ToString("dd.MM.yyyy");
                e.FormattingApplied = true;
            }
            else if (column == "colAdded")
            {
                DateTime createdAt = DateTime.ParseExact(e.Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                e.Value = createdAt.ToString("dd.MM.yyyy");
                e.FormattingApplied = true;
            }
            else if (column == "colAllergy")
            {
                bool hasAllergy = Convert.ToInt32(e.Value) == 1;
                e.Value = hasAllergy ? "Yes" : "No";
                e.CellStyle.ForeColor = hasAllergy ? Theme.Destructive : Theme.Placeholder;
                if (hasAllergy)
                {
                    e.CellStyle.Font = Theme.ButtonFont;
                }
                // a selected "Yes" must stay red, so the selection colour follows the text colour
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

        // the same button reads "Add patient" on an empty list and "Clear search" after a search
        private void pnlEmpty_ActionClicked(object sender, EventArgs e)
        {
            try
            {
                if (txtSearch.Text.Trim() == "")
                {
                    AddPatient();
                }
                else
                {
                    txtSearch.Text = "";
                }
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
                AddPatient();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddPatient()
        {
            using (PatientForm form = new PatientForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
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

        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
            if (dgvPatients.SelectedRows.Count == 0)
            {
                return;
            }
            using (PatientForm form = new PatientForm(SelectedId()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        // the appointment check runs before the confirm dialog, so the user never confirms a delete that can't happen
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPatients.SelectedRows.Count == 0)
                {
                    return;
                }
                int patientId = SelectedId();

                if (repository.HasAppointments(patientId))
                {
                    MessageBox.Show("This patient has appointments and can't be deleted.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string fullName = dgvPatients.SelectedRows[0].Cells["colFullName"].Value.ToString();
                if (ConfirmForm.Ask(this, "Delete patient", "Delete " + fullName + "? This can't be undone.", "Delete"))
                {
                    repository.Delete(patientId);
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
