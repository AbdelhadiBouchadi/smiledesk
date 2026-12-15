using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SmileDesk.Data;
using SmileDesk.Forms;

namespace SmileDesk.Controls
{
    public partial class DashboardControl : UserControl
    {
        private readonly AppointmentRepository appointmentRepository = new AppointmentRepository();
        private readonly PaymentRepository paymentRepository = new PaymentRepository();
        private readonly PatientRepository patientRepository = new PatientRepository();

        public DashboardControl()
        {
            InitializeComponent();
            Theme.StyleSecondary(btnExport);
        }

        // read once here; MainForm creates a new page on every visit, so coming back reloads it
        private void DashboardControl_Load(object sender, EventArgs e)
        {
            try
            {
                DateTime today = DateTime.Today;
                lblPageSubtitle.Text = today.ToString("dddd, d MMMM yyyy", CultureInfo.GetCultureInfo("en-US"));

                int done = appointmentRepository.CountOnDay(today, "Done");
                int scheduled = appointmentRepository.CountOnDay(today, "Scheduled");
                cardToday.Value = (done + scheduled).ToString();
                cardToday.Hint = done + " done · " + scheduled + " scheduled";

                int paymentCount = paymentRepository.CountOnDay(today);
                cardRevenue.Value = Theme.Money(paymentRepository.SumOnDay(today));
                if (paymentCount == 0)
                {
                    cardRevenue.Hint = "no payments yet";
                }
                else if (paymentCount == 1)
                {
                    cardRevenue.Hint = "from 1 payment";
                }
                else
                {
                    cardRevenue.Hint = "from " + paymentCount + " payments";
                }

                int unpaidCount = paymentRepository.CountUnpaid();
                cardUnpaid.Value = Theme.Money(paymentRepository.GetUnpaidTotal());
                cardUnpaid.Hint = unpaidCount == 1 ? "across 1 appointment" : "across " + unpaidCount + " appointments";

                DateTime firstOfMonth = new DateTime(today.Year, today.Month, 1);
                cardPatients.Value = patientRepository.Count().ToString();
                cardPatients.Hint = patientRepository.CountAddedSince(firstOfMonth) + " added this month";

                ShowRevenueChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowRevenueChart()
        {
            DateTime today = DateTime.Today;
            DateTime firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
            DataTable revenue = paymentRepository.GetRevenueByMonth(firstMonth);

            chartRevenue.Series.Clear();
            chartRevenue.ChartAreas.Clear();

            ChartArea area = new ChartArea { Name = "MainArea", AxisX = { Title = "Month" }, AxisY = { Title = "Revenue (₺)" } };
            chartRevenue.ChartAreas.Add(area);

            Series series = new Series { Name = "Revenue", ChartType = SeriesChartType.Column };
            chartRevenue.Series.Add(series);

            // the query only returns months that had a payment, so a quiet month is added here with 0
            CultureInfo english = CultureInfo.GetCultureInfo("en-US");
            for (int i = 0; i < 6; i++)
            {
                DateTime month = firstMonth.AddMonths(i);
                double total = 0;
                foreach (DataRow row in revenue.Rows)
                {
                    if (row["Month"].ToString() == month.ToString("yyyy-MM"))
                    {
                        total = Convert.ToDouble(row["Total"]);
                    }
                }
                series.Points.AddXY(month.ToString("MMM", english), total);
            }

            chartRevenue.BackColor = Color.White;
            chartRevenue.Legends.Clear();
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Theme.Border;
            area.AxisX.LineColor = Theme.Input;
            area.AxisY.LineWidth = 0;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.Font = Theme.HintFont;
            area.AxisY.LabelStyle.Font = Theme.HintFont;
            area.AxisX.LabelStyle.ForeColor = Theme.MutedText;
            area.AxisY.LabelStyle.ForeColor = Theme.MutedText;
            area.AxisY.LabelStyle.Format = "N0";
            area.AxisX.TitleFont = Theme.HintFont;
            area.AxisY.TitleFont = Theme.HintFont;
            area.AxisX.TitleForeColor = Theme.MutedText;
            area.AxisY.TitleForeColor = Theme.MutedText;
            series.Color = Theme.Focus;
            series["PointWidth"] = "0.55";
            series.BorderWidth = 0;
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(e.Graphics, pnlChart.Width, pnlChart.Height);
        }

        private void btnExport_Click(object sender, EventArgs e)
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
    }
}
