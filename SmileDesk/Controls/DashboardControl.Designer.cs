namespace SmileDesk.Controls
{
    partial class DashboardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnExport = new ReaLTaiizor.Controls.ParrotButton();
            this.cardToday = new SmileDesk.Controls.StatCard();
            this.cardRevenue = new SmileDesk.Controls.StatCard();
            this.cardUnpaid = new SmileDesk.Controls.StatCard();
            this.cardPatients = new SmileDesk.Controls.StatCard();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.lblChartHint = new System.Windows.Forms.Label();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.SuspendLayout();
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(113, 30);
            this.lblPageTitle.TabIndex = 10;
            this.lblPageTitle.Text = "Dashboard";
            //
            // lblPageSubtitle
            //
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 32);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(161, 17);
            this.lblPageSubtitle.TabIndex = 11;
            this.lblPageSubtitle.Text = "Tuesday, 15 December 2026";
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnExport.ButtonText = "Export payments…";
            this.btnExport.CornerRadius = 6;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnExport.Location = new System.Drawing.Point(868, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 32);
            this.btnExport.TabIndex = 0;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // cardToday
            //
            this.cardToday.BackColor = System.Drawing.Color.White;
            this.cardToday.Hint = "3 done · 4 scheduled";
            this.cardToday.Location = new System.Drawing.Point(0, 72);
            this.cardToday.Name = "cardToday";
            this.cardToday.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.cardToday.Size = new System.Drawing.Size(240, 104);
            this.cardToday.TabIndex = 1;
            this.cardToday.Title = "Today's appointments";
            this.cardToday.Value = "7";
            //
            // cardRevenue
            //
            this.cardRevenue.BackColor = System.Drawing.Color.White;
            this.cardRevenue.Hint = "from 5 payments";
            this.cardRevenue.Location = new System.Drawing.Point(256, 72);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.cardRevenue.Size = new System.Drawing.Size(240, 104);
            this.cardRevenue.TabIndex = 2;
            this.cardRevenue.Title = "Today's revenue";
            this.cardRevenue.Value = "₺4,250";
            //
            // cardUnpaid
            //
            this.cardUnpaid.BackColor = System.Drawing.Color.White;
            this.cardUnpaid.Hint = "across 6 appointments";
            this.cardUnpaid.Location = new System.Drawing.Point(512, 72);
            this.cardUnpaid.Name = "cardUnpaid";
            this.cardUnpaid.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.cardUnpaid.Size = new System.Drawing.Size(240, 104);
            this.cardUnpaid.TabIndex = 3;
            this.cardUnpaid.Title = "Unpaid balance";
            this.cardUnpaid.Value = "₺12,800";
            //
            // cardPatients
            //
            this.cardPatients.BackColor = System.Drawing.Color.White;
            this.cardPatients.Hint = "2 added this month";
            this.cardPatients.Location = new System.Drawing.Point(768, 72);
            this.cardPatients.Name = "cardPatients";
            this.cardPatients.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.cardPatients.Size = new System.Drawing.Size(240, 104);
            this.cardPatients.TabIndex = 4;
            this.cardPatients.Title = "Patients";
            this.cardPatients.Value = "20";
            //
            // pnlChart
            //
            this.pnlChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Controls.Add(this.lblChartHint);
            this.pnlChart.Controls.Add(this.chartRevenue);
            this.pnlChart.Location = new System.Drawing.Point(0, 192);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(1008, 496);
            this.pnlChart.TabIndex = 5;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            //
            // lblChartTitle
            //
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.BackColor = System.Drawing.Color.White;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblChartTitle.Location = new System.Drawing.Point(20, 16);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(145, 21);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Revenue per month";
            //
            // lblChartHint
            //
            this.lblChartHint.AutoSize = true;
            this.lblChartHint.BackColor = System.Drawing.Color.White;
            this.lblChartHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblChartHint.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblChartHint.Location = new System.Drawing.Point(20, 38);
            this.lblChartHint.Name = "lblChartHint";
            this.lblChartHint.Size = new System.Drawing.Size(141, 13);
            this.lblChartHint.TabIndex = 1;
            this.lblChartHint.Text = "Paid amounts, last 6 months";
            //
            // chartRevenue
            //
            this.chartRevenue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartRevenue.Location = new System.Drawing.Point(20, 56);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.Size = new System.Drawing.Size(968, 424);
            this.chartRevenue.TabIndex = 2;
            this.chartRevenue.Text = "chartRevenue";
            //
            // DashboardControl
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.cardToday);
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.cardUnpaid);
            this.Controls.Add(this.cardPatients);
            this.Controls.Add(this.pnlChart);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(1008, 688);
            this.Load += new System.EventHandler(this.DashboardControl_Load);
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private ReaLTaiizor.Controls.ParrotButton btnExport;
        private SmileDesk.Controls.StatCard cardToday;
        private SmileDesk.Controls.StatCard cardRevenue;
        private SmileDesk.Controls.StatCard cardUnpaid;
        private SmileDesk.Controls.StatCard cardPatients;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartHint;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
    }
}
