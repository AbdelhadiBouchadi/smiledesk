using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class PaymentForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly PaymentRepository repository = new PaymentRepository();
        private readonly int appointmentId;

        public PaymentForm(int appointmentId)
        {
            InitializeComponent();
            Theme.StyleTextBox(txtAmount);
            Theme.StyleComboBox(cboMethod);
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnSave);
            this.appointmentId = appointmentId;
            // one "now" for both, so Value can never land after MaxDate; a payment can't be in the future
            DateTime now = DateTime.Now;
            dtpPaidAt.MaxDate = now;
            dtpPaidAt.Value = now;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable summary = new AppointmentRepository().GetSummary(appointmentId);
                DataRow row = summary.Rows[0];
                DateTime startsAt = DateTime.ParseExact(row["StartsAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                decimal price = Math.Round(Convert.ToDecimal(row["Price"]), 2);
                decimal remaining = repository.GetBalance(appointmentId);

                lblSummary.Text = row["PatientName"] + " · " + row["TreatmentName"] + " · " + startsAt.ToString("dd.MM.yyyy HH:mm");
                lblBalance.Text = "Price " + Theme.Money(price) + " · Paid " + Theme.Money(price - remaining) + " · Remaining " + Theme.Money(remaining);
                txtAmount.Text = remaining.ToString("0.##", CultureInfo.InvariantCulture);
                cboMethod.SelectedIndex = -1;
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
                if (!ValidateForm())
                {
                    return;
                }

                decimal amount;
                TryReadAmount(out amount);
                Payment payment = new Payment();
                payment.AppointmentId = appointmentId;
                payment.Amount = amount;
                payment.Method = cboMethod.SelectedItem.ToString();
                payment.PaidAt = dtpPaidAt.Value;
                repository.Add(payment);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the payment." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            // the amount error is full width and would cover an old method error
            Theme.ClearFieldError(cboMethod, lblMethodError);

            decimal amount;
            if (txtAmount.Text.Trim() == "")
            {
                Theme.ShowFieldError(txtAmount, lblAmountError, "Enter an amount.");
                txtAmount.Focus();
                return false;
            }
            if (!TryReadAmount(out amount) || amount <= 0)
            {
                Theme.ShowFieldError(txtAmount, lblAmountError, "Enter an amount above 0.");
                txtAmount.Focus();
                return false;
            }
            // read again from the database, not the grid: someone else may have paid in the meantime
            decimal remaining = repository.GetBalance(appointmentId);
            if (amount > remaining)
            {
                Theme.ShowFieldError(txtAmount, lblAmountError, "The amount can't be more than the remaining " + Theme.Money(remaining) + ".");
                txtAmount.Focus();
                return false;
            }
            if (cboMethod.SelectedIndex == -1)
            {
                Theme.ShowFieldError(cboMethod, lblMethodError, "Choose a payment method.");
                cboMethod.Focus();
                return false;
            }
            return true;
        }

        // a Turkish keyboard types "800,50", so the comma is read as the decimal point
        private bool TryReadAmount(out decimal amount)
        {
            string text = txtAmount.Text.Trim().Replace(",", ".");
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtAmount, lblAmountError);
        }

        private void cboMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(cboMethod, lblMethodError);
        }
    }
}
