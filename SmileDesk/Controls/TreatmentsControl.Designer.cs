namespace SmileDesk.Controls
{
    partial class TreatmentsControl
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
            this.txtSearch = new ReaLTaiizor.Controls.MetroTextBox();
            this.btnDelete = new ReaLTaiizor.Controls.ParrotButton();
            this.btnEdit = new ReaLTaiizor.Controls.ParrotButton();
            this.btnAdd = new ReaLTaiizor.Controls.ParrotButton();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.dgvTreatments = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEmpty = new SmileDesk.Controls.EmptyStatePanel();
            this.pnlGridBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).BeginInit();
            this.SuspendLayout();
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(110, 30);
            this.lblPageTitle.TabIndex = 6;
            this.lblPageTitle.Text = "Treatments";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.lblCount.Location = new System.Drawing.Point(0, 32);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(80, 17);
            this.lblCount.TabIndex = 7;
            this.lblCount.Text = "7 treatments";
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
            this.txtSearch.WatermarkText = "Search by name…";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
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
            this.btnDelete.Location = new System.Drawing.Point(678, 72);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 32);
            this.btnDelete.TabIndex = 3;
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
            this.btnEdit.Location = new System.Drawing.Point(774, 72);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(88, 32);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btnAdd.ButtonText = "Add treatment";
            this.btnAdd.CornerRadius = 6;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnAdd.Location = new System.Drawing.Point(870, 72);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(136, 32);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // pnlGridBorder
            //
            this.pnlGridBorder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(228, 228, 231);
            this.pnlGridBorder.Controls.Add(this.dgvTreatments);
            this.pnlGridBorder.Location = new System.Drawing.Point(0, 120);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridBorder.Size = new System.Drawing.Size(1006, 566);
            this.pnlGridBorder.TabIndex = 4;
            //
            // dgvTreatments
            //
            this.dgvTreatments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colName,
            this.colPrice,
            this.colDuration});
            this.dgvTreatments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTreatments.Location = new System.Drawing.Point(1, 1);
            this.dgvTreatments.Name = "dgvTreatments";
            this.dgvTreatments.Size = new System.Drawing.Size(1004, 564);
            this.dgvTreatments.TabIndex = 0;
            this.dgvTreatments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTreatments_CellDoubleClick);
            this.dgvTreatments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTreatments_CellFormatting);
            this.dgvTreatments.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvTreatments_DataBindingComplete);
            this.dgvTreatments.SelectionChanged += new System.EventHandler(this.dgvTreatments_SelectionChanged);
            //
            // colId
            //
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            //
            // colName
            //
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 50F;
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            //
            // colPrice
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrice.FillWeight = 25F;
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            //
            // colDuration
            //
            this.colDuration.DataPropertyName = "DurationMinutes";
            this.colDuration.FillWeight = 25F;
            this.colDuration.HeaderText = "Duration";
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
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
            this.pnlEmpty.TabIndex = 5;
            this.pnlEmpty.Visible = false;
            this.pnlEmpty.ActionClicked += new System.EventHandler(this.pnlEmpty_ActionClicked);
            //
            // TreatmentsControl
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlGridBorder);
            this.Controls.Add(this.pnlEmpty);
            this.Name = "TreatmentsControl";
            this.Size = new System.Drawing.Size(1006, 686);
            this.Load += new System.EventHandler(this.TreatmentsControl_Load);
            this.pnlGridBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblCount;
        private ReaLTaiizor.Controls.MetroTextBox txtSearch;
        private ReaLTaiizor.Controls.ParrotButton btnDelete;
        private ReaLTaiizor.Controls.ParrotButton btnEdit;
        private ReaLTaiizor.Controls.ParrotButton btnAdd;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView dgvTreatments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private SmileDesk.Controls.EmptyStatePanel pnlEmpty;
    }
}
