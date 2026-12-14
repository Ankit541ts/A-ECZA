namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmSales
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
            pnlSalesMain = new Panel();
            btnCompleteSale = new Button();
            btnRemoveFromCart = new Button();
            cmbSalesPaymentType = new ComboBox();
            lblSalesPaymentType = new Label();
            lblSalesTotal = new Label();
            dgvSalesCart = new DataGridView();
            colSalesMedicineCode = new DataGridViewTextBoxColumn();
            colSalesMedicineName = new DataGridViewTextBoxColumn();
            colSalesUnitPrice = new DataGridViewTextBoxColumn();
            colSalesQuantity = new DataGridViewTextBoxColumn();
            colSalesTotal = new DataGridViewTextBoxColumn();
            colSalesMedicineID = new DataGridViewTextBoxColumn();
            pnlSalesSearch = new Panel();
            btnAddToCart = new Button();
            nudSalesQuantity = new NumericUpDown();
            lblSalesQuantity = new Label();
            txtSalesMedicineSearch = new TextBox();
            lblSalesMedicineSearch = new Label();
            lblSalesDescription = new Label();
            lblSalesTitle = new Label();
            pnlSalesMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalesCart).BeginInit();
            pnlSalesSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalesQuantity).BeginInit();
            SuspendLayout();
            // 
            // pnlSalesMain
            // 
            pnlSalesMain.BorderStyle = BorderStyle.FixedSingle;
            pnlSalesMain.Controls.Add(btnCompleteSale);
            pnlSalesMain.Controls.Add(btnRemoveFromCart);
            pnlSalesMain.Controls.Add(cmbSalesPaymentType);
            pnlSalesMain.Controls.Add(lblSalesPaymentType);
            pnlSalesMain.Controls.Add(lblSalesTotal);
            pnlSalesMain.Controls.Add(dgvSalesCart);
            pnlSalesMain.Controls.Add(pnlSalesSearch);
            pnlSalesMain.Controls.Add(lblSalesDescription);
            pnlSalesMain.Controls.Add(lblSalesTitle);
            pnlSalesMain.Dock = DockStyle.Fill;
            pnlSalesMain.Location = new Point(0, 0);
            pnlSalesMain.Name = "pnlSalesMain";
            pnlSalesMain.Size = new Size(1182, 703);
            pnlSalesMain.TabIndex = 0;
            // 
            // btnCompleteSale
            // 
            btnCompleteSale.Location = new Point(850, 610);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(195, 45);
            btnCompleteSale.TabIndex = 8;
            btnCompleteSale.Text = "Satışı Tamamla";
            btnCompleteSale.UseVisualStyleBackColor = true;
            btnCompleteSale.Click += btnCompleteSale_Click;
            // 
            // btnRemoveFromCart
            // 
            btnRemoveFromCart.Location = new Point(30, 610);
            btnRemoveFromCart.Name = "btnRemoveFromCart";
            btnRemoveFromCart.Size = new Size(180, 40);
            btnRemoveFromCart.TabIndex = 7;
            btnRemoveFromCart.Text = "Seçili Ürünü Çıkar";
            btnRemoveFromCart.UseVisualStyleBackColor = true;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            // 
            // cmbSalesPaymentType
            // 
            cmbSalesPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalesPaymentType.FormattingEnabled = true;
            cmbSalesPaymentType.Items.AddRange(new object[] { "Nakit", "Kredi Kartı" });
            cmbSalesPaymentType.Location = new Point(130, 545);
            cmbSalesPaymentType.Name = "cmbSalesPaymentType";
            cmbSalesPaymentType.Size = new Size(180, 28);
            cmbSalesPaymentType.TabIndex = 6;
            // 
            // lblSalesPaymentType
            // 
            lblSalesPaymentType.AutoSize = true;
            lblSalesPaymentType.Location = new Point(30, 550);
            lblSalesPaymentType.Name = "lblSalesPaymentType";
            lblSalesPaymentType.Size = new Size(94, 20);
            lblSalesPaymentType.TabIndex = 5;
            lblSalesPaymentType.Text = "Ödeme Türü:";
            // 
            // lblSalesTotal
            // 
            lblSalesTotal.AutoSize = true;
            lblSalesTotal.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSalesTotal.Location = new Point(750, 525);
            lblSalesTotal.Name = "lblSalesTotal";
            lblSalesTotal.Size = new Size(287, 38);
            lblSalesTotal.TabIndex = 4;
            lblSalesTotal.Text = "Genel Toplam: 0,00 TL";
            // 
            // dgvSalesCart
            // 
            dgvSalesCart.AllowUserToAddRows = false;
            dgvSalesCart.AllowUserToDeleteRows = false;
            dgvSalesCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalesCart.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvSalesCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalesCart.Columns.AddRange(new DataGridViewColumn[] { colSalesMedicineCode, colSalesMedicineName, colSalesUnitPrice, colSalesQuantity, colSalesTotal, colSalesMedicineID });
            dgvSalesCart.Location = new Point(30, 225);
            dgvSalesCart.MultiSelect = false;
            dgvSalesCart.Name = "dgvSalesCart";
            dgvSalesCart.ReadOnly = true;
            dgvSalesCart.RowHeadersVisible = false;
            dgvSalesCart.RowHeadersWidth = 51;
            dgvSalesCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalesCart.Size = new Size(1045, 280);
            dgvSalesCart.TabIndex = 3;
            // 
            // colSalesMedicineCode
            // 
            colSalesMedicineCode.HeaderText = "İlaç Kodu";
            colSalesMedicineCode.MinimumWidth = 6;
            colSalesMedicineCode.Name = "colSalesMedicineCode";
            colSalesMedicineCode.ReadOnly = true;
            colSalesMedicineCode.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesMedicineName
            // 
            colSalesMedicineName.HeaderText = "İlaç Adı";
            colSalesMedicineName.MinimumWidth = 6;
            colSalesMedicineName.Name = "colSalesMedicineName";
            colSalesMedicineName.ReadOnly = true;
            colSalesMedicineName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesUnitPrice
            // 
            colSalesUnitPrice.HeaderText = "Birim Fiyat";
            colSalesUnitPrice.MinimumWidth = 6;
            colSalesUnitPrice.Name = "colSalesUnitPrice";
            colSalesUnitPrice.ReadOnly = true;
            colSalesUnitPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesQuantity
            // 
            colSalesQuantity.HeaderText = "Miktar";
            colSalesQuantity.MinimumWidth = 6;
            colSalesQuantity.Name = "colSalesQuantity";
            colSalesQuantity.ReadOnly = true;
            colSalesQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesTotal
            // 
            colSalesTotal.HeaderText = "Toplam";
            colSalesTotal.MinimumWidth = 6;
            colSalesTotal.Name = "colSalesTotal";
            colSalesTotal.ReadOnly = true;
            colSalesTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesMedicineID
            // 
            colSalesMedicineID.HeaderText = "İlaç No";
            colSalesMedicineID.MinimumWidth = 6;
            colSalesMedicineID.Name = "colSalesMedicineID";
            colSalesMedicineID.ReadOnly = true;
            colSalesMedicineID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlSalesSearch
            // 
            pnlSalesSearch.BackColor = SystemColors.GradientActiveCaption;
            pnlSalesSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSalesSearch.Controls.Add(btnAddToCart);
            pnlSalesSearch.Controls.Add(nudSalesQuantity);
            pnlSalesSearch.Controls.Add(lblSalesQuantity);
            pnlSalesSearch.Controls.Add(txtSalesMedicineSearch);
            pnlSalesSearch.Controls.Add(lblSalesMedicineSearch);
            pnlSalesSearch.Location = new Point(30, 110);
            pnlSalesSearch.Name = "pnlSalesSearch";
            pnlSalesSearch.Size = new Size(1045, 90);
            pnlSalesSearch.TabIndex = 2;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(650, 22);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(150, 40);
            btnAddToCart.TabIndex = 4;
            btnAddToCart.Text = "Sepete Ekle";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // nudSalesQuantity
            // 
            nudSalesQuantity.Location = new Point(510, 25);
            nudSalesQuantity.MaximumSize = new Size(500, 0);
            nudSalesQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSalesQuantity.Name = "nudSalesQuantity";
            nudSalesQuantity.Size = new Size(100, 27);
            nudSalesQuantity.TabIndex = 3;
            nudSalesQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSalesQuantity
            // 
            lblSalesQuantity.AutoSize = true;
            lblSalesQuantity.Location = new Point(440, 30);
            lblSalesQuantity.Name = "lblSalesQuantity";
            lblSalesQuantity.Size = new Size(54, 20);
            lblSalesQuantity.TabIndex = 2;
            lblSalesQuantity.Text = "Miktar:";
            // 
            // txtSalesMedicineSearch
            // 
            txtSalesMedicineSearch.Location = new Point(105, 25);
            txtSalesMedicineSearch.Name = "txtSalesMedicineSearch";
            txtSalesMedicineSearch.Size = new Size(300, 27);
            txtSalesMedicineSearch.TabIndex = 1;
            // 
            // lblSalesMedicineSearch
            // 
            lblSalesMedicineSearch.AutoSize = true;
            lblSalesMedicineSearch.Location = new Point(15, 30);
            lblSalesMedicineSearch.Name = "lblSalesMedicineSearch";
            lblSalesMedicineSearch.Size = new Size(62, 20);
            lblSalesMedicineSearch.TabIndex = 0;
            lblSalesMedicineSearch.Text = "İlaç Ara:";
            // 
            // lblSalesDescription
            // 
            lblSalesDescription.AutoSize = true;
            lblSalesDescription.Location = new Point(32, 68);
            lblSalesDescription.Name = "lblSalesDescription";
            lblSalesDescription.Size = new Size(304, 20);
            lblSalesDescription.TabIndex = 1;
            lblSalesDescription.Text = "İlaç satışı, sepet yönetimi ve ödeme işlemleri";
            // 
            // lblSalesTitle
            // 
            lblSalesTitle.AutoSize = true;
            lblSalesTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSalesTitle.Location = new Point(30, 25);
            lblSalesTitle.Name = "lblSalesTitle";
            lblSalesTitle.Size = new Size(222, 46);
            lblSalesTitle.TabIndex = 0;
            lblSalesTitle.Text = "Satış İşlemleri";
            // 
            // FrmSales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlSalesMain);
            Name = "FrmSales";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Satış İşlemleri";
            Load += FrmSales_Load;
            pnlSalesMain.ResumeLayout(false);
            pnlSalesMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalesCart).EndInit();
            pnlSalesSearch.ResumeLayout(false);
            pnlSalesSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalesQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSalesMain;
        private Panel pnlSalesSearch;
        private Label lblSalesMedicineSearch;
        private Label lblSalesDescription;
        private Label lblSalesTitle;
        private Label lblSalesQuantity;
        private TextBox txtSalesMedicineSearch;
        private DataGridView dgvSalesCart;
        private Button btnAddToCart;
        private NumericUpDown nudSalesQuantity;
        private Button btnCompleteSale;
        private Button btnRemoveFromCart;
        private ComboBox cmbSalesPaymentType;
        private Label lblSalesPaymentType;
        private Label lblSalesTotal;
        private DataGridViewTextBoxColumn colSalesMedicineCode;
        private DataGridViewTextBoxColumn colSalesMedicineName;
        private DataGridViewTextBoxColumn colSalesUnitPrice;
        private DataGridViewTextBoxColumn colSalesQuantity;
        private DataGridViewTextBoxColumn colSalesTotal;
        private DataGridViewTextBoxColumn colSalesMedicineID;
    }
}