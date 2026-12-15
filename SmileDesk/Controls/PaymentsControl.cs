using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;
using SmileDesk.Models;

namespace SmileDesk.Controls
{
    public partial class PaymentsControl : UserControl
    {
        private readonly PaymentRepository repository = new PaymentRepository();
        // PrintPage runs later, inside the preview, so the appointment to print is kept here
        private int printAppointmentId;

        public PaymentsControl()
        {
            InitializeComponent();
            Theme.StyleTextBox(txtSearch);
            Theme.StyleCheck(chkUnpaidOnly);
            Theme.StyleDelete(btnDelete);
            Theme.StyleSecondary(btnPrint);
            Theme.StylePrimary(btnAddPayment);
            Theme.StyleGrid(dgvAppointments);
            Theme.StyleGrid(dgvPayments);
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPaid.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBalance.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAmount.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            // hidden, not disabled: deleting money is the dentist's decision only
            btnDelete.Visible = Session.CurrentUser.IsAdmin;
        }

        private void PaymentsControl_Load(object sender, EventArgs e)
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
            DataTable appointments = repository.GetBalances(text, chkUnpaidOnly.Checked);
            dgvAppointments.DataSource = appointments;
            lblCount.Text = appointments.Rows.Count == 1 ? "1 appointment" : appointments.Rows.Count + " appointments";

            bool empty = appointments.Rows.Count == 0;
            pnlGridBorder.Visible = !empty;
            pnlEmpty.Visible = empty;
            if (empty && chkUnpaidOnly.Checked)
            {
                pnlEmpty.ShowState(Properties.Resources.empty_payments, "Nothing left to pay",
                                   "Every appointment is fully paid.", "Show all", false);
            }
            else if (empty && text != "")
            {
                pnlEmpty.ShowState(Properties.Resources.empty_search, "No matches for “" + text + "”",
                                   "Check the spelling of the patient's name.", "Clear search", false);
            }
            else if (empty)
            {
                pnlEmpty.ShowState(Properties.Resources.empty_payments, "No appointments to pay yet",
                                   "Appointments show here from their day onwards.", "", false);
            }
            LoadPayments();
        }

