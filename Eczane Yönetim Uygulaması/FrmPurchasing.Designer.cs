namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmPurchasing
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
            pnlPurchasingMain = new Panel();
            btnReceiveOrder = new Button();
            dgvPurchasingOrders = new DataGridView();
            colOrderID = new DataGridViewTextBoxColumn();
            colSupplierName = new DataGridViewTextBoxColumn();
            colOrderMedicine = new DataGridViewTextBoxColumn();
            colOrderQuantity = new DataGridViewTextBoxColumn();
            colOrderDate = new DataGridViewTextBoxColumn();
            colExpectedDelivery = new DataGridViewTextBoxColumn();
            colOrderStatus = new DataGridViewTextBoxColumn();
            grpOrderInfo = new GroupBox();
            btnCreateOrder = new Button();
            dtpExpectedDelivery = new DateTimePicker();
            nudOrderQuantity = new NumericUpDown();
            cmbOrderMedicine = new ComboBox();
            lblExpectedDelivery = new Label();
            lblOrderQuantity = new Label();
            lblOrderMedicine = new Label();
            grpSupplierInfo = new GroupBox();
            btnSaveSupplier = new Button();
            txtSupplierAddress = new TextBox();
            lblSupplierAddress = new Label();
            txtSupplierPhone = new TextBox();
            lblSupplierPhone = new Label();
            txtSupplierName = new TextBox();
            lblSupplierName = new Label();
            lblPurchasingDescription = new Label();
            label1lblPurchasinTitle = new Label();
            lblOrderSupplier = new Label();
            cmbOrderSupplier = new ComboBox();
            pnlPurchasingMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchasingOrders).BeginInit();
            grpOrderInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOrderQuantity).BeginInit();
            grpSupplierInfo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPurchasingMain
            // 
            pnlPurchasingMain.BorderStyle = BorderStyle.FixedSingle;
            pnlPurchasingMain.Controls.Add(btnReceiveOrder);
            pnlPurchasingMain.Controls.Add(dgvPurchasingOrders);
            pnlPurchasingMain.Controls.Add(grpOrderInfo);
            pnlPurchasingMain.Controls.Add(grpSupplierInfo);
            pnlPurchasingMain.Controls.Add(lblPurchasingDescription);
            pnlPurchasingMain.Controls.Add(label1lblPurchasinTitle);
            pnlPurchasingMain.Dock = DockStyle.Fill;
            pnlPurchasingMain.Location = new Point(0, 0);
            pnlPurchasingMain.Name = "pnlPurchasingMain";
            pnlPurchasingMain.Size = new Size(1182, 703);
            pnlPurchasingMain.TabIndex = 0;
            // 
            // btnReceiveOrder
            // 
            btnReceiveOrder.Location = new Point(30, 610);
            btnReceiveOrder.Name = "btnReceiveOrder";
            btnReceiveOrder.Size = new Size(220, 40);
            btnReceiveOrder.TabIndex = 5;
            btnReceiveOrder.Text = "Seçili Siparişi Teslim Al";
            btnReceiveOrder.UseVisualStyleBackColor = true;
            btnReceiveOrder.Click += btnReceiveOrder_Click;
            // 
            // dgvPurchasingOrders
            // 
            dgvPurchasingOrders.AllowUserToAddRows = false;
            dgvPurchasingOrders.AllowUserToDeleteRows = false;
            dgvPurchasingOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchasingOrders.BackgroundColor = SystemColors.ButtonFace;
            dgvPurchasingOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchasingOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderID, colSupplierName, colOrderMedicine, colOrderQuantity, colOrderDate, colExpectedDelivery, colOrderStatus });
            dgvPurchasingOrders.Location = new Point(30, 340);
            dgvPurchasingOrders.MultiSelect = false;
            dgvPurchasingOrders.Name = "dgvPurchasingOrders";
            dgvPurchasingOrders.ReadOnly = true;
            dgvPurchasingOrders.RowHeadersVisible = false;
            dgvPurchasingOrders.RowHeadersWidth = 51;
            dgvPurchasingOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchasingOrders.Size = new Size(1045, 250);
            dgvPurchasingOrders.TabIndex = 4;
            // 
            // colOrderID
            // 
            colOrderID.HeaderText = "Sipariş No";
            colOrderID.MinimumWidth = 6;
            colOrderID.Name = "colOrderID";
            colOrderID.ReadOnly = true;
            colOrderID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSupplierName
            // 
            colSupplierName.HeaderText = "Tedarikçi";
            colSupplierName.MinimumWidth = 6;
            colSupplierName.Name = "colSupplierName";
            colSupplierName.ReadOnly = true;
            colSupplierName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colOrderMedicine
            // 
            colOrderMedicine.HeaderText = "İlaç";
            colOrderMedicine.MinimumWidth = 6;
            colOrderMedicine.Name = "colOrderMedicine";
            colOrderMedicine.ReadOnly = true;
            colOrderMedicine.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colOrderQuantity
            // 
            colOrderQuantity.HeaderText = "Miktar";
            colOrderQuantity.MinimumWidth = 6;
            colOrderQuantity.Name = "colOrderQuantity";
            colOrderQuantity.ReadOnly = true;
            colOrderQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colOrderDate
            // 
            colOrderDate.HeaderText = "Sipariş Tarihi";
            colOrderDate.MinimumWidth = 6;
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            colOrderDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExpectedDelivery
            // 
            colExpectedDelivery.HeaderText = "Teslim Tarihi";
            colExpectedDelivery.MinimumWidth = 6;
            colExpectedDelivery.Name = "colExpectedDelivery";
            colExpectedDelivery.ReadOnly = true;
            colExpectedDelivery.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colOrderStatus
            // 
            colOrderStatus.HeaderText = "Sipariş Durumu";
            colOrderStatus.MinimumWidth = 6;
            colOrderStatus.Name = "colOrderStatus";
            colOrderStatus.ReadOnly = true;
            colOrderStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // grpOrderInfo
            // 
            grpOrderInfo.Controls.Add(cmbOrderSupplier);
            grpOrderInfo.Controls.Add(lblOrderSupplier);
            grpOrderInfo.Controls.Add(btnCreateOrder);
            grpOrderInfo.Controls.Add(dtpExpectedDelivery);
            grpOrderInfo.Controls.Add(nudOrderQuantity);
            grpOrderInfo.Controls.Add(cmbOrderMedicine);
            grpOrderInfo.Controls.Add(lblExpectedDelivery);
            grpOrderInfo.Controls.Add(lblOrderQuantity);
            grpOrderInfo.Controls.Add(lblOrderMedicine);
            grpOrderInfo.Location = new Point(555, 110);
            grpOrderInfo.Name = "grpOrderInfo";
            grpOrderInfo.Size = new Size(520, 200);
            grpOrderInfo.TabIndex = 3;
            grpOrderInfo.TabStop = false;
            grpOrderInfo.Text = "Sipariş Bilgileri";
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Location = new Point(390, 165);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(124, 29);
            btnCreateOrder.TabIndex = 6;
            btnCreateOrder.Text = "Sipariş Oluştur";
            btnCreateOrder.UseVisualStyleBackColor = true;
            btnCreateOrder.Click += btnCreateOrder_Click;
            // 
            // dtpExpectedDelivery
            // 
            dtpExpectedDelivery.Location = new Point(140, 126);
            dtpExpectedDelivery.Name = "dtpExpectedDelivery";
            dtpExpectedDelivery.Size = new Size(250, 27);
            dtpExpectedDelivery.TabIndex = 5;
            // 
            // nudOrderQuantity
            // 
            nudOrderQuantity.Location = new Point(140, 82);
            nudOrderQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudOrderQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudOrderQuantity.Name = "nudOrderQuantity";
            nudOrderQuantity.Size = new Size(150, 27);
            nudOrderQuantity.TabIndex = 4;
            nudOrderQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbOrderMedicine
            // 
            cmbOrderMedicine.FormattingEnabled = true;
            cmbOrderMedicine.Location = new Point(140, 32);
            cmbOrderMedicine.Name = "cmbOrderMedicine";
            cmbOrderMedicine.Size = new Size(151, 28);
            cmbOrderMedicine.TabIndex = 3;
            // 
            // lblExpectedDelivery
            // 
            lblExpectedDelivery.AutoSize = true;
            lblExpectedDelivery.Location = new Point(31, 133);
            lblExpectedDelivery.Name = "lblExpectedDelivery";
            lblExpectedDelivery.Size = new Size(93, 20);
            lblExpectedDelivery.TabIndex = 2;
            lblExpectedDelivery.Text = "Teslim Tarihi:";
            // 
            // lblOrderQuantity
            // 
            lblOrderQuantity.AutoSize = true;
            lblOrderQuantity.Location = new Point(31, 87);
            lblOrderQuantity.Name = "lblOrderQuantity";
            lblOrderQuantity.Size = new Size(106, 20);
            lblOrderQuantity.TabIndex = 1;
            lblOrderQuantity.Text = "Sipariş Miktarı:";
            // 
            // lblOrderMedicine
            // 
            lblOrderMedicine.AutoSize = true;
            lblOrderMedicine.Location = new Point(31, 38);
            lblOrderMedicine.Name = "lblOrderMedicine";
            lblOrderMedicine.Size = new Size(35, 20);
            lblOrderMedicine.TabIndex = 0;
            lblOrderMedicine.Text = "İlaç:";
            // 
            // grpSupplierInfo
            // 
            grpSupplierInfo.Controls.Add(btnSaveSupplier);
            grpSupplierInfo.Controls.Add(txtSupplierAddress);
            grpSupplierInfo.Controls.Add(lblSupplierAddress);
            grpSupplierInfo.Controls.Add(txtSupplierPhone);
            grpSupplierInfo.Controls.Add(lblSupplierPhone);
            grpSupplierInfo.Controls.Add(txtSupplierName);
            grpSupplierInfo.Controls.Add(lblSupplierName);
            grpSupplierInfo.Location = new Point(30, 110);
            grpSupplierInfo.Name = "grpSupplierInfo";
            grpSupplierInfo.Size = new Size(500, 200);
            grpSupplierInfo.TabIndex = 2;
            grpSupplierInfo.TabStop = false;
            grpSupplierInfo.Text = "Tedarikçi Bilgileri";
            // 
            // btnSaveSupplier
            // 
            btnSaveSupplier.Location = new Point(357, 165);
            btnSaveSupplier.Name = "btnSaveSupplier";
            btnSaveSupplier.Size = new Size(137, 29);
            btnSaveSupplier.TabIndex = 6;
            btnSaveSupplier.Text = "Tedarikçi Kaydet";
            btnSaveSupplier.UseVisualStyleBackColor = true;
            btnSaveSupplier.Click += btnSaveSupplier_Click;
            // 
            // txtSupplierAddress
            // 
            txtSupplierAddress.Location = new Point(150, 126);
            txtSupplierAddress.Multiline = true;
            txtSupplierAddress.Name = "txtSupplierAddress";
            txtSupplierAddress.Size = new Size(125, 27);
            txtSupplierAddress.TabIndex = 5;
            // 
            // lblSupplierAddress
            // 
            lblSupplierAddress.AutoSize = true;
            lblSupplierAddress.Location = new Point(20, 126);
            lblSupplierAddress.Name = "lblSupplierAddress";
            lblSupplierAddress.Size = new Size(50, 20);
            lblSupplierAddress.TabIndex = 4;
            lblSupplierAddress.Text = "Adres:";
            // 
            // txtSupplierPhone
            // 
            txtSupplierPhone.Location = new Point(150, 84);
            txtSupplierPhone.Name = "txtSupplierPhone";
            txtSupplierPhone.Size = new Size(125, 27);
            txtSupplierPhone.TabIndex = 3;
            // 
            // lblSupplierPhone
            // 
            lblSupplierPhone.AutoSize = true;
            lblSupplierPhone.Location = new Point(20, 84);
            lblSupplierPhone.Name = "lblSupplierPhone";
            lblSupplierPhone.Size = new Size(61, 20);
            lblSupplierPhone.TabIndex = 2;
            lblSupplierPhone.Text = "Telefon:";
            // 
            // txtSupplierName
            // 
            txtSupplierName.Location = new Point(150, 35);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(125, 27);
            txtSupplierName.TabIndex = 1;
            // 
            // lblSupplierName
            // 
            lblSupplierName.AutoSize = true;
            lblSupplierName.Location = new Point(20, 40);
            lblSupplierName.Name = "lblSupplierName";
            lblSupplierName.Size = new Size(98, 20);
            lblSupplierName.TabIndex = 0;
            lblSupplierName.Text = "Tedarikçi Adı:\t";
            // 
            // lblPurchasingDescription
            // 
            lblPurchasingDescription.AutoSize = true;
            lblPurchasingDescription.Location = new Point(32, 68);
            lblPurchasingDescription.Name = "lblPurchasingDescription";
            lblPurchasingDescription.Size = new Size(395, 20);
            lblPurchasingDescription.TabIndex = 1;
            lblPurchasingDescription.Text = "Tedarikçi yönetimi, sipariş oluşturma ve stok girişi işlemleri";
            // 
            // label1lblPurchasinTitle
            // 
            label1lblPurchasinTitle.AutoSize = true;
            label1lblPurchasinTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1lblPurchasinTitle.Location = new Point(30, 25);
            label1lblPurchasinTitle.Name = "label1lblPurchasinTitle";
            label1lblPurchasinTitle.Size = new Size(400, 46);
            label1lblPurchasinTitle.TabIndex = 0;
            label1lblPurchasinTitle.Text = "Satın Alma ve Tedarikçiler";
            // 
            // lblOrderSupplier
            // 
            lblOrderSupplier.AutoSize = true;
            lblOrderSupplier.Location = new Point(31, 169);
            lblOrderSupplier.Name = "lblOrderSupplier";
            lblOrderSupplier.Size = new Size(71, 20);
            lblOrderSupplier.TabIndex = 7;
            lblOrderSupplier.Text = "Tedarikçi:";
            // 
            // cmbOrderSupplier
            // 
            cmbOrderSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrderSupplier.FormattingEnabled = true;
            cmbOrderSupplier.Location = new Point(139, 166);
            cmbOrderSupplier.Name = "cmbOrderSupplier";
            cmbOrderSupplier.Size = new Size(151, 28);
            cmbOrderSupplier.TabIndex = 8;
            // 
            // FrmPurchasing
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlPurchasingMain);
            Name = "FrmPurchasing";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Satın Alma ve Tedarikçiler";
            Load += FrmPurchasing_Load;
            pnlPurchasingMain.ResumeLayout(false);
            pnlPurchasingMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchasingOrders).EndInit();
            grpOrderInfo.ResumeLayout(false);
            grpOrderInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudOrderQuantity).EndInit();
            grpSupplierInfo.ResumeLayout(false);
            grpSupplierInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPurchasingMain;
        private GroupBox grpSupplierInfo;
        private TextBox txtSupplierAddress;
        private Label lblSupplierAddress;
        private Label lblPurchasingDescription;
        private Label label1lblPurchasinTitle;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox1;
        private Label lblSupplierName;
        private TextBox txtSupplierPhone;
        private Label lblSupplierPhone;
        private TextBox txtSupplierName;
        private GroupBox grpOrderInfo;
        private DateTimePicker dtpExpectedDelivery;
        private NumericUpDown nudOrderQuantity;
        private ComboBox cmbOrderMedicine;
        private Label lblExpectedDelivery;
        private Label lblOrderQuantity;
        private Label lblOrderMedicine;
        private DataGridView dgvPurchasingOrders;
        private Button btnCreateOrder;
        private Button btnSaveSupplier;
        private Button btnReceiveOrder;
        private DataGridViewTextBoxColumn colOrderID;
        private DataGridViewTextBoxColumn colSupplierName;
        private DataGridViewTextBoxColumn colOrderMedicine;
        private DataGridViewTextBoxColumn colOrderQuantity;
        private DataGridViewTextBoxColumn colOrderDate;
        private DataGridViewTextBoxColumn colExpectedDelivery;
        private DataGridViewTextBoxColumn colOrderStatus;
        private ComboBox cmbOrderSupplier;
        private Label lblOrderSupplier;
    }
}