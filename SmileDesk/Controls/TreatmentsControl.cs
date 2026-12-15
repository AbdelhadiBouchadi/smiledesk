using System;
using System.Data;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;
using SmileDesk.Models;

namespace SmileDesk.Controls
{
    public partial class TreatmentsControl : UserControl
    {
        private readonly TreatmentRepository repository = new TreatmentRepository();

        public TreatmentsControl()
        {
            InitializeComponent();
            Theme.StyleTextBox(txtSearch);
            Theme.StyleDelete(btnDelete);
            Theme.StyleSecondary(btnEdit);
            Theme.StylePrimary(btnAdd);
            Theme.StyleGrid(dgvTreatments);
            // the Designer has no property for one column's header alignment
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void TreatmentsControl_Load(object sender, EventArgs e)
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
            DataTable treatments = repository.Search(text);
            dgvTreatments.DataSource = treatments;
            lblCount.Text = treatments.Rows.Count == 1 ? "1 treatment" : treatments.Rows.Count + " treatments";

            bool empty = treatments.Rows.Count == 0;
            pnlGridBorder.Visible = !empty;
            pnlEmpty.Visible = empty;
            if (empty && text == "")
            {
                pnlEmpty.ShowState(Properties.Resources.empty_treatments, "No treatments yet",
                                   "Add the clinic's first treatment and its price.", "Add treatment", true);
            }
            else if (empty)
            {
                pnlEmpty.ShowState(Properties.Resources.empty_search, "No matches for “" + text + "”",
                                   "Check the spelling of the treatment name.", "Clear search", false);
            }
            UpdateButtons();
        }

        // the grid selects its first row after binding, so the selection is cleared once binding is done
        private void dgvTreatments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvTreatments.ClearSelection();
            UpdateButtons();
        }

        private void dgvTreatments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = dgvTreatments.SelectedRows.Count > 0;
            Theme.SetEnabled(btnEdit, hasSelection);
            Theme.SetEnabled(btnDelete, hasSelection);
        }

        private int SelectedId()
        {
            return Convert.ToInt32(dgvTreatments.SelectedRows[0].Cells["colId"].Value);
        }

        // the database keeps plain numbers; the grid shows "₺6,500" and "90 min"
        private void dgvTreatments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string column = dgvTreatments.Columns[e.ColumnIndex].Name;

            if (column == "colPrice")
            {
                e.Value = Theme.Money(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (column == "colDuration")
            {
                e.Value = e.Value.ToString() + " min";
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

        // the same button reads "Add treatment" on an empty list and "Clear search" after a search
        private void pnlEmpty_ActionClicked(object sender, EventArgs e)
        {
            try
            {
                if (txtSearch.Text.Trim() == "")
                {
                    AddTreatment();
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

        // the nav button is already hidden for the Receptionist; the price list is checked again here
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                AddTreatment();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddTreatment()
        {
            using (TreatmentForm form = new TreatmentForm())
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
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                EditSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTreatments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
            if (dgvTreatments.SelectedRows.Count == 0)
            {
                return;
            }
            using (TreatmentForm form = new TreatmentForm(SelectedId()))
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
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                if (dgvTreatments.SelectedRows.Count == 0)
                {
                    return;
                }
                int treatmentId = SelectedId();

                if (repository.IsUsed(treatmentId))
                {
                    MessageBox.Show("This treatment is used by appointments and can't be deleted.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string name = dgvTreatments.SelectedRows[0].Cells["colName"].Value.ToString();
                if (ConfirmForm.Ask(this, "Delete treatment", "Delete " + name + "? This can't be undone.", "Delete"))
                {
                    repository.Delete(treatmentId);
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
