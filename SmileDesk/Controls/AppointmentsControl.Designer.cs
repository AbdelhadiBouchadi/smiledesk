namespace SmileDesk.Controls
{
    partial class AppointmentsControl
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
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dtpDay = new System.Windows.Forms.DateTimePicker();
            this.btnToday = new ReaLTaiizor.Controls.ParrotButton();
            this.chkShowCancelled = new ReaLTaiizor.Controls.HopeCheckBox();
            this.btnDelete = new ReaLTaiizor.Controls.ParrotButton();
            this.btnEdit = new ReaLTaiizor.Controls.ParrotButton();
            this.btnAdd = new ReaLTaiizor.Controls.ParrotButton();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEmpty = new SmileDesk.Controls.EmptyStatePanel();
            this.pnlGridBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(140, 30);
            this.lblPageTitle.TabIndex = 8;
            this.lblPageTitle.Text = "Appointments";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblCount.Location = new System.Drawing.Point(0, 32);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(98, 17);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "7 appointments";
            //
            // dtpDay
            //
            this.dtpDay.CustomFormat = "dd.MM.yyyy";
            this.dtpDay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpDay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDay.Location = new System.Drawing.Point(0, 72);
            this.dtpDay.Name = "dtpDay";
            this.dtpDay.Size = new System.Drawing.Size(160, 30);
            this.dtpDay.TabIndex = 0;
            this.dtpDay.ValueChanged += new System.EventHandler(this.dtpDay_ValueChanged);
            //
            // btnToday
            //
            this.btnToday.BackColor = System.Drawing.Color.White;
            this.btnToday.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnToday.ButtonText = "Today";
            this.btnToday.CornerRadius = 6;
            this.btnToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnToday.Location = new System.Drawing.Point(168, 71);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(72, 32);
            this.btnToday.TabIndex = 1;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            //
            // chkShowCancelled
            //
            this.chkShowCancelled.BackColor = System.Drawing.Color.White;
            this.chkShowCancelled.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowCancelled.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkShowCancelled.Location = new System.Drawing.Point(256, 77);
            this.chkShowCancelled.Name = "chkShowCancelled";
            this.chkShowCancelled.Size = new System.Drawing.Size(144, 20);
            this.chkShowCancelled.TabIndex = 2;
            this.chkShowCancelled.Text = "Show cancelled";
            this.chkShowCancelled.CheckedChanged += new System.EventHandler(this.chkShowCancelled_CheckedChanged);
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
            this.btnDelete.Location = new System.Drawing.Point(666, 72);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 32);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnEdit
            //
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.White;
            this.btnEdit.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnEdit.ButtonText = "Edit";
            this.btnEdit.CornerRadius = 6;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnEdit.Location = new System.Drawing.Point(762, 72);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(88, 32);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnAdd.ButtonText = "Book appointment";
            this.btnAdd.CornerRadius = 6;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnAdd.Location = new System.Drawing.Point(858, 72);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(148, 32);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // pnlGridBorder
            //
            this.pnlGridBorder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlGridBorder.Controls.Add(this.dgvAppointments);
            this.pnlGridBorder.Location = new System.Drawing.Point(0, 120);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridBorder.Size = new System.Drawing.Size(1006, 566);
            this.pnlGridBorder.TabIndex = 6;
            //
            // dgvAppointments
            //
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colTime,
            this.colPatient,
            this.colTreatment,
            this.colPrice,
            this.colStatus,
            this.colNotes});
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Location = new System.Drawing.Point(1, 1);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.Size = new System.Drawing.Size(1004, 564);
            this.dgvAppointments.TabIndex = 0;
            this.dgvAppointments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellDoubleClick);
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
            // colTime
            //
            this.colTime.DataPropertyName = "StartsAt";
            this.colTime.FillWeight = 14F;
            this.colTime.HeaderText = "Time";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            //
            // colPatient
            //
            this.colPatient.DataPropertyName = "PatientName";
            this.colPatient.FillWeight = 22F;
            this.colPatient.HeaderText = "Patient";
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            //
            // colTreatment
            //
            this.colTreatment.DataPropertyName = "TreatmentName";
            this.colTreatment.FillWeight = 16F;
            this.colTreatment.HeaderText = "Treatment";
            this.colTreatment.Name = "colTreatment";
            this.colTreatment.ReadOnly = true;
            //
            // colPrice
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrice.FillWeight = 12F;
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 12F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // colNotes
            //
            this.colNotes.DataPropertyName = "Notes";
            this.colNotes.FillWeight = 24F;
            this.colNotes.HeaderText = "Notes";
            this.colNotes.Name = "colNotes";
            this.colNotes.ReadOnly = true;
            //
            // pnlEmpty
            //
            this.pnlEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEmpty.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlEmpty.Location = new System.Drawing.Point(0, 120);
            this.pnlEmpty.Name = "pnlEmpty";
            this.pnlEmpty.Padding = new System.Windows.Forms.Padding(1);
            this.pnlEmpty.Size = new System.Drawing.Size(1006, 566);
            this.pnlEmpty.TabIndex = 7;
            this.pnlEmpty.Visible = false;
            this.pnlEmpty.ActionClicked += new System.EventHandler(this.pnlEmpty_ActionClicked);
            //
            // AppointmentsControl
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dtpDay);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.chkShowCancelled);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlGridBorder);
            this.Controls.Add(this.pnlEmpty);
            this.Name = "AppointmentsControl";
            this.Size = new System.Drawing.Size(1006, 686);
            this.Load += new System.EventHandler(this.AppointmentsControl_Load);
            this.pnlGridBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DateTimePicker dtpDay;
        private ReaLTaiizor.Controls.ParrotButton btnToday;
        private ReaLTaiizor.Controls.HopeCheckBox chkShowCancelled;
        private ReaLTaiizor.Controls.ParrotButton btnDelete;
        private ReaLTaiizor.Controls.ParrotButton btnEdit;
        private ReaLTaiizor.Controls.ParrotButton btnAdd;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private SmileDesk.Controls.EmptyStatePanel pnlEmpty;
    }
}
