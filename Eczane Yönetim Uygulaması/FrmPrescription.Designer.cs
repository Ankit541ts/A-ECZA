namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmPrescription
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
            pnlPrescriptionSearch = new Panel();
            btnPrescriptionSearch = new Button();
            txtPrescriptionSearch = new TextBox();
            lblPrescriptionSearch = new Label();
            lblPrescriptionSearchTitle = new Label();
            pnlPrescriptionPatientInfo = new Panel();
            lblPrescriptionPatientPhone = new Label();
            lblPrescriptionPatientName = new Label();
            lblPrescriptionPatientTC = new Label();
            lblPrescriptionPatientTitle = new Label();
            pnlPrescriptionDetails = new Panel();
            cmbPrescriptionType = new ComboBox();
            lblPrescriptionType = new Label();
            dtpPrescriptionDate = new DateTimePicker();
            lblPrescriptionDate = new Label();
            txtDoctorName = new TextBox();
            lblDoctorName = new Label();
            lblPrescriptionDetailsTitle = new Label();
            pnlPrescriptionMedicines = new Panel();
            dgvPrescriptionMedicines = new DataGridView();
            colMedicineCode = new DataGridViewTextBoxColumn();
            colMedicineName = new DataGridViewTextBoxColumn();
            colMedicineQuantity = new DataGridViewTextBoxColumn();
            colMedicineUsage = new DataGridViewTextBoxColumn();
            colMedicineDuration = new DataGridViewTextBoxColumn();
            colMedicineDeliveryStatus = new DataGridViewTextBoxColumn();
            lblPrescriptionMedicinesTitle = new Label();
            btnAddPrescription = new Button();
            btnSavePrescription = new Button();
            btnAddMedicine = new Button();
            btnDeliverPrescription = new Button();
            btnPatientHistory = new Button();
            pnlPrescriptionSearch.SuspendLayout();
            pnlPrescriptionPatientInfo.SuspendLayout();
            pnlPrescriptionDetails.SuspendLayout();
            pnlPrescriptionMedicines.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionMedicines).BeginInit();
            SuspendLayout();
            // 
            // pnlPrescriptionSearch
            // 
            pnlPrescriptionSearch.BackColor = SystemColors.GradientActiveCaption;
            pnlPrescriptionSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlPrescriptionSearch.Controls.Add(btnPrescriptionSearch);
            pnlPrescriptionSearch.Controls.Add(txtPrescriptionSearch);
            pnlPrescriptionSearch.Controls.Add(lblPrescriptionSearch);
            pnlPrescriptionSearch.Controls.Add(lblPrescriptionSearchTitle);
            pnlPrescriptionSearch.Location = new Point(15, 15);
            pnlPrescriptionSearch.Name = "pnlPrescriptionSearch";
            pnlPrescriptionSearch.Size = new Size(1210, 110);
            pnlPrescriptionSearch.TabIndex = 0;
            // 
            // btnPrescriptionSearch
            // 
            btnPrescriptionSearch.Location = new Point(700, 45);
            btnPrescriptionSearch.Name = "btnPrescriptionSearch";
            btnPrescriptionSearch.Size = new Size(110, 35);
            btnPrescriptionSearch.TabIndex = 3;
            btnPrescriptionSearch.Text = "ARA";
            btnPrescriptionSearch.UseVisualStyleBackColor = true;
            btnPrescriptionSearch.Click += btnPrescriptionSearch_Click;
            // 
            // txtPrescriptionSearch
            // 
            txtPrescriptionSearch.Location = new Point(280, 48);
            txtPrescriptionSearch.Name = "txtPrescriptionSearch";
            txtPrescriptionSearch.Size = new Size(400, 27);
            txtPrescriptionSearch.TabIndex = 2;
            // 
            // lblPrescriptionSearch
            // 
            lblPrescriptionSearch.AutoSize = true;
            lblPrescriptionSearch.Location = new Point(15, 55);
            lblPrescriptionSearch.Name = "lblPrescriptionSearch";
            lblPrescriptionSearch.Size = new Size(236, 20);
            lblPrescriptionSearch.TabIndex = 1;
            lblPrescriptionSearch.Text = "Reçete No / Hasta T.C. / Hasta Adı";
            // 
            // lblPrescriptionSearchTitle
            // 
            lblPrescriptionSearchTitle.AutoSize = true;
            lblPrescriptionSearchTitle.Location = new Point(15, 10);
            lblPrescriptionSearchTitle.Name = "lblPrescriptionSearchTitle";
            lblPrescriptionSearchTitle.Size = new Size(92, 20);
            lblPrescriptionSearchTitle.TabIndex = 0;
            lblPrescriptionSearchTitle.Text = "REÇETE ARA";
            // 
            // pnlPrescriptionPatientInfo
            // 
            pnlPrescriptionPatientInfo.BackColor = SystemColors.GradientActiveCaption;
            pnlPrescriptionPatientInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlPrescriptionPatientInfo.Controls.Add(lblPrescriptionPatientPhone);
            pnlPrescriptionPatientInfo.Controls.Add(lblPrescriptionPatientName);
            pnlPrescriptionPatientInfo.Controls.Add(lblPrescriptionPatientTC);
            pnlPrescriptionPatientInfo.Controls.Add(lblPrescriptionPatientTitle);
            pnlPrescriptionPatientInfo.Location = new Point(15, 140);
            pnlPrescriptionPatientInfo.Name = "pnlPrescriptionPatientInfo";
            pnlPrescriptionPatientInfo.Size = new Size(590, 200);
            pnlPrescriptionPatientInfo.TabIndex = 1;
            // 
            // lblPrescriptionPatientPhone
            // 
            lblPrescriptionPatientPhone.AutoSize = true;
            lblPrescriptionPatientPhone.Location = new Point(15, 145);
            lblPrescriptionPatientPhone.Name = "lblPrescriptionPatientPhone";
            lblPrescriptionPatientPhone.Size = new Size(61, 20);
            lblPrescriptionPatientPhone.TabIndex = 3;
            lblPrescriptionPatientPhone.Text = "\tTelefon:";
            // 
            // lblPrescriptionPatientName
            // 
            lblPrescriptionPatientName.AutoSize = true;
            lblPrescriptionPatientName.Location = new Point(15, 100);
            lblPrescriptionPatientName.Name = "lblPrescriptionPatientName";
            lblPrescriptionPatientName.Size = new Size(126, 20);
            lblPrescriptionPatientName.TabIndex = 2;
            lblPrescriptionPatientName.Text = "\tHasta Adı Soyadı:";
            // 
            // lblPrescriptionPatientTC
            // 
            lblPrescriptionPatientTC.AutoSize = true;
            lblPrescriptionPatientTC.Location = new Point(15, 55);
            lblPrescriptionPatientTC.Name = "lblPrescriptionPatientTC";
            lblPrescriptionPatientTC.Size = new Size(104, 20);
            lblPrescriptionPatientTC.TabIndex = 1;
            lblPrescriptionPatientTC.Text = "T.C. Kimlik No:";
            // 
            // lblPrescriptionPatientTitle
            // 
            lblPrescriptionPatientTitle.AutoSize = true;
            lblPrescriptionPatientTitle.Location = new Point(15, 10);
            lblPrescriptionPatientTitle.Name = "lblPrescriptionPatientTitle";
            lblPrescriptionPatientTitle.Size = new Size(121, 20);
            lblPrescriptionPatientTitle.TabIndex = 0;
            lblPrescriptionPatientTitle.Text = "\tHASTA BİLGİLERİ";
            // 
            // pnlPrescriptionDetails
            // 
            pnlPrescriptionDetails.BackColor = SystemColors.GradientActiveCaption;
            pnlPrescriptionDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlPrescriptionDetails.Controls.Add(cmbPrescriptionType);
            pnlPrescriptionDetails.Controls.Add(lblPrescriptionType);
            pnlPrescriptionDetails.Controls.Add(dtpPrescriptionDate);
            pnlPrescriptionDetails.Controls.Add(lblPrescriptionDate);
            pnlPrescriptionDetails.Controls.Add(txtDoctorName);
            pnlPrescriptionDetails.Controls.Add(lblDoctorName);
            pnlPrescriptionDetails.Controls.Add(lblPrescriptionDetailsTitle);
            pnlPrescriptionDetails.Location = new Point(635, 140);
            pnlPrescriptionDetails.Name = "pnlPrescriptionDetails";
            pnlPrescriptionDetails.Size = new Size(590, 200);
            pnlPrescriptionDetails.TabIndex = 2;
            // 
            // cmbPrescriptionType
            // 
            cmbPrescriptionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrescriptionType.FormattingEnabled = true;
            cmbPrescriptionType.Items.AddRange(new object[] { "E-Reçete", "Kağıt Reçete", "Normal Reçete" });
            cmbPrescriptionType.Location = new Point(150, 138);
            cmbPrescriptionType.Name = "cmbPrescriptionType";
            cmbPrescriptionType.Size = new Size(400, 28);
            cmbPrescriptionType.TabIndex = 6;
            // 
            // lblPrescriptionType
            // 
            lblPrescriptionType.AutoSize = true;
            lblPrescriptionType.Location = new Point(15, 145);
            lblPrescriptionType.Name = "lblPrescriptionType";
            lblPrescriptionType.Size = new Size(90, 20);
            lblPrescriptionType.TabIndex = 5;
            lblPrescriptionType.Text = "Reçete Türü:";
            // 
            // dtpPrescriptionDate
            // 
            dtpPrescriptionDate.Format = DateTimePickerFormat.Short;
            dtpPrescriptionDate.Location = new Point(150, 93);
            dtpPrescriptionDate.Name = "dtpPrescriptionDate";
            dtpPrescriptionDate.Size = new Size(400, 27);
            dtpPrescriptionDate.TabIndex = 4;
            // 
            // lblPrescriptionDate
            // 
            lblPrescriptionDate.AutoSize = true;
            lblPrescriptionDate.Location = new Point(15, 100);
            lblPrescriptionDate.Name = "lblPrescriptionDate";
            lblPrescriptionDate.Size = new Size(96, 20);
            lblPrescriptionDate.TabIndex = 3;
            lblPrescriptionDate.Text = "Reçete Tarihi:";
            // 
            // txtDoctorName
            // 
            txtDoctorName.Location = new Point(150, 48);
            txtDoctorName.Name = "txtDoctorName";
            txtDoctorName.Size = new Size(400, 27);
            txtDoctorName.TabIndex = 2;
            // 
            // lblDoctorName
            // 
            lblDoctorName.AutoSize = true;
            lblDoctorName.Location = new Point(15, 55);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(85, 20);
            lblDoctorName.TabIndex = 1;
            lblDoctorName.Text = "Doktor Adı:";
            // 
            // lblPrescriptionDetailsTitle
            // 
            lblPrescriptionDetailsTitle.AutoSize = true;
            lblPrescriptionDetailsTitle.Location = new Point(15, 10);
            lblPrescriptionDetailsTitle.Name = "lblPrescriptionDetailsTitle";
            lblPrescriptionDetailsTitle.Size = new Size(125, 20);
            lblPrescriptionDetailsTitle.TabIndex = 0;
            lblPrescriptionDetailsTitle.Text = "REÇETE BİLGİLERİ";
            // 
            // pnlPrescriptionMedicines
            // 
            pnlPrescriptionMedicines.AutoSize = true;
            pnlPrescriptionMedicines.BackColor = SystemColors.GradientActiveCaption;
            pnlPrescriptionMedicines.BorderStyle = BorderStyle.FixedSingle;
            pnlPrescriptionMedicines.Controls.Add(dgvPrescriptionMedicines);
            pnlPrescriptionMedicines.Controls.Add(lblPrescriptionMedicinesTitle);
            pnlPrescriptionMedicines.Location = new Point(15, 355);
            pnlPrescriptionMedicines.Name = "pnlPrescriptionMedicines";
            pnlPrescriptionMedicines.Size = new Size(1200, 270);
            pnlPrescriptionMedicines.TabIndex = 3;
            // 
            // dgvPrescriptionMedicines
            // 
            dgvPrescriptionMedicines.AllowUserToAddRows = false;
            dgvPrescriptionMedicines.AllowUserToDeleteRows = false;
            dgvPrescriptionMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptionMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrescriptionMedicines.Columns.AddRange(new DataGridViewColumn[] { colMedicineCode, colMedicineName, colMedicineQuantity, colMedicineUsage, colMedicineDuration, colMedicineDeliveryStatus });
            dgvPrescriptionMedicines.Location = new Point(15, 45);
            dgvPrescriptionMedicines.MultiSelect = false;
            dgvPrescriptionMedicines.Name = "dgvPrescriptionMedicines";
            dgvPrescriptionMedicines.ReadOnly = true;
            dgvPrescriptionMedicines.RowHeadersWidth = 51;
            dgvPrescriptionMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrescriptionMedicines.Size = new Size(1165, 205);
            dgvPrescriptionMedicines.TabIndex = 1;
            dgvPrescriptionMedicines.CellContentClick += dgvPrescriptionMedicines_CellContentClick;
            // 
            // colMedicineCode
            // 
            colMedicineCode.HeaderText = "İlaç Kodu";
            colMedicineCode.MinimumWidth = 6;
            colMedicineCode.Name = "colMedicineCode";
            colMedicineCode.ReadOnly = true;
            // 
            // colMedicineName
            // 
            colMedicineName.HeaderText = "İlaç Adı";
            colMedicineName.MinimumWidth = 6;
            colMedicineName.Name = "colMedicineName";
            colMedicineName.ReadOnly = true;
            // 
            // colMedicineQuantity
            // 
            colMedicineQuantity.HeaderText = "Miktar";
            colMedicineQuantity.MinimumWidth = 6;
            colMedicineQuantity.Name = "colMedicineQuantity";
            colMedicineQuantity.ReadOnly = true;
            // 
            // colMedicineUsage
            // 
            colMedicineUsage.HeaderText = "Kullanım Talimatı";
            colMedicineUsage.MinimumWidth = 6;
            colMedicineUsage.Name = "colMedicineUsage";
            colMedicineUsage.ReadOnly = true;
            // 
            // colMedicineDuration
            // 
            colMedicineDuration.HeaderText = "Kullanım Süresi";
            colMedicineDuration.MinimumWidth = 6;
            colMedicineDuration.Name = "colMedicineDuration";
            colMedicineDuration.ReadOnly = true;
            // 
            // colMedicineDeliveryStatus
            // 
            colMedicineDeliveryStatus.HeaderText = "Teslim Durumu";
            colMedicineDeliveryStatus.MinimumWidth = 6;
            colMedicineDeliveryStatus.Name = "colMedicineDeliveryStatus";
            colMedicineDeliveryStatus.ReadOnly = true;
            // 
            // lblPrescriptionMedicinesTitle
            // 
            lblPrescriptionMedicinesTitle.AutoSize = true;
            lblPrescriptionMedicinesTitle.Location = new Point(15, 10);
            lblPrescriptionMedicinesTitle.Name = "lblPrescriptionMedicinesTitle";
            lblPrescriptionMedicinesTitle.Size = new Size(126, 20);
            lblPrescriptionMedicinesTitle.TabIndex = 0;
            lblPrescriptionMedicinesTitle.Text = "Reçetedeki İlaçlar";
            // 
            // btnAddPrescription
            // 
            btnAddPrescription.Location = new Point(15, 650);
            btnAddPrescription.Name = "btnAddPrescription";
            btnAddPrescription.Size = new Size(180, 45);
            btnAddPrescription.TabIndex = 4;
            btnAddPrescription.Text = "Yeni Reçete";
            btnAddPrescription.UseVisualStyleBackColor = true;
            // 
            // btnSavePrescription
            // 
            btnSavePrescription.Location = new Point(210, 650);
            btnSavePrescription.Name = "btnSavePrescription";
            btnSavePrescription.Size = new Size(180, 45);
            btnSavePrescription.TabIndex = 5;
            btnSavePrescription.Text = "Reçeteyi Kaydet";
            btnSavePrescription.UseVisualStyleBackColor = true;
            btnSavePrescription.Click += btnSavePrescription_Click;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.Location = new Point(405, 650);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(180, 45);
            btnAddMedicine.TabIndex = 6;
            btnAddMedicine.Text = "İlaç Ekle";
            btnAddMedicine.UseVisualStyleBackColor = true;
            btnAddMedicine.Click += btnAddMedicine_Click;
            // 
            // btnDeliverPrescription
            // 
            btnDeliverPrescription.Location = new Point(600, 650);
            btnDeliverPrescription.Name = "btnDeliverPrescription";
            btnDeliverPrescription.Size = new Size(180, 45);
            btnDeliverPrescription.TabIndex = 7;
            btnDeliverPrescription.Text = "İlaç Teslim Et\t";
            btnDeliverPrescription.UseVisualStyleBackColor = true;
            btnDeliverPrescription.Click += btnDeliverPrescription_Click;
            // 
            // btnPatientHistory
            // 
            btnPatientHistory.Location = new Point(812, 650);
            btnPatientHistory.Name = "btnPatientHistory";
            btnPatientHistory.Size = new Size(149, 45);
            btnPatientHistory.TabIndex = 6;
            btnPatientHistory.Text = "GEÇMİŞ REÇETELER";
            btnPatientHistory.UseVisualStyleBackColor = true;
            btnPatientHistory.Click += btnPatientHistory_Click;
            // 
            // FrmPrescription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1232, 753);
            Controls.Add(btnPatientHistory);
            Controls.Add(btnDeliverPrescription);
            Controls.Add(btnAddMedicine);
            Controls.Add(btnSavePrescription);
            Controls.Add(btnAddPrescription);
            Controls.Add(pnlPrescriptionMedicines);
            Controls.Add(pnlPrescriptionDetails);
            Controls.Add(pnlPrescriptionPatientInfo);
            Controls.Add(pnlPrescriptionSearch);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "FrmPrescription";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Reçete Yönetimi";
            Load += FrmPrescription_Load;
            pnlPrescriptionSearch.ResumeLayout(false);
            pnlPrescriptionSearch.PerformLayout();
            pnlPrescriptionPatientInfo.ResumeLayout(false);
            pnlPrescriptionPatientInfo.PerformLayout();
            pnlPrescriptionDetails.ResumeLayout(false);
            pnlPrescriptionDetails.PerformLayout();
            pnlPrescriptionMedicines.ResumeLayout(false);
            pnlPrescriptionMedicines.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionMedicines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlPrescriptionSearch;
        private TextBox txtPrescriptionSearch;
        private Label lblPrescriptionSearch;
        private Label lblPrescriptionSearchTitle;
        private Button btnPrescriptionSearch;
        private Panel pnlPrescriptionPatientInfo;
        private Label label4;
        private Label label3;
        private Label lblPrescriptionPatientTC;
        private Label lblPrescriptionPatientName;
        private Label lblPrescriptionPatientPhone;
        private Label lblPrescriptionPatientTitle;
        private Panel pnlPrescriptionDetails;
        private Label lblDoctorName;
        private Label lblPrescriptionDetailsTitle;
        private ComboBox cmbPrescriptionType;
        private Label lblPrescriptionType;
        private DateTimePicker dtpPrescriptionDate;
        private Label lblPrescriptionDate;
        private TextBox txtDoctorName;
        private Panel pnlPrescriptionMedicines;
        private DataGridView dgvPrescriptionMedicines;
        private Label lblPrescriptionMedicinesTitle;
        private DataGridViewTextBoxColumn colMedicineCode;
        private DataGridViewTextBoxColumn colMedicineName;
        private DataGridViewTextBoxColumn colMedicineQuantity;
        private DataGridViewTextBoxColumn colMedicineUsage;
        private DataGridViewTextBoxColumn colMedicineDuration;
        private DataGridViewTextBoxColumn colMedicineDeliveryStatus;
        private Button btnAddPrescription;
        private Button btnSavePrescription;
        private Button btnAddMedicine;
        private Button btnPatientHistory;
        private Button button2;
        private Button button3;
        private Button btnDeliverPrescription;
    }
}