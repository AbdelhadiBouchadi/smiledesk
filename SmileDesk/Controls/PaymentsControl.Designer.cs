namespace SmileDesk.Controls
{
    partial class PaymentsControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtSearch = new ReaLTaiizor.Controls.MetroTextBox();
            this.chkUnpaidOnly = new ReaLTaiizor.Controls.HopeCheckBox();
            this.btnDelete = new ReaLTaiizor.Controls.ParrotButton();
            this.btnPrint = new ReaLTaiizor.Controls.ParrotButton();
            this.btnAddPayment = new ReaLTaiizor.Controls.ParrotButton();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEmpty = new SmileDesk.Controls.EmptyStatePanel();
            this.lblPaymentsTitle = new System.Windows.Forms.Label();
            this.lblNoPayments = new System.Windows.Forms.Label();
            this.pnlPaymentsBorder = new System.Windows.Forms.Panel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colPaymentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaidAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlGridBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlPaymentsBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.SuspendLayout();
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(97, 30);
            this.lblPageTitle.TabIndex = 10;
            this.lblPageTitle.Text = "Payments";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblCount.Location = new System.Drawing.Point(0, 32);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(105, 17);
            this.lblCount.TabIndex = 11;
            this.lblCount.Text = "42 appointments";
            //
            // txtSearch
            //
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSearch.Image = global::SmileDesk.Properties.Resources.search;
            this.txtSearch.Location = new System.Drawing.Point(0, 72);
            this.txtSearch.MaxLength = 50;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(320, 30);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.WatermarkText = "Search by patient…";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // chkUnpaidOnly
            //
            this.chkUnpaidOnly.BackColor = System.Drawing.Color.White;
            this.chkUnpaidOnly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUnpaidOnly.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkUnpaidOnly.Location = new System.Drawing.Point(336, 77);
            this.chkUnpaidOnly.Name = "chkUnpaidOnly";
            this.chkUnpaidOnly.Size = new System.Drawing.Size(120, 20);
            this.chkUnpaidOnly.TabIndex = 1;
            this.chkUnpaidOnly.Text = "Unpaid only";
            this.chkUnpaidOnly.CheckedChanged += new System.EventHandler(this.chkUnpaidOnly_CheckedChanged);
            //
            // btnDelete
            //
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnDelete.ButtonText = "Delete";
            this.btnDelete.CornerRadius = 6;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnDelete.Location = new System.Drawing.Point(662, 72);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 32);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnPrint
            //
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnPrint.ButtonText = "Print receipt";
            this.btnPrint.CornerRadius = 6;
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnPrint.Location = new System.Drawing.Point(758, 72);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(120, 32);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            //
            // btnAddPayment
            //
            this.btnAddPayment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddPayment.BackColor = System.Drawing.Color.White;
            this.btnAddPayment.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnAddPayment.ButtonText = "Add payment";
            this.btnAddPayment.CornerRadius = 6;
            this.btnAddPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddPayment.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnAddPayment.Location = new System.Drawing.Point(886, 72);
            this.btnAddPayment.Name = "btnAddPayment";
            this.btnAddPayment.Size = new System.Drawing.Size(120, 32);
            this.btnAddPayment.TabIndex = 2;
            this.btnAddPayment.Click += new System.EventHandler(this.btnAddPayment_Click);
            //
            // pnlGridBorder
            //
            this.pnlGridBorder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlGridBorder.Controls.Add(this.dgvAppointments);
            this.pnlGridBorder.Location = new System.Drawing.Point(0, 120);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridBorder.Size = new System.Drawing.Size(1006, 300);
            this.pnlGridBorder.TabIndex = 5;
            //
            // dgvAppointments
            //
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colDate,
            this.colPatient,
            this.colTreatment,
            this.colPrice,
            this.colPaid,
            this.colBalance});
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Location = new System.Drawing.Point(1, 1);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.Size = new System.Drawing.Size(1004, 298);
            this.dgvAppointments.TabIndex = 0;
            this.dgvAppointments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAppointments_CellFormatting);
            this.dgvAppointments.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAppointments_DataBindingComplete);
            this.dgvAppointments.SelectionChanged += new System.EventHandler(this.dgvAppointments_SelectionChanged);
            //
            // colId
            //
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            //
            // colDate
            //
            this.colDate.DataPropertyName = "StartsAt";
            this.colDate.FillWeight = 16F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            //
            // colPatient
            //
            this.colPatient.DataPropertyName = "PatientName";
            this.colPatient.FillWeight = 24F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            //
            // colTreatment
            //
            this.colTreatment.DataPropertyName = "TreatmentName";
            this.colTreatment.FillWeight = 18F;
            this.colTreatment.HeaderText = "Treatment";
            this.colTreatment.Name = "colTreatment";
            this.colTreatment.ReadOnly = true;
            //
            // colPrice
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrice.FillWeight = 14F;
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            //
            // colPaid
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPaid.DataPropertyName = "Paid";
            this.colPaid.DefaultCellStyle = dataGridViewCellStyle2;
            this.colPaid.FillWeight = 14F;
            this.colPaid.HeaderText = "Paid";
            this.colPaid.Name = "colPaid";
            this.colPaid.ReadOnly = true;
            //
            // colBalance
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colBalance.DataPropertyName = "Balance";
            this.colBalance.DefaultCellStyle = dataGridViewCellStyle3;
            this.colBalance.FillWeight = 14F;
            this.colBalance.HeaderText = "Balance";
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            //
            // pnlEmpty
            //
            this.pnlEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEmpty.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlEmpty.Location = new System.Drawing.Point(0, 120);
            this.pnlEmpty.Name = "pnlEmpty";
            this.pnlEmpty.Padding = new System.Windows.Forms.Padding(1);
            this.pnlEmpty.Size = new System.Drawing.Size(1006, 300);
            this.pnlEmpty.TabIndex = 6;
            this.pnlEmpty.Visible = false;
            this.pnlEmpty.ActionClicked += new System.EventHandler(this.pnlEmpty_ActionClicked);
            //
            // lblPaymentsTitle
            //
            this.lblPaymentsTitle.AutoSize = true;
            this.lblPaymentsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblPaymentsTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPaymentsTitle.Location = new System.Drawing.Point(0, 436);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(232, 21);
            this.lblPaymentsTitle.TabIndex = 12;
            this.lblPaymentsTitle.Text = "Payments for this appointment";
            //
            // lblNoPayments
            //
            this.lblNoPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNoPayments.BackColor = System.Drawing.Color.White;
            this.lblNoPayments.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNoPayments.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblNoPayments.Location = new System.Drawing.Point(1, 505);
            this.lblNoPayments.Name = "lblNoPayments";
            this.lblNoPayments.Size = new System.Drawing.Size(1004, 180);
            this.lblNoPayments.TabIndex = 13;
            this.lblNoPayments.Text = "Select an appointment to see its payments.";
            this.lblNoPayments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlPaymentsBorder
            //
            this.pnlPaymentsBorder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPaymentsBorder.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlPaymentsBorder.Controls.Add(this.dgvPayments);
            this.pnlPaymentsBorder.Location = new System.Drawing.Point(0, 468);
            this.pnlPaymentsBorder.Name = "pnlPaymentsBorder";
            this.pnlPaymentsBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlPaymentsBorder.Size = new System.Drawing.Size(1006, 218);
            this.pnlPaymentsBorder.TabIndex = 7;
            //
            // dgvPayments
            //
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPaymentId,
            this.colPaidAt,
            this.colAmount,
            this.colMethod});
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.Location = new System.Drawing.Point(1, 1);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.Size = new System.Drawing.Size(1004, 216);
            this.dgvPayments.TabIndex = 0;
            this.dgvPayments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPayments_CellFormatting);
            this.dgvPayments.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvPayments_DataBindingComplete);
            this.dgvPayments.SelectionChanged += new System.EventHandler(this.dgvPayments_SelectionChanged);
            //
            // colPaymentId
            //
            this.colPaymentId.DataPropertyName = "Id";
            this.colPaymentId.HeaderText = "Id";
            this.colPaymentId.Name = "colPaymentId";
            this.colPaymentId.ReadOnly = true;
            this.colPaymentId.Visible = false;
            //
            // colPaidAt
            //
            this.colPaidAt.DataPropertyName = "PaidAt";
            this.colPaidAt.FillWeight = 30F;
            this.colPaidAt.HeaderText = "Paid at";
            this.colPaidAt.Name = "colPaidAt";
            this.colPaidAt.ReadOnly = true;
            //
            // colAmount
            //
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DataPropertyName = "Amount";
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colAmount.FillWeight = 30F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            //
            // colMethod
            //
            this.colMethod.DataPropertyName = "Method";
            this.colMethod.FillWeight = 40F;
            this.colMethod.HeaderText = "Method";
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            //
            // printDocument
            //
            this.printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument_PrintPage);
            //
            // printPreviewDialog
            //
            this.printPreviewDialog.ClientSize = new System.Drawing.Size(800, 700);
            this.printPreviewDialog.Document = this.printDocument;
            this.printPreviewDialog.Name = "printPreviewDialog";
            this.printPreviewDialog.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.printPreviewDialog.UseAntiAlias = true;
            this.printPreviewDialog.Visible = false;
            //
            // PaymentsControl
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.chkUnpaidOnly);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnAddPayment);
            this.Controls.Add(this.pnlGridBorder);
            this.Controls.Add(this.pnlEmpty);
            this.Controls.Add(this.lblPaymentsTitle);
            this.Controls.Add(this.lblNoPayments);
            this.Controls.Add(this.pnlPaymentsBorder);
            this.Name = "PaymentsControl";
            this.Size = new System.Drawing.Size(1006, 686);
            this.Load += new System.EventHandler(this.PaymentsControl_Load);
            this.pnlGridBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlPaymentsBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblCount;
        private ReaLTaiizor.Controls.MetroTextBox txtSearch;
        private ReaLTaiizor.Controls.HopeCheckBox chkUnpaidOnly;
        private ReaLTaiizor.Controls.ParrotButton btnDelete;
        private ReaLTaiizor.Controls.ParrotButton btnPrint;
        private ReaLTaiizor.Controls.ParrotButton btnAddPayment;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private SmileDesk.Controls.EmptyStatePanel pnlEmpty;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private System.Windows.Forms.Label lblNoPayments;
        private System.Windows.Forms.Panel pnlPaymentsBorder;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaidAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethod;
        private System.Drawing.Printing.PrintDocument printDocument;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog;
    }
}
