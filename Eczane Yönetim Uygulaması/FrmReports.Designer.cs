namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlReportsMain = new Panel();
            btnClearReport = new Button();
            lblReportSummary = new Label();
            dgvReports = new DataGridView();
            grpReportFilters = new GroupBox();
            btnGenerateReport = new Button();
            dtpReportEndDat = new DateTimePicker();
            dtpReportEndDate = new Label();
            dtpReportStartDate = new DateTimePicker();
            lblReportStartDate = new Label();
            cmbReportType = new ComboBox();
            lblReportType = new Label();
            lblReportsDescription = new Label();
            lblReportsTitle = new Label();
            pnlReportsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            grpReportFilters.SuspendLayout();
            SuspendLayout();
            // 
            // pnlReportsMain
            // 
            pnlReportsMain.Controls.Add(btnClearReport);
            pnlReportsMain.Controls.Add(lblReportSummary);
            pnlReportsMain.Controls.Add(dgvReports);
            pnlReportsMain.Controls.Add(grpReportFilters);
            pnlReportsMain.Controls.Add(lblReportsDescription);
            pnlReportsMain.Controls.Add(lblReportsTitle);
            pnlReportsMain.Dock = DockStyle.Fill;
            pnlReportsMain.Location = new Point(0, 0);
            pnlReportsMain.Name = "pnlReportsMain";
            pnlReportsMain.Size = new Size(1182, 703);
            pnlReportsMain.TabIndex = 0;
            // 
            // btnClearReport
            // 
            btnClearReport.Location = new Point(945, 610);
            btnClearReport.Name = "btnClearReport";
            btnClearReport.Size = new Size(130, 40);
            btnClearReport.TabIndex = 5;
            btnClearReport.Text = "Temizle";
            btnClearReport.UseVisualStyleBackColor = true;
            btnClearReport.Click += btnClearReport_Click_1;
            // 
            // lblReportSummary
            // 
            lblReportSummary.AutoSize = true;
            lblReportSummary.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblReportSummary.Location = new Point(30, 615);
            lblReportSummary.Name = "lblReportSummary";
            lblReportSummary.Size = new Size(331, 25);
            lblReportSummary.TabIndex = 4;
            lblReportSummary.Text = "Rapor Özeti: Henüz rapor oluşturulmadı.";
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AllowUserToDeleteRows = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.BackgroundColor = SystemColors.ButtonFace;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Location = new Point(30, 265);
            dgvReports.MultiSelect = false;
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.RowHeadersVisible = false;
            dgvReports.RowHeadersWidth = 51;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(1045, 330);
            dgvReports.TabIndex = 3;
            // 
            // grpReportFilters
            // 
            grpReportFilters.Controls.Add(btnGenerateReport);
            grpReportFilters.Controls.Add(dtpReportEndDat);
            grpReportFilters.Controls.Add(dtpReportEndDate);
            grpReportFilters.Controls.Add(dtpReportStartDate);
            grpReportFilters.Controls.Add(lblReportStartDate);
            grpReportFilters.Controls.Add(cmbReportType);
            grpReportFilters.Controls.Add(lblReportType);
            grpReportFilters.Location = new Point(30, 110);
            grpReportFilters.Name = "grpReportFilters";
            grpReportFilters.Size = new Size(1045, 130);
            grpReportFilters.TabIndex = 2;
            grpReportFilters.TabStop = false;
            grpReportFilters.Text = "Rapor Filtreleri";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(110, 80);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(130, 35);
            btnGenerateReport.TabIndex = 6;
            btnGenerateReport.Text = "Raporu Getir";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click_1;
            // 
            // dtpReportEndDat
            // 
            dtpReportEndDat.Location = new Point(740, 30);
            dtpReportEndDat.Name = "dtpReportEndDat";
            dtpReportEndDat.Size = new Size(170, 27);
            dtpReportEndDat.TabIndex = 5;
            // 
            // dtpReportEndDate
            // 
            dtpReportEndDate.AutoSize = true;
            dtpReportEndDate.Location = new Point(655, 35);
            dtpReportEndDate.Name = "dtpReportEndDate";
            dtpReportEndDate.Size = new Size(76, 20);
            dtpReportEndDate.TabIndex = 4;
            dtpReportEndDate.Text = "Bitiş Tarihi";
            // 
            // dtpReportStartDate
            // 
            dtpReportStartDate.Location = new Point(465, 30);
            dtpReportStartDate.Name = "dtpReportStartDate";
            dtpReportStartDate.Size = new Size(170, 27);
            dtpReportStartDate.TabIndex = 3;
            dtpReportStartDate.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lblReportStartDate
            // 
            lblReportStartDate.AutoSize = true;
            lblReportStartDate.Location = new Point(355, 35);
            lblReportStartDate.Name = "lblReportStartDate";
            lblReportStartDate.Size = new Size(111, 20);
            lblReportStartDate.TabIndex = 2;
            lblReportStartDate.Text = "Başlangıç Tarihi";
            // 
            // cmbReportType
            // 
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "Satış Raporu", "Stok Raporu", "Satın Alma Raporu" });
            cmbReportType.Location = new Point(118, 36);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(151, 28);
            cmbReportType.TabIndex = 1;
            // 
            // lblReportType
            // 
            lblReportType.AutoSize = true;
            lblReportType.Location = new Point(20, 35);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(82, 20);
            lblReportType.TabIndex = 0;
            lblReportType.Text = "Rapor Türü";
            // 
            // lblReportsDescription
            // 
            lblReportsDescription.AutoSize = true;
            lblReportsDescription.Location = new Point(32, 68);
            lblReportsDescription.Name = "lblReportsDescription";
            lblReportsDescription.Size = new Size(250, 20);
            lblReportsDescription.TabIndex = 1;
            lblReportsDescription.Text = "Satış ve stok raporlarını görüntüleyin";
            // 
            // lblReportsTitle
            // 
            lblReportsTitle.AutoSize = true;
            lblReportsTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblReportsTitle.Location = new Point(30, 25);
            lblReportsTitle.Name = "lblReportsTitle";
            lblReportsTitle.Size = new Size(146, 46);
            lblReportsTitle.TabIndex = 0;
            lblReportsTitle.Text = "Raporlar\n";
            // 
            // FrmReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlReportsMain);
            Name = "FrmReports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Raporlar";
            pnlReportsMain.ResumeLayout(false);
            pnlReportsMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            grpReportFilters.ResumeLayout(false);
            grpReportFilters.PerformLayout();
            ResumeLayout(false);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel pnlReportsMain;
        private Label lblReportsDescription;
        private Label lblReportsTitle;
        private GroupBox grpReportFilters;
        private DateTimePicker dtpReportStartDate;
        private Label lblReportStartDate;
        private ComboBox cmbReportType;
        private Label lblReportType;
        private DateTimePicker dtpReportEndDat;
        private Label dtpReportEndDate;
        private DataGridView dgvReports;
        private Button btnGenerateReport;
        private Button btnClearReport;
        private Label lblReportSummary;
    }
}