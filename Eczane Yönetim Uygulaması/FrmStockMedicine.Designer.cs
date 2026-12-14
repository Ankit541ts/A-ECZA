namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmStockMedicine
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
            lblAddMedicineTitle = new Label();
            lblMedicineCode = new Label();
            txtMedicineCode = new TextBox();
            lblMedicineName = new Label();
            txtMedicineName = new TextBox();
            lblMedicineBarcode = new Label();
            txtMedicineBarcode = new TextBox();
            lblMedicineCategory = new Label();
            cmbMedicineCategory = new ComboBox();
            pnlAddMedicine = new Panel();
            btnCancelStockMedicin = new Button();
            btnSaveStockMedicine = new Button();
            dtpMedicineExpiryDate = new DateTimePicker();
            lblMedicineExpiryDate = new Label();
            txtMedicineStockQuantity = new TextBox();
            lblMedicineStockQuantity = new Label();
            txtMedicinePrice = new TextBox();
            lblMedicinePrice = new Label();
            pnlAddMedicine.SuspendLayout();
            SuspendLayout();
            // 
            // lblAddMedicineTitle
            // 
            lblAddMedicineTitle.AutoSize = true;
            lblAddMedicineTitle.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAddMedicineTitle.Location = new Point(11, 13);
            lblAddMedicineTitle.Name = "lblAddMedicineTitle";
            lblAddMedicineTitle.Size = new Size(204, 41);
            lblAddMedicineTitle.TabIndex = 0;
            lblAddMedicineTitle.Text = "Yeni İlaç Kaydı";
            // 
            // lblMedicineCode
            // 
            lblMedicineCode.AutoSize = true;
            lblMedicineCode.Location = new Point(25, 77);
            lblMedicineCode.Name = "lblMedicineCode";
            lblMedicineCode.Size = new Size(74, 20);
            lblMedicineCode.TabIndex = 1;
            lblMedicineCode.Text = "İlaç Kodu:";
            // 
            // txtMedicineCode
            // 
            txtMedicineCode.Location = new Point(177, 77);
            txtMedicineCode.Name = "txtMedicineCode";
            txtMedicineCode.Size = new Size(350, 27);
            txtMedicineCode.TabIndex = 2;
            // 
            // lblMedicineName
            // 
            lblMedicineName.AutoSize = true;
            lblMedicineName.Location = new Point(23, 126);
            lblMedicineName.Name = "lblMedicineName";
            lblMedicineName.Size = new Size(62, 20);
            lblMedicineName.TabIndex = 3;
            lblMedicineName.Text = "İlaç Adı:";
            // 
            // txtMedicineName
            // 
            txtMedicineName.Location = new Point(177, 119);
            txtMedicineName.Name = "txtMedicineName";
            txtMedicineName.Size = new Size(350, 27);
            txtMedicineName.TabIndex = 4;
            // 
            // lblMedicineBarcode
            // 
            lblMedicineBarcode.AutoSize = true;
            lblMedicineBarcode.Location = new Point(25, 167);
            lblMedicineBarcode.Name = "lblMedicineBarcode";
            lblMedicineBarcode.Size = new Size(59, 20);
            lblMedicineBarcode.TabIndex = 5;
            lblMedicineBarcode.Text = "Barkod:";
            // 
            // txtMedicineBarcode
            // 
            txtMedicineBarcode.Location = new Point(177, 167);
            txtMedicineBarcode.Name = "txtMedicineBarcode";
            txtMedicineBarcode.Size = new Size(350, 27);
            txtMedicineBarcode.TabIndex = 6;
            // 
            // lblMedicineCategory
            // 
            lblMedicineCategory.AutoSize = true;
            lblMedicineCategory.Location = new Point(25, 210);
            lblMedicineCategory.Name = "lblMedicineCategory";
            lblMedicineCategory.Size = new Size(69, 20);
            lblMedicineCategory.TabIndex = 7;
            lblMedicineCategory.Text = "Kategori:";
            // 
            // cmbMedicineCategory
            // 
            cmbMedicineCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicineCategory.FormattingEnabled = true;
            cmbMedicineCategory.Items.AddRange(new object[] { "Ağrı Kesici", "Antibiyotik", "Vitamin", "Soğuk Algınlığı", "Mide İlaçları", "Dermatolojik", "Diğer" });
            cmbMedicineCategory.Location = new Point(177, 210);
            cmbMedicineCategory.Name = "cmbMedicineCategory";
            cmbMedicineCategory.Size = new Size(350, 28);
            cmbMedicineCategory.TabIndex = 8;
            // 
            // pnlAddMedicine
            // 
            pnlAddMedicine.Controls.Add(btnCancelStockMedicin);
            pnlAddMedicine.Controls.Add(btnSaveStockMedicine);
            pnlAddMedicine.Controls.Add(dtpMedicineExpiryDate);
            pnlAddMedicine.Controls.Add(lblMedicineExpiryDate);
            pnlAddMedicine.Controls.Add(txtMedicineStockQuantity);
            pnlAddMedicine.Controls.Add(lblMedicineStockQuantity);
            pnlAddMedicine.Controls.Add(txtMedicinePrice);
            pnlAddMedicine.Controls.Add(lblMedicinePrice);
            pnlAddMedicine.Controls.Add(lblAddMedicineTitle);
            pnlAddMedicine.Controls.Add(cmbMedicineCategory);
            pnlAddMedicine.Controls.Add(lblMedicineCode);
            pnlAddMedicine.Controls.Add(lblMedicineCategory);
            pnlAddMedicine.Controls.Add(txtMedicineCode);
            pnlAddMedicine.Controls.Add(txtMedicineBarcode);
            pnlAddMedicine.Controls.Add(lblMedicineName);
            pnlAddMedicine.Controls.Add(lblMedicineBarcode);
            pnlAddMedicine.Controls.Add(txtMedicineName);
            pnlAddMedicine.Location = new Point(14, 23);
            pnlAddMedicine.Name = "pnlAddMedicine";
            pnlAddMedicine.Size = new Size(605, 570);
            pnlAddMedicine.TabIndex = 9;
            // 
            // btnCancelStockMedicin
            // 
            btnCancelStockMedicin.Location = new Point(433, 417);
            btnCancelStockMedicin.Name = "btnCancelStockMedicin";
            btnCancelStockMedicin.Size = new Size(94, 29);
            btnCancelStockMedicin.TabIndex = 16;
            btnCancelStockMedicin.Text = "İptal";
            btnCancelStockMedicin.UseVisualStyleBackColor = true;
            btnCancelStockMedicin.Click += btnCancelStockMedicin_Click;
            // 
            // btnSaveStockMedicine
            // 
            btnSaveStockMedicine.Location = new Point(311, 417);
            btnSaveStockMedicine.Name = "btnSaveStockMedicine";
            btnSaveStockMedicine.Size = new Size(94, 29);
            btnSaveStockMedicine.TabIndex = 15;
            btnSaveStockMedicine.Text = "İlaç Kaydet";
            btnSaveStockMedicine.UseVisualStyleBackColor = true;
            btnSaveStockMedicine.Click += btnSaveStockMedicine_Click;
            // 
            // dtpMedicineExpiryDate
            // 
            dtpMedicineExpiryDate.Format = DateTimePickerFormat.Short;
            dtpMedicineExpiryDate.Location = new Point(177, 344);
            dtpMedicineExpiryDate.Name = "dtpMedicineExpiryDate";
            dtpMedicineExpiryDate.Size = new Size(350, 27);
            dtpMedicineExpiryDate.TabIndex = 14;
            // 
            // lblMedicineExpiryDate
            // 
            lblMedicineExpiryDate.AutoSize = true;
            lblMedicineExpiryDate.Location = new Point(25, 351);
            lblMedicineExpiryDate.Name = "lblMedicineExpiryDate";
            lblMedicineExpiryDate.Size = new Size(142, 20);
            lblMedicineExpiryDate.TabIndex = 13;
            lblMedicineExpiryDate.Text = "Son Kullanma Tarihi:";
            // 
            // txtMedicineStockQuantity
            // 
            txtMedicineStockQuantity.Location = new Point(177, 299);
            txtMedicineStockQuantity.Name = "txtMedicineStockQuantity";
            txtMedicineStockQuantity.Size = new Size(350, 27);
            txtMedicineStockQuantity.TabIndex = 12;
            // 
            // lblMedicineStockQuantity
            // 
            lblMedicineStockQuantity.AutoSize = true;
            lblMedicineStockQuantity.Location = new Point(25, 299);
            lblMedicineStockQuantity.Name = "lblMedicineStockQuantity";
            lblMedicineStockQuantity.Size = new Size(91, 20);
            lblMedicineStockQuantity.TabIndex = 11;
            lblMedicineStockQuantity.Text = "Stok Miktarı:";
            // 
            // txtMedicinePrice
            // 
            txtMedicinePrice.Location = new Point(177, 251);
            txtMedicinePrice.Name = "txtMedicinePrice";
            txtMedicinePrice.Size = new Size(350, 27);
            txtMedicinePrice.TabIndex = 10;
            // 
            // lblMedicinePrice
            // 
            lblMedicinePrice.AutoSize = true;
            lblMedicinePrice.Location = new Point(25, 251);
            lblMedicinePrice.Name = "lblMedicinePrice";
            lblMedicinePrice.Size = new Size(111, 20);
            lblMedicinePrice.TabIndex = 9;
            lblMedicinePrice.Text = "Satış Fiyatı (TL):";
            // 
            // FrmStockMedicine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(631, 605);
            Controls.Add(pnlAddMedicine);
            Name = "FrmStockMedicine";
            Text = "A ECZA - İlaç Ekle";
            Load += FrmStockMedicine_Load;
            pnlAddMedicine.ResumeLayout(false);
            pnlAddMedicine.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblAddMedicineTitle;
        private Label lblMedicineCode;
        private TextBox txtMedicineCode;
        private Label lblMedicineName;
        private TextBox txtMedicineName;
        private Label lblMedicineBarcode;
        private TextBox txtMedicineBarcode;
        private Label lblMedicineCategory;
        private ComboBox cmbMedicineCategory;
        private Panel pnlAddMedicine;
        private TextBox txtMedicineStockQuantity;
        private Label lblMedicineStockQuantity;
        private TextBox txtMedicinePrice;
        private Label lblMedicinePrice;
        private Button btnCancelStockMedicin;
        private Button btnSaveStockMedicine;
        private DateTimePicker dtpMedicineExpiryDate;
        private Label lblMedicineExpiryDate;
        private Label label1;
    }
}