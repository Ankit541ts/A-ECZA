namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmStock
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
            pnlStockMain = new Panel();
            btnRefreshStock = new Button();
            btnDeactivateMedicine = new Button();
            btnStockEntry = new Button();
            btnDeleteStockMedicine = new Button();
            btnEditStockMedicine = new Button();
            btnAddStockMedicine = new Button();
            dgvStock = new DataGridView();
            colStockMedicineID = new DataGridViewTextBoxColumn();
            colStockMedicineCode = new DataGridViewTextBoxColumn();
            colStockMedicineName = new DataGridViewTextBoxColumn();
            colStockBarcode = new DataGridViewTextBoxColumn();
            colStockCategory = new DataGridViewTextBoxColumn();
            colStockPrice = new DataGridViewTextBoxColumn();
            colStockQuantity = new DataGridViewTextBoxColumn();
            colStockExpiryDate = new DataGridViewTextBoxColumn();
            colStockMinimum = new DataGridViewTextBoxColumn();
            pnlStockSearch = new Panel();
            cmbStockFilter = new ComboBox();
            txtStockSearch = new TextBox();
            lblStockSearch = new Label();
            pnlExpiredMedicine = new Panel();
            lblExpiredMedicineValue = new Label();
            lblExpiredMedicineTitle = new Label();
            pnlCriticalStock = new Panel();
            lblCriticalStockValue = new Label();
            lblCriticalStockTitle = new Label();
            pnlTotalStockQuantity = new Panel();
            lblTotalStockQuantityValue = new Label();
            lblTotalStockQuantityTitle = new Label();
            pnlTotalMedicine = new Panel();
            lblTotalMedicineValue = new Label();
            lblTotalMedicineTitle = new Label();
            lblStockDescription = new Label();
            lblStockTitle = new Label();
            pnlStockMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            pnlStockSearch.SuspendLayout();
            pnlExpiredMedicine.SuspendLayout();
            pnlCriticalStock.SuspendLayout();
            pnlTotalStockQuantity.SuspendLayout();
            pnlTotalMedicine.SuspendLayout();
            SuspendLayout();
            // 
            // pnlStockMain
            // 
            pnlStockMain.Controls.Add(btnRefreshStock);
            pnlStockMain.Controls.Add(btnDeactivateMedicine);
            pnlStockMain.Controls.Add(btnStockEntry);
            pnlStockMain.Controls.Add(btnDeleteStockMedicine);
            pnlStockMain.Controls.Add(btnEditStockMedicine);
            pnlStockMain.Controls.Add(btnAddStockMedicine);
            pnlStockMain.Controls.Add(dgvStock);
            pnlStockMain.Controls.Add(pnlStockSearch);
            pnlStockMain.Controls.Add(pnlExpiredMedicine);
            pnlStockMain.Controls.Add(pnlCriticalStock);
            pnlStockMain.Controls.Add(pnlTotalStockQuantity);
            pnlStockMain.Controls.Add(pnlTotalMedicine);
            pnlStockMain.Controls.Add(lblStockDescription);
            pnlStockMain.Controls.Add(lblStockTitle);
            pnlStockMain.Dock = DockStyle.Fill;
            pnlStockMain.Location = new Point(0, 0);
            pnlStockMain.Name = "pnlStockMain";
            pnlStockMain.Size = new Size(1182, 703);
            pnlStockMain.TabIndex = 0;
            pnlStockMain.Paint += pnlStockMain_Paint;
            // 
            // btnRefreshStock
            // 
            btnRefreshStock.Location = new Point(855, 615);
            btnRefreshStock.Name = "btnRefreshStock";
            btnRefreshStock.Size = new Size(150, 40);
            btnRefreshStock.TabIndex = 13;
            btnRefreshStock.Text = "Listeyi Yenile";
            btnRefreshStock.UseVisualStyleBackColor = true;
            // 
            // btnDeactivateMedicine
            // 
            btnDeactivateMedicine.Location = new Point(690, 615);
            btnDeactivateMedicine.Name = "btnDeactivateMedicine";
            btnDeactivateMedicine.Size = new Size(150, 40);
            btnDeactivateMedicine.TabIndex = 12;
            btnDeactivateMedicine.Text = "İlacı Pasife Al";
            btnDeactivateMedicine.UseVisualStyleBackColor = true;
            btnDeactivateMedicine.Click += btnDeactivateMedicine_Click;
            // 
            // btnStockEntry
            // 
            btnStockEntry.Location = new Point(525, 615);
            btnStockEntry.Name = "btnStockEntry";
            btnStockEntry.Size = new Size(150, 40);
            btnStockEntry.TabIndex = 11;
            btnStockEntry.Text = "Stok Girişi";
            btnStockEntry.UseVisualStyleBackColor = true;
            btnStockEntry.Click += btnStockEntry_Click;
            // 
            // btnDeleteStockMedicine
            // 
            btnDeleteStockMedicine.Location = new Point(360, 615);
            btnDeleteStockMedicine.Name = "btnDeleteStockMedicine";
            btnDeleteStockMedicine.Size = new Size(150, 40);
            btnDeleteStockMedicine.TabIndex = 10;
            btnDeleteStockMedicine.Text = "İlaç Sil";
            btnDeleteStockMedicine.UseVisualStyleBackColor = true;
            btnDeleteStockMedicine.Click += btnDeleteStockMedicine_Click;
            // 
            // btnEditStockMedicine
            // 
            btnEditStockMedicine.Location = new Point(195, 615);
            btnEditStockMedicine.Name = "btnEditStockMedicine";
            btnEditStockMedicine.Size = new Size(150, 40);
            btnEditStockMedicine.TabIndex = 9;
            btnEditStockMedicine.Text = "İlaç Düzenle";
            btnEditStockMedicine.UseVisualStyleBackColor = true;
            btnEditStockMedicine.Click += btnEditStockMedicine_Click;
            // 
            // btnAddStockMedicine
            // 
            btnAddStockMedicine.Location = new Point(30, 615);
            btnAddStockMedicine.Name = "btnAddStockMedicine";
            btnAddStockMedicine.Size = new Size(150, 40);
            btnAddStockMedicine.TabIndex = 8;
            btnAddStockMedicine.Text = "+ İlaç Ekle";
            btnAddStockMedicine.UseVisualStyleBackColor = true;
            btnAddStockMedicine.Click += btnAddStockMedicine_Click;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AllowUserToResizeRows = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Columns.AddRange(new DataGridViewColumn[] { colStockMedicineID, colStockMedicineCode, colStockMedicineName, colStockBarcode, colStockCategory, colStockPrice, colStockQuantity, colStockExpiryDate, colStockMinimum });
            dgvStock.Location = new Point(30, 340);
            dgvStock.MultiSelect = false;
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersVisible = false;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.Size = new Size(1045, 260);
            dgvStock.TabIndex = 7;
            // 
            // colStockMedicineID
            // 
            colStockMedicineID.HeaderText = "İlaç No";
            colStockMedicineID.MinimumWidth = 6;
            colStockMedicineID.Name = "colStockMedicineID";
            colStockMedicineID.ReadOnly = true;
            colStockMedicineID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockMedicineCode
            // 
            colStockMedicineCode.HeaderText = "İlaç Kodu";
            colStockMedicineCode.MinimumWidth = 6;
            colStockMedicineCode.Name = "colStockMedicineCode";
            colStockMedicineCode.ReadOnly = true;
            colStockMedicineCode.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockMedicineName
            // 
            colStockMedicineName.HeaderText = "İlaç Adı";
            colStockMedicineName.MinimumWidth = 6;
            colStockMedicineName.Name = "colStockMedicineName";
            colStockMedicineName.ReadOnly = true;
            colStockMedicineName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockBarcode
            // 
            colStockBarcode.HeaderText = "Barkod";
            colStockBarcode.MinimumWidth = 6;
            colStockBarcode.Name = "colStockBarcode";
            colStockBarcode.ReadOnly = true;
            colStockBarcode.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockCategory
            // 
            colStockCategory.HeaderText = "Kategori";
            colStockCategory.MinimumWidth = 6;
            colStockCategory.Name = "colStockCategory";
            colStockCategory.ReadOnly = true;
            colStockCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockPrice
            // 
            colStockPrice.HeaderText = "Satış Fiyatı";
            colStockPrice.MinimumWidth = 6;
            colStockPrice.Name = "colStockPrice";
            colStockPrice.ReadOnly = true;
            colStockPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockQuantity
            // 
            colStockQuantity.HeaderText = "Stok Miktarı";
            colStockQuantity.MinimumWidth = 6;
            colStockQuantity.Name = "colStockQuantity";
            colStockQuantity.ReadOnly = true;
            colStockQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockExpiryDate
            // 
            colStockExpiryDate.HeaderText = "Son Kullanma Tarihi";
            colStockExpiryDate.MinimumWidth = 6;
            colStockExpiryDate.Name = "colStockExpiryDate";
            colStockExpiryDate.ReadOnly = true;
            colStockExpiryDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockMinimum
            // 
            colStockMinimum.HeaderText = "Minimum Stok";
            colStockMinimum.MinimumWidth = 6;
            colStockMinimum.Name = "colStockMinimum";
            colStockMinimum.ReadOnly = true;
            colStockMinimum.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlStockSearch
            // 
            pnlStockSearch.BackColor = SystemColors.GradientActiveCaption;
            pnlStockSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlStockSearch.Controls.Add(cmbStockFilter);
            pnlStockSearch.Controls.Add(txtStockSearch);
            pnlStockSearch.Controls.Add(lblStockSearch);
            pnlStockSearch.Location = new Point(30, 245);
            pnlStockSearch.Name = "pnlStockSearch";
            pnlStockSearch.Size = new Size(1045, 75);
            pnlStockSearch.TabIndex = 6;
            // 
            // cmbStockFilter
            // 
            cmbStockFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbStockFilter.FormattingEnabled = true;
            cmbStockFilter.Items.AddRange(new object[] { "Tüm İlaçlar", "Stok Miktarı: Azdan Çoğa", "Stok Miktarı: Çoktan aza", "Son Kullanma Tarihi: Yakın Olanlar", "Son Kullanma Tarihi: Uzak Olanlar", "İlaç Adı: A-Z", "Kritik Stoktaki İlaçlar", "Miadı Dolmuş İlaçlar" });
            cmbStockFilter.Location = new Point(390, 20);
            cmbStockFilter.Name = "cmbStockFilter";
            cmbStockFilter.Size = new Size(240, 31);
            cmbStockFilter.TabIndex = 2;
            cmbStockFilter.SelectedIndexChanged += cmbStockFilter_SelectedIndexChanged;
            // 
            // txtStockSearch
            // 
            txtStockSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtStockSearch.Location = new Point(105, 20);
            txtStockSearch.Name = "txtStockSearch";
            txtStockSearch.Size = new Size(260, 30);
            txtStockSearch.TabIndex = 1;
            txtStockSearch.TextChanged += txtStockSearch_TextChanged;
            // 
            // lblStockSearch
            // 
            lblStockSearch.AutoSize = true;
            lblStockSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblStockSearch.Location = new Point(15, 25);
            lblStockSearch.Name = "lblStockSearch";
            lblStockSearch.Size = new Size(71, 23);
            lblStockSearch.TabIndex = 0;
            lblStockSearch.Text = "İlaç Ara:";
            // 
            // pnlExpiredMedicine
            // 
            pnlExpiredMedicine.BackColor = SystemColors.GradientActiveCaption;
            pnlExpiredMedicine.BorderStyle = BorderStyle.FixedSingle;
            pnlExpiredMedicine.Controls.Add(lblExpiredMedicineValue);
            pnlExpiredMedicine.Controls.Add(lblExpiredMedicineTitle);
            pnlExpiredMedicine.Location = new Point(825, 115);
            pnlExpiredMedicine.Name = "pnlExpiredMedicine";
            pnlExpiredMedicine.Size = new Size(250, 105);
            pnlExpiredMedicine.TabIndex = 5;
            // 
            // lblExpiredMedicineValue
            // 
            lblExpiredMedicineValue.AutoSize = true;
            lblExpiredMedicineValue.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblExpiredMedicineValue.Location = new Point(15, 42);
            lblExpiredMedicineValue.Name = "lblExpiredMedicineValue";
            lblExpiredMedicineValue.Size = new Size(42, 50);
            lblExpiredMedicineValue.TabIndex = 1;
            lblExpiredMedicineValue.Text = "0";
            // 
            // lblExpiredMedicineTitle
            // 
            lblExpiredMedicineTitle.AutoSize = true;
            lblExpiredMedicineTitle.Location = new Point(15, 15);
            lblExpiredMedicineTitle.Name = "lblExpiredMedicineTitle";
            lblExpiredMedicineTitle.Size = new Size(129, 20);
            lblExpiredMedicineTitle.TabIndex = 0;
            lblExpiredMedicineTitle.Text = "Miadı Dolmuş İlaç";
            lblExpiredMedicineTitle.Click += lblExpiredMedicineTitle_Click;
            // 
            // pnlCriticalStock
            // 
            pnlCriticalStock.BackColor = SystemColors.GradientActiveCaption;
            pnlCriticalStock.BorderStyle = BorderStyle.FixedSingle;
            pnlCriticalStock.Controls.Add(lblCriticalStockValue);
            pnlCriticalStock.Controls.Add(lblCriticalStockTitle);
            pnlCriticalStock.Location = new Point(560, 115);
            pnlCriticalStock.Name = "pnlCriticalStock";
            pnlCriticalStock.Size = new Size(250, 105);
            pnlCriticalStock.TabIndex = 4;
            // 
            // lblCriticalStockValue
            // 
            lblCriticalStockValue.AutoSize = true;
            lblCriticalStockValue.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblCriticalStockValue.Location = new Point(15, 42);
            lblCriticalStockValue.Name = "lblCriticalStockValue";
            lblCriticalStockValue.Size = new Size(42, 50);
            lblCriticalStockValue.TabIndex = 1;
            lblCriticalStockValue.Text = "0";
            // 
            // lblCriticalStockTitle
            // 
            lblCriticalStockTitle.AutoSize = true;
            lblCriticalStockTitle.Location = new Point(15, 15);
            lblCriticalStockTitle.Name = "lblCriticalStockTitle";
            lblCriticalStockTitle.Size = new Size(76, 20);
            lblCriticalStockTitle.TabIndex = 0;
            lblCriticalStockTitle.Text = "Kritik Stok";
            // 
            // pnlTotalStockQuantity
            // 
            pnlTotalStockQuantity.BackColor = SystemColors.GradientActiveCaption;
            pnlTotalStockQuantity.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalStockQuantity.Controls.Add(lblTotalStockQuantityValue);
            pnlTotalStockQuantity.Controls.Add(lblTotalStockQuantityTitle);
            pnlTotalStockQuantity.Location = new Point(295, 115);
            pnlTotalStockQuantity.Name = "pnlTotalStockQuantity";
            pnlTotalStockQuantity.Size = new Size(250, 105);
            pnlTotalStockQuantity.TabIndex = 3;
            // 
            // lblTotalStockQuantityValue
            // 
            lblTotalStockQuantityValue.AutoSize = true;
            lblTotalStockQuantityValue.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTotalStockQuantityValue.Location = new Point(15, 42);
            lblTotalStockQuantityValue.Name = "lblTotalStockQuantityValue";
            lblTotalStockQuantityValue.Size = new Size(42, 50);
            lblTotalStockQuantityValue.TabIndex = 1;
            lblTotalStockQuantityValue.Text = "0";
            // 
            // lblTotalStockQuantityTitle
            // 
            lblTotalStockQuantityTitle.AutoSize = true;
            lblTotalStockQuantityTitle.Location = new Point(15, 15);
            lblTotalStockQuantityTitle.Name = "lblTotalStockQuantityTitle";
            lblTotalStockQuantityTitle.Size = new Size(136, 20);
            lblTotalStockQuantityTitle.TabIndex = 0;
            lblTotalStockQuantityTitle.Text = "Toplam Stok Adedi";
            // 
            // pnlTotalMedicine
            // 
            pnlTotalMedicine.BackColor = SystemColors.GradientActiveCaption;
            pnlTotalMedicine.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalMedicine.Controls.Add(lblTotalMedicineValue);
            pnlTotalMedicine.Controls.Add(lblTotalMedicineTitle);
            pnlTotalMedicine.Location = new Point(30, 115);
            pnlTotalMedicine.Name = "pnlTotalMedicine";
            pnlTotalMedicine.Size = new Size(250, 105);
            pnlTotalMedicine.TabIndex = 2;
            // 
            // lblTotalMedicineValue
            // 
            lblTotalMedicineValue.AutoSize = true;
            lblTotalMedicineValue.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTotalMedicineValue.Location = new Point(15, 42);
            lblTotalMedicineValue.Name = "lblTotalMedicineValue";
            lblTotalMedicineValue.Size = new Size(42, 50);
            lblTotalMedicineValue.TabIndex = 1;
            lblTotalMedicineValue.Text = "0";
            // 
            // lblTotalMedicineTitle
            // 
            lblTotalMedicineTitle.AutoSize = true;
            lblTotalMedicineTitle.Location = new Point(15, 15);
            lblTotalMedicineTitle.Name = "lblTotalMedicineTitle";
            lblTotalMedicineTitle.Size = new Size(130, 20);
            lblTotalMedicineTitle.TabIndex = 0;
            lblTotalMedicineTitle.Text = "Toplam İlaç Çeşidi";
            // 
            // lblStockDescription
            // 
            lblStockDescription.AutoSize = true;
            lblStockDescription.Location = new Point(32, 68);
            lblStockDescription.Name = "lblStockDescription";
            lblStockDescription.Size = new Size(477, 20);
            lblStockDescription.TabIndex = 1;
            lblStockDescription.Text = "Eczanedeki ilaçları, stok miktarlarını ve son kullanma tarihlerini yönetin.";
            // 
            // lblStockTitle
            // 
            lblStockTitle.AutoSize = true;
            lblStockTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblStockTitle.Location = new Point(30, 25);
            lblStockTitle.Name = "lblStockTitle";
            lblStockTitle.Size = new Size(225, 46);
            lblStockTitle.TabIndex = 0;
            lblStockTitle.Text = "Stok Yönetimi";
            // 
            // FrmStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlStockMain);
            Name = "FrmStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Stok Yönetimi";
            Load += FrmStock_Load;
            pnlStockMain.ResumeLayout(false);
            pnlStockMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            pnlStockSearch.ResumeLayout(false);
            pnlStockSearch.PerformLayout();
            pnlExpiredMedicine.ResumeLayout(false);
            pnlExpiredMedicine.PerformLayout();
            pnlCriticalStock.ResumeLayout(false);
            pnlCriticalStock.PerformLayout();
            pnlTotalStockQuantity.ResumeLayout(false);
            pnlTotalStockQuantity.PerformLayout();
            pnlTotalMedicine.ResumeLayout(false);
            pnlTotalMedicine.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlStockMain;
        private Label lblStockTitle;
        private Panel pnlExpiredMedicine;
        private Label label4;
        private Panel pnlCriticalStock;
        private Label label3;
        private Panel pnlTotalStockQuantity;
        private Label label2;
        private Panel pnlTotalMedicine;
        private Label lblTotalMedicineTitle;
        private Label lblTotalStockQuantityTitle;
        private Label lblCriticalStockTitle;
        private Label lblExpiredMedicineTitle;
        private Label lblStockDescription;
        private Label lblExpiredMedicineValue;
        private Label lblCriticalStockValue;
        private Label lblTotalStockQuantityValue;
        private Label lblTotalMedicineValue;
        private Panel pnlStockSearch;
        private ComboBox cmbStockFilter;
        private TextBox txtStockSearch;
        private Label lblStockSearch;
        private DataGridView dgvStock;
        private DataGridViewTextBoxColumn colStockMedicineID;
        private DataGridViewTextBoxColumn colStockMedicineCode;
        private DataGridViewTextBoxColumn colStockMedicineName;
        private DataGridViewTextBoxColumn colStockBarcode;
        private DataGridViewTextBoxColumn colStockCategory;
        private DataGridViewTextBoxColumn colStockPrice;
        private DataGridViewTextBoxColumn colStockQuantity;
        private DataGridViewTextBoxColumn colStockExpiryDate;
        private DataGridViewTextBoxColumn colStockMinimum;
        private Button btnStockEntry;
        private Button btnDeleteStockMedicine;
        private Button btnEditStockMedicine;
        private Button btnAddStockMedicine;
        private Button btnRefreshStock;
        private Button btnDeactivateMedicine;
    }
}