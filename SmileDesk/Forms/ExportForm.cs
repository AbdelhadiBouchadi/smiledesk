using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class ExportForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly PaymentRepository repository = new PaymentRepository();

        public ExportForm()
        {
            InitializeComponent();
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnExport);
            DateTime today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // the menu is hidden for the Receptionist, but the export checks the role itself too
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }

                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;
                if (from > to)
                {
                    lblRangeError.Text = "The start date can't be after the end date.";
                    lblRangeError.Visible = true;
                    return;
                }

                DataTable payments = repository.GetForExport(from, to);
                if (payments.Rows.Count == 0)
                {
                    MessageBox.Show("There are no payments between those dates.", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string fileName;
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV file (*.csv)|*.csv";
                    dialog.FileName = "payments_" + from.ToString("yyyy-MM-dd") + "_" + to.ToString("yyyy-MM-dd") + ".csv";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    WriteCsv(dialog.FileName, payments);
                    fileName = Path.GetFileName(dialog.FileName);
                }

                int count = payments.Rows.Count;
                string paymentWord = count == 1 ? " payment" : " payments";
                MessageBox.Show("Exported " + count + paymentWord + " to " + fileName + ".", "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not export the payments." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteCsv(string path, DataTable payments)
        {
            // the BOM tells Excel the file is UTF-8, without it "₺" and Turkish letters come out garbled
            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("Date,Patient,Treatment,Amount,Method");
                foreach (DataRow row in payments.Rows)
                {
                    DateTime paidAt = DateTime.ParseExact(row["PaidAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                    decimal amount = Math.Round(Convert.ToDecimal(row["Amount"]), 2);
                    writer.WriteLine(paidAt.ToString("dd.MM.yyyy HH:mm") + "," +
                                     CsvField(row["PatientName"].ToString()) + "," +
                                     CsvField(row["TreatmentName"].ToString()) + "," +
                                     amount.ToString("0.00", CultureInfo.InvariantCulture) + "," +
                                     CsvField(row["Method"].ToString()));
                }
            }
        }

        // a comma inside a name would start a new column, so such a field is quoted and its quotes doubled
        private string CsvField(string value)
        {
            if (value.Contains(",") || value.Contains("\""))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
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

        private void dtpRange_ValueChanged(object sender, EventArgs e)
        {
            lblRangeError.Visible = false;
        }
    }
}