        private void LoadPayments()
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                dgvPayments.DataSource = null;
                lblNoPayments.Text = "Select an appointment to see its payments.";
                lblNoPayments.Visible = true;
            }
            else
            {
                DataTable payments = repository.GetByAppointment(SelectedAppointmentId());
                dgvPayments.DataSource = payments;
                lblNoPayments.Text = "No payments yet for this appointment.";
                lblNoPayments.Visible = payments.Rows.Count == 0;
            }
            UpdateButtons();
        }

        // the grid is rebuilt from a new DataTable, so the same appointment is found again by its Id
        private void ReloadAndSelect(int appointmentId)
        {
            LoadData();
            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                if (Convert.ToInt32(row.Cells["colId"].Value) == appointmentId)
                {
                    dgvAppointments.CurrentCell = row.Cells["colDate"];
                    row.Selected = true;
                    break;
                }
            }
        }

        // the grid selects its first row after binding, so the selection is cleared once binding is done
        private void dgvAppointments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvAppointments.ClearSelection();
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPayments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvPayments.ClearSelection();
            UpdateButtons();
        }

        private void dgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasAppointment = dgvAppointments.SelectedRows.Count > 0;
            Theme.SetEnabled(btnAddPayment, hasAppointment);
            Theme.SetEnabled(btnPrint, hasAppointment && dgvPayments.Rows.Count > 0);
            Theme.SetEnabled(btnDelete, dgvPayments.SelectedRows.Count > 0);
        }

        private int SelectedAppointmentId()
        {
            return Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["colId"].Value);
        }

        // SQLite REAL is a double, so 799.9999999 is rounded to 800.00 before it is shown or compared
        private decimal ReadMoney(object value)
        {
            return Math.Round(Convert.ToDecimal(value), 2);
        }

        private void dgvAppointments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string column = dgvAppointments.Columns[e.ColumnIndex].Name;

            if (column == "colDate")
            {
                DateTime start = DateTime.ParseExact(e.Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                e.Value = start.ToString("dd.MM.yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (column == "colPrice" || column == "colPaid")
            {
                e.Value = Theme.Money(ReadMoney(e.Value));
                e.FormattingApplied = true;
            }
            else if (column == "colBalance")
            {
                decimal balance = ReadMoney(e.Value);
                e.Value = Theme.Money(balance);
                if (balance > 0)
                {
                    e.CellStyle.ForeColor = Theme.Destructive;
                    e.CellStyle.Font = Theme.ButtonFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Theme.MutedText;
                }
                // a selected unpaid row must stay red, so the selection colour follows the text colour
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                e.FormattingApplied = true;
            }
        }

        private void dgvPayments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string column = dgvPayments.Columns[e.ColumnIndex].Name;

            if (column == "colPaidAt")
            {
                DateTime paidAt = DateTime.ParseExact(e.Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                e.Value = paidAt.ToString("dd.MM.yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (column == "colAmount")
            {
                e.Value = Theme.Money(ReadMoney(e.Value));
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

        private void chkUnpaidOnly_CheckedChanged(object sender, EventArgs e)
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

        // the same button reads "Show all" with the filter on and "Clear search" after a search
        private void pnlEmpty_ActionClicked(object sender, EventArgs e)
        {
            try
            {
                if (chkUnpaidOnly.Checked)
                {
                    chkUnpaidOnly.Checked = false;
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

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAppointments.SelectedRows.Count == 0)
                {
                    return;
                }
                int appointmentId = SelectedAppointmentId();
                decimal balance = ReadMoney(dgvAppointments.SelectedRows[0].Cells["colBalance"].Value);
                if (balance <= 0)
                {
                    MessageBox.Show("This appointment is already paid in full.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using (PaymentForm form = new PaymentForm(appointmentId))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        ReloadAndSelect(appointmentId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // the button is hidden for a Receptionist, and the rule is checked again where the delete happens
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                if (dgvPayments.SelectedRows.Count == 0)
                {
                    return;
                }
                DataGridViewRow row = dgvPayments.SelectedRows[0];
                int paymentId = Convert.ToInt32(row.Cells["colPaymentId"].Value);
                decimal amount = ReadMoney(row.Cells["colAmount"].Value);
                DateTime paidAt = DateTime.ParseExact(row.Cells["colPaidAt"].Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                string message = "Delete the payment of " + Theme.Money(amount) + " from " + paidAt.ToString("dd.MM.yyyy") + "? This can't be undone.";
                if (ConfirmForm.Ask(this, "Delete payment", message, "Delete"))
                {
                    int appointmentId = SelectedAppointmentId();
                    repository.Delete(paymentId);
                    ReloadAndSelect(appointmentId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAppointments.SelectedRows.Count == 0)
                {
                    return;
                }
                printAppointmentId = SelectedAppointmentId();
                printPreviewDialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // the receipt reads the database again, so it shows what is saved, not what the grid last loaded
        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                DataRow summary = new AppointmentRepository().GetSummary(printAppointmentId).Rows[0];
                DataTable payments = repository.GetByAppointment(printAppointmentId);
                DateTime startsAt = DateTime.ParseExact(summary["StartsAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                decimal price = ReadMoney(summary["Price"]);
                decimal paid = 0;
                foreach (DataRow payment in payments.Rows)
                {
                    paid += ReadMoney(payment["Amount"]);
                }
                decimal remaining = price - paid;

                Graphics g = e.Graphics;
                float left = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                // the page is measured in hundredths of an inch, so one line is about 6 mm
                float lineHeight = 24;

                using (SolidBrush textBrush = new SolidBrush(Theme.Foreground))
                using (SolidBrush mutedBrush = new SolidBrush(Theme.MutedText))
                using (SolidBrush redBrush = new SolidBrush(Theme.Destructive))
                {
                    g.DrawString("SmileDesk", Theme.SectionTitleFont, textBrush, left, y);
                    y += lineHeight;
                    g.DrawString("Payment receipt · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), Theme.HintFont, mutedBrush, left, y);
                    y += lineHeight * 2;

                    DrawRow(g, "Patient", summary["PatientName"].ToString(), textBrush, mutedBrush, left, y);
                    y += lineHeight;
                    DrawRow(g, "Treatment", summary["TreatmentName"].ToString(), textBrush, mutedBrush, left, y);
                    y += lineHeight;
                    DrawRow(g, "Date", startsAt.ToString("dd.MM.yyyy HH:mm"), textBrush, mutedBrush, left, y);
                    y += lineHeight;
                    DrawRow(g, "Price", Theme.Money(price), textBrush, mutedBrush, left, y);
                    y += lineHeight * 2;

                    g.DrawString("Payments", Theme.LabelFont, textBrush, left, y);
                    y += lineHeight;
                    foreach (DataRow payment in payments.Rows)
                    {
                        DateTime paidAt = DateTime.ParseExact(payment["PaidAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                        string line = paidAt.ToString("dd.MM.yyyy HH:mm") + "   " + payment["Method"] + "   " + Theme.Money(ReadMoney(payment["Amount"]));
                        g.DrawString(line, Theme.BodyFont, textBrush, left, y);
                        y += lineHeight;
                    }
                    y += lineHeight;

                    DrawRow(g, "Paid", Theme.Money(paid), textBrush, mutedBrush, left, y);
                    y += lineHeight;
                    DrawRow(g, "Remaining", Theme.Money(remaining), remaining > 0 ? redBrush : textBrush, mutedBrush, left, y);
                    y += lineHeight * 2;

                    g.DrawString("Thank you.", Theme.BodyFont, textBrush, left, y);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // labels in a fixed column, values 120 to the right, so the receipt lines up like a table
        private void DrawRow(Graphics g, string label, string value, Brush valueBrush, Brush labelBrush, float left, float y)
        {
            g.DrawString(label, Theme.BodyFont, labelBrush, left, y);
            g.DrawString(value, Theme.BodyFont, valueBrush, left + 120, y);
        }
    }
}
