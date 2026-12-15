using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;

namespace SmileDesk.Controls
{
    public partial class AppointmentsControl : UserControl
    {
        private readonly AppointmentRepository repository = new AppointmentRepository();

        public AppointmentsControl()
        {
            InitializeComponent();
            Theme.StyleSecondary(btnToday);
            Theme.StyleCheck(chkShowCancelled);
            Theme.StyleDelete(btnDelete);
            Theme.StyleSecondary(btnEdit);
            Theme.StylePrimary(btnAdd);
            Theme.StyleGrid(dgvAppointments);
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        // a new DateTimePicker already holds the current date, so the page opens on today
        private void AppointmentsControl_Load(object sender, EventArgs e)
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
            DateTime day = dtpDay.Value.Date;
            DataTable appointments = repository.GetByDay(day, chkShowCancelled.Checked);
            dgvAppointments.DataSource = appointments;
            lblCount.Text = appointments.Rows.Count == 1 ? "1 appointment" : appointments.Rows.Count + " appointments";

            bool empty = appointments.Rows.Count == 0;
            pnlGridBorder.Visible = !empty;
            pnlEmpty.Visible = empty;
            if (empty)
            {
                string dayText = day.ToString("dddd, d MMMM", CultureInfo.GetCultureInfo("en-US"));
                pnlEmpty.ShowState(Properties.Resources.empty_appointments, "No appointments on " + dayText,
                                   "Pick another day, or book one now.", "Book appointment", true);
            }
            UpdateButtons();
        }

        // the grid selects its first row after binding, so the selection is cleared once binding is done
        private void dgvAppointments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvAppointments.ClearSelection();
            UpdateButtons();
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = dgvAppointments.SelectedRows.Count > 0;
            Theme.SetEnabled(btnEdit, hasSelection);
            Theme.SetEnabled(btnDelete, hasSelection);
        }

        private int SelectedId()
        {
            return Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["colId"].Value);
        }

        private void dgvAppointments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string column = dgvAppointments.Columns[e.ColumnIndex].Name;

            if (column == "colTime")
            {
                // the duration is not a grid column, so it is read from the row the grid is bound to
                DataRowView row = (DataRowView)dgvAppointments.Rows[e.RowIndex].DataBoundItem;
                DateTime start = DateTime.ParseExact(e.Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                DateTime end = start.AddMinutes(Convert.ToInt32(row["DurationMinutes"]));
                e.Value = start.ToString("HH:mm") + "–" + end.ToString("HH:mm");
                e.FormattingApplied = true;
            }
            else if (column == "colPrice")
            {
                e.Value = Theme.Money(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (column == "colStatus")
            {
                string status = e.Value.ToString();
                if (status == "Done")
                {
                    e.CellStyle.ForeColor = Theme.Primary;
                    e.CellStyle.Font = Theme.ButtonFont;
                }
                else if (status == "Cancelled")
                {
                    e.CellStyle.ForeColor = Theme.Placeholder;
                }
                else
                {
                    e.CellStyle.ForeColor = Theme.Foreground;
                }
                // a selected "Done" must stay teal, so the selection colour follows the text colour
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        private void dtpDay_ValueChanged(object sender, EventArgs e)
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

        private void btnToday_Click(object sender, EventArgs e)
        {
            try
            {
                dtpDay.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowCancelled_CheckedChanged(object sender, EventArgs e)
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
                BookAppointment();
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
                BookAppointment();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BookAppointment()
        {
            using (AppointmentForm form = new AppointmentForm(dtpDay.Value.Date))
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

        private void dgvAppointments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                return;
            }
            using (AppointmentForm form = new AppointmentForm(SelectedId()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        // the payment check runs before the confirm dialog, so the user never confirms a delete that can't happen
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAppointments.SelectedRows.Count == 0)
                {
                    return;
                }
                int appointmentId = SelectedId();

                if (repository.HasPayments(appointmentId))
                {
                    MessageBox.Show("This appointment has payments, so it can't be deleted. Set its status to Cancelled instead.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DataGridViewRow row = dgvAppointments.SelectedRows[0];
                string patientName = row.Cells["colPatient"].Value.ToString();
                DateTime start = DateTime.ParseExact(row.Cells["colTime"].Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                string message = "Delete " + patientName + "'s appointment at " + start.ToString("HH:mm") + "? This can't be undone.";
                if (ConfirmForm.Ask(this, "Delete appointment", message, "Delete"))
                {
                    repository.Delete(appointmentId);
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
