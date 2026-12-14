namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmPatientHistory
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
            pnlHistoryPatientInfo = new Panel();
            lblHistoryPatientTC = new Label();
            lblHistoryPatientName = new Label();
            lblHistoryPatientTitle = new Label();
            pnlPrescriptionHistory = new Panel();
            dgvPrescriptionHistory = new DataGridView();
            ReceteId = new DataGridViewTextBoxColumn();
            DoktorAdi = new DataGridViewTextBoxColumn();
            ReceteTarihi = new DataGridViewTextBoxColumn();
            ReceteTuru = new DataGridViewTextBoxColumn();
            ReceteDurumu = new DataGridViewTextBoxColumn();
            Acıklama = new DataGridViewTextBoxColumn();
            lblPrescriptionHistoryTitle = new Label();
            pnlMedicineDeliveryHistory = new Panel();
            dvgMedicineDeliveryHistory = new DataGridView();
            IlacKodu = new DataGridViewTextBoxColumn();
            IlacAdi = new DataGridViewTextBoxColumn();
            Miktar = new DataGridViewTextBoxColumn();
            ReceteTarih = new DataGridViewTextBoxColumn();
            KullanımSuresi = new DataGridViewTextBoxColumn();
            TeslimDurumu = new DataGridViewTextBoxColumn();
            lblMedicineDeliveryHistoryTitle = new Label();
            pnlHistoryPatientInfo.SuspendLayout();
            pnlPrescriptionHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionHistory).BeginInit();
            pnlMedicineDeliveryHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgMedicineDeliveryHistory).BeginInit();
            SuspendLayout();
            // 
            // pnlHistoryPatientInfo
            // 
            pnlHistoryPatientInfo.BackColor = SystemColors.GradientActiveCaption;
            pnlHistoryPatientInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlHistoryPatientInfo.Controls.Add(lblHistoryPatientTC);
            pnlHistoryPatientInfo.Controls.Add(lblHistoryPatientName);
            pnlHistoryPatientInfo.Controls.Add(lblHistoryPatientTitle);
            pnlHistoryPatientInfo.Location = new Point(20, 20);
            pnlHistoryPatientInfo.Name = "pnlHistoryPatientInfo";
            pnlHistoryPatientInfo.Size = new Size(1040, 130);
            pnlHistoryPatientInfo.TabIndex = 0;
            // 
            // lblHistoryPatientTC
            // 
            lblHistoryPatientTC.AutoSize = true;
            lblHistoryPatientTC.Location = new Point(400, 50);
            lblHistoryPatientTC.Name = "lblHistoryPatientTC";
            lblHistoryPatientTC.Size = new Size(114, 20);
            lblHistoryPatientTC.TabIndex = 2;
            lblHistoryPatientTC.Text = "T.C. Kimlik No: -";
            // 
            // lblHistoryPatientName
            // 
            lblHistoryPatientName.AutoSize = true;
            lblHistoryPatientName.Location = new Point(15, 50);
            lblHistoryPatientName.Name = "lblHistoryPatientName";
            lblHistoryPatientName.Size = new Size(136, 20);
            lblHistoryPatientName.TabIndex = 1;
            lblHistoryPatientName.Text = "Hasta Adı Soyadı: -";
            // 
            // lblHistoryPatientTitle
            // 
            lblHistoryPatientTitle.AutoSize = true;
            lblHistoryPatientTitle.Location = new Point(15, 10);
            lblHistoryPatientTitle.Name = "lblHistoryPatientTitle";
            lblHistoryPatientTitle.Size = new Size(121, 20);
            lblHistoryPatientTitle.TabIndex = 0;
            lblHistoryPatientTitle.Text = "HASTA BİLGİLERİ";
            // 
            // pnlPrescriptionHistory
            // 
            pnlPrescriptionHistory.BackColor = SystemColors.GradientActiveCaption;
            pnlPrescriptionHistory.BorderStyle = BorderStyle.FixedSingle;
            pnlPrescriptionHistory.Controls.Add(dgvPrescriptionHistory);
            pnlPrescriptionHistory.Controls.Add(lblPrescriptionHistoryTitle);
            pnlPrescriptionHistory.Location = new Point(20, 170);
            pnlPrescriptionHistory.Name = "pnlPrescriptionHistory";
            pnlPrescriptionHistory.Size = new Size(1040, 230);
            pnlPrescriptionHistory.TabIndex = 1;
            // 
            // dgvPrescriptionHistory
            // 
            dgvPrescriptionHistory.AllowUserToAddRows = false;
            dgvPrescriptionHistory.AllowUserToDeleteRows = false;
            dgvPrescriptionHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptionHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrescriptionHistory.Columns.AddRange(new DataGridViewColumn[] { ReceteId, DoktorAdi, ReceteTarihi, ReceteTuru, ReceteDurumu, Acıklama });
            dgvPrescriptionHistory.Location = new Point(15, 45);
            dgvPrescriptionHistory.MultiSelect = false;
            dgvPrescriptionHistory.Name = "dgvPrescriptionHistory";
            dgvPrescriptionHistory.RowHeadersVisible = false;
            dgvPrescriptionHistory.RowHeadersWidth = 51;
            dgvPrescriptionHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrescriptionHistory.Size = new Size(1005, 170);
            dgvPrescriptionHistory.TabIndex = 1;
            // 
            // ReceteId
            // 
            ReceteId.HeaderText = "Reçete No";
            ReceteId.MinimumWidth = 6;
            ReceteId.Name = "ReceteId";
            // 
            // DoktorAdi
            // 
            DoktorAdi.HeaderText = "Doktor Adı";
            DoktorAdi.MinimumWidth = 6;
            DoktorAdi.Name = "DoktorAdi";
            // 
            // ReceteTarihi
            // 
            ReceteTarihi.HeaderText = "Reçete Tarihi";
            ReceteTarihi.MinimumWidth = 6;
            ReceteTarihi.Name = "ReceteTarihi";
            // 
            // ReceteTuru
            // 
            ReceteTuru.HeaderText = "Reçete Türü";
            ReceteTuru.MinimumWidth = 6;
            ReceteTuru.Name = "ReceteTuru";
            // 
            // ReceteDurumu
            // 
            ReceteDurumu.HeaderText = "Durum";
            ReceteDurumu.MinimumWidth = 6;
            ReceteDurumu.Name = "ReceteDurumu";
            // 
            // Acıklama
            // 
            Acıklama.HeaderText = "Açıklama";
            Acıklama.MinimumWidth = 6;
            Acıklama.Name = "Acıklama";
            // 
            // lblPrescriptionHistoryTitle
            // 
            lblPrescriptionHistoryTitle.AutoSize = true;
            lblPrescriptionHistoryTitle.Location = new Point(15, 10);
            lblPrescriptionHistoryTitle.Name = "lblPrescriptionHistoryTitle";
            lblPrescriptionHistoryTitle.Size = new Size(119, 20);
            lblPrescriptionHistoryTitle.TabIndex = 0;
            lblPrescriptionHistoryTitle.Text = "REÇETE GEÇMİŞİ";
            // 
            // pnlMedicineDeliveryHistory
            // 
            pnlMedicineDeliveryHistory.BackColor = SystemColors.GradientActiveCaption;
            pnlMedicineDeliveryHistory.Controls.Add(dvgMedicineDeliveryHistory);
            pnlMedicineDeliveryHistory.Controls.Add(lblMedicineDeliveryHistoryTitle);
            pnlMedicineDeliveryHistory.Location = new Point(20, 420);
            pnlMedicineDeliveryHistory.Name = "pnlMedicineDeliveryHistory";
            pnlMedicineDeliveryHistory.Size = new Size(1040, 210);
            pnlMedicineDeliveryHistory.TabIndex = 2;
            pnlMedicineDeliveryHistory.Paint += pnlMedicineDeliveryHistory_Paint;
            // 
            // dvgMedicineDeliveryHistory
            // 
            dvgMedicineDeliveryHistory.AllowUserToAddRows = false;
            dvgMedicineDeliveryHistory.AllowUserToDeleteRows = false;
            dvgMedicineDeliveryHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgMedicineDeliveryHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgMedicineDeliveryHistory.Columns.AddRange(new DataGridViewColumn[] { IlacKodu, IlacAdi, Miktar, ReceteTarih, KullanımSuresi, TeslimDurumu });
            dvgMedicineDeliveryHistory.Location = new Point(15, 45);
            dvgMedicineDeliveryHistory.MultiSelect = false;
            dvgMedicineDeliveryHistory.Name = "dvgMedicineDeliveryHistory";
            dvgMedicineDeliveryHistory.ReadOnly = true;
            dvgMedicineDeliveryHistory.RowHeadersVisible = false;
            dvgMedicineDeliveryHistory.RowHeadersWidth = 51;
            dvgMedicineDeliveryHistory.Size = new Size(1005, 150);
            dvgMedicineDeliveryHistory.TabIndex = 1;
            dvgMedicineDeliveryHistory.CellContentClick += dvgMedicineDeliveryHistory_CellContentClick;
            // 
            // IlacKodu
            // 
            IlacKodu.HeaderText = "İlaç Kodu";
            IlacKodu.MinimumWidth = 6;
            IlacKodu.Name = "IlacKodu";
            IlacKodu.ReadOnly = true;
            // 
            // IlacAdi
            // 
            IlacAdi.HeaderText = "İlaç Adı";
            IlacAdi.MinimumWidth = 6;
            IlacAdi.Name = "IlacAdi";
            IlacAdi.ReadOnly = true;
            // 
            // Miktar
            // 
            Miktar.HeaderText = "Miktar";
            Miktar.MinimumWidth = 6;
            Miktar.Name = "Miktar";
            Miktar.ReadOnly = true;
            // 
            // ReceteTarih
            // 
            ReceteTarih.HeaderText = "Reçete Tarihi";
            ReceteTarih.MinimumWidth = 6;
            ReceteTarih.Name = "ReceteTarih";
            ReceteTarih.ReadOnly = true;
            // 
            // KullanımSuresi
            // 
            KullanımSuresi.HeaderText = "Kullanım Süresi";
            KullanımSuresi.MinimumWidth = 6;
            KullanımSuresi.Name = "KullanımSuresi";
            KullanımSuresi.ReadOnly = true;
            // 
            // TeslimDurumu
            // 
            TeslimDurumu.HeaderText = "Teslim Durumu";
            TeslimDurumu.MinimumWidth = 6;
            TeslimDurumu.Name = "TeslimDurumu";
            TeslimDurumu.ReadOnly = true;
            // 
            // lblMedicineDeliveryHistoryTitle
            // 
            lblMedicineDeliveryHistoryTitle.AutoSize = true;
            lblMedicineDeliveryHistoryTitle.Location = new Point(15, 10);
            lblMedicineDeliveryHistoryTitle.Name = "lblMedicineDeliveryHistoryTitle";
            lblMedicineDeliveryHistoryTitle.Size = new Size(168, 20);
            lblMedicineDeliveryHistoryTitle.TabIndex = 0;
            lblMedicineDeliveryHistoryTitle.Text = "İLAÇ TESLİMAT GEÇMİŞİ";
            // 
            // FrmPatientHistory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 770);
            Controls.Add(pnlMedicineDeliveryHistory);
            Controls.Add(pnlPrescriptionHistory);
            Controls.Add(pnlHistoryPatientInfo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPatientHistory";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Hasta Geçmişi";
            Load += FrmPatientHistory_Load;
            pnlHistoryPatientInfo.ResumeLayout(false);
            pnlHistoryPatientInfo.PerformLayout();
            pnlPrescriptionHistory.ResumeLayout(false);
            pnlPrescriptionHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionHistory).EndInit();
            pnlMedicineDeliveryHistory.ResumeLayout(false);
            pnlMedicineDeliveryHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgMedicineDeliveryHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHistoryPatientInfo;
        private Label lblHistoryPatientTC;
        private Label lblHistoryPatientName;
        private Label lblHistoryPatientTitle;
        private Panel pnlPrescriptionHistory;
        private DataGridView dgvPrescriptionHistory;
        private Label lblPrescriptionHistoryTitle;
        private Panel pnlMedicineDeliveryHistory;
        private DataGridView dvgMedicineDeliveryHistory;
        private Label lblMedicineDeliveryHistoryTitle;
        private DataGridViewTextBoxColumn ReceteId;
        private DataGridViewTextBoxColumn DoktorAdi;
        private DataGridViewTextBoxColumn ReceteTarihi;
        private DataGridViewTextBoxColumn ReceteTuru;
        private DataGridViewTextBoxColumn ReceteDurumu;
        private DataGridViewTextBoxColumn Acıklama;
        private DataGridViewTextBoxColumn IlacKodu;
        private DataGridViewTextBoxColumn IlacAdi;
        private DataGridViewTextBoxColumn Miktar;
        private DataGridViewTextBoxColumn ReceteTarih;
        private DataGridViewTextBoxColumn KullanımSuresi;
        private DataGridViewTextBoxColumn TeslimDurumu;
    }
}