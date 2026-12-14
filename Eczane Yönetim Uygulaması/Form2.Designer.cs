namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmMain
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
            pnlSideMenu = new Panel();
            btnAbout = new Button();
            btnSupport = new Button();
            btnSettings = new Button();
            btnDailyOperations = new Button();
            btnNotifications = new Button();
            btnReports = new Button();
            btnPurchases = new Button();
            btnSales = new Button();
            btnStock = new Button();
            btnPrescriptions = new Button();
            btnPatients = new Button();
            btnHome = new Button();
            btnMenuToggle = new Button();
            pnlMainContent = new Panel();
            pnlFooter = new Panel();
            lblDatabaseStatus = new Label();
            lblFooterVersion = new Label();
            pnlRecentNotifications = new Panel();
            lstRecentNotifications = new ListBox();
            lblRecentNotificationsTitle = new Label();
            pnlRecentSales = new Panel();
            dgvRecentSales = new DataGridView();
            lblRecentSalesTitle = new Label();
            pnlQuickActions = new Panel();
            btnNewOrder = new Button();
            btnNewPurchase = new Button();
            btnPatientsSearch = new Button();
            btnNewSale = new Button();
            lblQuickActionsTitle = new Label();
            pnlDashboardCards = new Panel();
            pnlTodaySales = new Panel();
            lblTodaySalesValue = new Label();
            lblTodaySalesTitle = new Label();
            pnlCriticalStock = new Panel();
            lblCriticalStockValue = new Label();
            lblCriticalStockTitle = new Label();
            pnlTotalStock = new Panel();
            lblTotalStockValue = new Label();
            lblTotalStockTitle = new Label();
            pnlMedicineCount = new Panel();
            lblMedicineCountValue = new Label();
            lblMedicineCountTitle = new Label();
            pnlPharmacyInfo = new Panel();
            lblPharmacyDescription = new Label();
            lblPharmacyName = new Label();
            picPharmacyLogo = new PictureBox();
            pnlHeader = new Panel();
            btnHeaderProfile = new Button();
            btnHeaderNatifications = new Button();
            lblHeaderTitle = new Label();
            pnlSideMenu.SuspendLayout();
            pnlMainContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlRecentNotifications.SuspendLayout();
            pnlRecentSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales).BeginInit();
            pnlQuickActions.SuspendLayout();
            pnlDashboardCards.SuspendLayout();
            pnlTodaySales.SuspendLayout();
            pnlCriticalStock.SuspendLayout();
            pnlTotalStock.SuspendLayout();
            pnlMedicineCount.SuspendLayout();
            pnlPharmacyInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPharmacyLogo).BeginInit();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSideMenu
            // 
            pnlSideMenu.BackColor = SystemColors.GradientActiveCaption;
            pnlSideMenu.Controls.Add(btnAbout);
            pnlSideMenu.Controls.Add(btnSupport);
            pnlSideMenu.Controls.Add(btnSettings);
            pnlSideMenu.Controls.Add(btnDailyOperations);
            pnlSideMenu.Controls.Add(btnNotifications);
            pnlSideMenu.Controls.Add(btnReports);
            pnlSideMenu.Controls.Add(btnPurchases);
            pnlSideMenu.Controls.Add(btnSales);
            pnlSideMenu.Controls.Add(btnStock);
            pnlSideMenu.Controls.Add(btnPrescriptions);
            pnlSideMenu.Controls.Add(btnPatients);
            pnlSideMenu.Controls.Add(btnHome);
            pnlSideMenu.Location = new Point(0, 0);
            pnlSideMenu.Name = "pnlSideMenu";
            pnlSideMenu.Size = new Size(270, 850);
            pnlSideMenu.TabIndex = 0;
            pnlSideMenu.Paint += pnlSideMenu_Paint;
            // 
            // btnAbout
            // 
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Location = new Point(10, 665);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(230, 45);
            btnAbout.TabIndex = 12;
            btnAbout.Text = "Hakkında";
            btnAbout.TextAlign = ContentAlignment.MiddleLeft;
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnSupport
            // 
            btnSupport.Cursor = Cursors.Hand;
            btnSupport.FlatStyle = FlatStyle.Flat;
            btnSupport.Location = new Point(10, 610);
            btnSupport.Name = "btnSupport";
            btnSupport.Size = new Size(230, 45);
            btnSupport.TabIndex = 11;
            btnSupport.Text = "Destek Merkezi";
            btnSupport.TextAlign = ContentAlignment.MiddleLeft;
            btnSupport.UseVisualStyleBackColor = true;
            btnSupport.Click += btnSupport_Click;
            // 
            // btnSettings
            // 
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Location = new Point(10, 555);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(230, 45);
            btnSettings.TabIndex = 10;
            btnSettings.Text = "Profil ve Ayarlar";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnDailyOperations
            // 
            btnDailyOperations.Cursor = Cursors.Hand;
            btnDailyOperations.FlatStyle = FlatStyle.Flat;
            btnDailyOperations.Location = new Point(10, 500);
            btnDailyOperations.Name = "btnDailyOperations";
            btnDailyOperations.Size = new Size(230, 45);
            btnDailyOperations.TabIndex = 9;
            btnDailyOperations.Text = "Gün Açılış / Kapanış";
            btnDailyOperations.TextAlign = ContentAlignment.MiddleLeft;
            btnDailyOperations.UseVisualStyleBackColor = true;
            btnDailyOperations.Click += btnDailyOperations_Click;
            // 
            // btnNotifications
            // 
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.Location = new Point(10, 445);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Size = new Size(230, 45);
            btnNotifications.TabIndex = 8;
            btnNotifications.Text = "Bildirimler";
            btnNotifications.TextAlign = ContentAlignment.MiddleLeft;
            btnNotifications.UseVisualStyleBackColor = true;
            btnNotifications.Click += btnNotifications_Click;
            // 
            // btnReports
            // 
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Location = new Point(10, 390);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(230, 45);
            btnReports.TabIndex = 7;
            btnReports.Text = "Raporlar";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnPurchases
            // 
            btnPurchases.Cursor = Cursors.Hand;
            btnPurchases.FlatStyle = FlatStyle.Flat;
            btnPurchases.Location = new Point(10, 335);
            btnPurchases.Name = "btnPurchases";
            btnPurchases.Size = new Size(230, 45);
            btnPurchases.TabIndex = 6;
            btnPurchases.Text = "Satın Alma ve Tedarikçiler";
            btnPurchases.TextAlign = ContentAlignment.MiddleLeft;
            btnPurchases.UseVisualStyleBackColor = true;
            btnPurchases.Click += btnPurchases_Click;
            // 
            // btnSales
            // 
            btnSales.Cursor = Cursors.Hand;
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Location = new Point(10, 280);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(230, 45);
            btnSales.TabIndex = 5;
            btnSales.Text = "Satış İşlemleri";
            btnSales.TextAlign = ContentAlignment.MiddleLeft;
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnStock
            // 
            btnStock.Cursor = Cursors.Hand;
            btnStock.FlatStyle = FlatStyle.Flat;
            btnStock.Location = new Point(10, 225);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(230, 45);
            btnStock.TabIndex = 4;
            btnStock.Text = "İlaç ve Stok";
            btnStock.TextAlign = ContentAlignment.MiddleLeft;
            btnStock.UseVisualStyleBackColor = true;
            btnStock.Click += btnStock_Click;
            // 
            // btnPrescriptions
            // 
            btnPrescriptions.Cursor = Cursors.Hand;
            btnPrescriptions.FlatStyle = FlatStyle.Flat;
            btnPrescriptions.Location = new Point(10, 170);
            btnPrescriptions.Name = "btnPrescriptions";
            btnPrescriptions.Size = new Size(230, 45);
            btnPrescriptions.TabIndex = 3;
            btnPrescriptions.Text = "Reçeteler";
            btnPrescriptions.TextAlign = ContentAlignment.MiddleLeft;
            btnPrescriptions.UseVisualStyleBackColor = true;
            btnPrescriptions.Click += btnPrescriptions_Click;
            // 
            // btnPatients
            // 
            btnPatients.Cursor = Cursors.Hand;
            btnPatients.FlatStyle = FlatStyle.Flat;
            btnPatients.Location = new Point(10, 115);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(230, 45);
            btnPatients.TabIndex = 2;
            btnPatients.Text = "Hastalar";
            btnPatients.TextAlign = ContentAlignment.MiddleLeft;
            btnPatients.UseVisualStyleBackColor = true;
            btnPatients.Click += btnPatients_Click;
            // 
            // btnHome
            // 
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Location = new Point(10, 60);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(230, 45);
            btnHome.TabIndex = 1;
            btnHome.Text = "Ana Sayfa";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = true;
            // 
            // btnMenuToggle
            // 
            btnMenuToggle.Cursor = Cursors.Hand;
            btnMenuToggle.FlatStyle = FlatStyle.Flat;
            btnMenuToggle.Location = new Point(280, 10);
            btnMenuToggle.Name = "btnMenuToggle";
            btnMenuToggle.Size = new Size(45, 40);
            btnMenuToggle.TabIndex = 1;
            btnMenuToggle.Text = "\t☰";
            btnMenuToggle.UseVisualStyleBackColor = true;
            btnMenuToggle.Click += btnMenuToggle_Click;
            // 
            // pnlMainContent
            // 
            pnlMainContent.BackColor = SystemColors.HighlightText;
            pnlMainContent.Controls.Add(pnlFooter);
            pnlMainContent.Controls.Add(pnlRecentNotifications);
            pnlMainContent.Controls.Add(pnlRecentSales);
            pnlMainContent.Controls.Add(pnlQuickActions);
            pnlMainContent.Controls.Add(pnlDashboardCards);
            pnlMainContent.Controls.Add(pnlPharmacyInfo);
            pnlMainContent.Controls.Add(pnlHeader);
            pnlMainContent.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            pnlMainContent.Location = new Point(267, 0);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(1083, 850);
            pnlMainContent.TabIndex = 1;
            pnlMainContent.Paint += panel1_Paint;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.GradientActiveCaption;
            pnlFooter.Controls.Add(lblDatabaseStatus);
            pnlFooter.Controls.Add(lblFooterVersion);
            pnlFooter.Location = new Point(20, 800);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1040, 35);
            pnlFooter.TabIndex = 7;
            // 
            // lblDatabaseStatus
            // 
            lblDatabaseStatus.AutoSize = true;
            lblDatabaseStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblDatabaseStatus.Location = new Point(800, 10);
            lblDatabaseStatus.Name = "lblDatabaseStatus";
            lblDatabaseStatus.Size = new Size(211, 20);
            lblDatabaseStatus.TabIndex = 1;
            lblDatabaseStatus.Text = "Veritabanı: Bağlantı Bekleniyor";
            // 
            // lblFooterVersion
            // 
            lblFooterVersion.AutoSize = true;
            lblFooterVersion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblFooterVersion.Location = new Point(5, 10);
            lblFooterVersion.Name = "lblFooterVersion";
            lblFooterVersion.Size = new Size(149, 20);
            lblFooterVersion.TabIndex = 0;
            lblFooterVersion.Text = "A ECZA * Sürüm 1.0.0";
            // 
            // pnlRecentNotifications
            // 
            pnlRecentNotifications.BackColor = SystemColors.GradientActiveCaption;
            pnlRecentNotifications.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentNotifications.Controls.Add(lstRecentNotifications);
            pnlRecentNotifications.Controls.Add(lblRecentNotificationsTitle);
            pnlRecentNotifications.Location = new Point(690, 540);
            pnlRecentNotifications.Name = "pnlRecentNotifications";
            pnlRecentNotifications.Size = new Size(390, 250);
            pnlRecentNotifications.TabIndex = 6;
            // 
            // lstRecentNotifications
            // 
            lstRecentNotifications.BorderStyle = BorderStyle.FixedSingle;
            lstRecentNotifications.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstRecentNotifications.FormattingEnabled = true;
            lstRecentNotifications.Location = new Point(15, 45);
            lstRecentNotifications.Name = "lstRecentNotifications";
            lstRecentNotifications.Size = new Size(360, 182);
            lstRecentNotifications.TabIndex = 1;
            // 
            // lblRecentNotificationsTitle
            // 
            lblRecentNotificationsTitle.AutoSize = true;
            lblRecentNotificationsTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblRecentNotificationsTitle.Location = new Point(15, 10);
            lblRecentNotificationsTitle.Name = "lblRecentNotificationsTitle";
            lblRecentNotificationsTitle.Size = new Size(155, 25);
            lblRecentNotificationsTitle.TabIndex = 0;
            lblRecentNotificationsTitle.Text = "SON BİLDİRİMLER";
            // 
            // pnlRecentSales
            // 
            pnlRecentSales.BackColor = SystemColors.GradientActiveCaption;
            pnlRecentSales.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentSales.Controls.Add(dgvRecentSales);
            pnlRecentSales.Controls.Add(lblRecentSalesTitle);
            pnlRecentSales.Location = new Point(20, 540);
            pnlRecentSales.Name = "pnlRecentSales";
            pnlRecentSales.Size = new Size(650, 250);
            pnlRecentSales.TabIndex = 5;
            // 
            // dgvRecentSales
            // 
            dgvRecentSales.AllowUserToAddRows = false;
            dgvRecentSales.AllowUserToDeleteRows = false;
            dgvRecentSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentSales.Location = new Point(15, 45);
            dgvRecentSales.MultiSelect = false;
            dgvRecentSales.Name = "dgvRecentSales";
            dgvRecentSales.ReadOnly = true;
            dgvRecentSales.RowHeadersVisible = false;
            dgvRecentSales.RowHeadersWidth = 51;
            dgvRecentSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentSales.Size = new Size(620, 185);
            dgvRecentSales.TabIndex = 1;
            // 
            // lblRecentSalesTitle
            // 
            lblRecentSalesTitle.AutoSize = true;
            lblRecentSalesTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblRecentSalesTitle.Location = new Point(15, 10);
            lblRecentSalesTitle.Name = "lblRecentSalesTitle";
            lblRecentSalesTitle.Size = new Size(131, 25);
            lblRecentSalesTitle.TabIndex = 0;
            lblRecentSalesTitle.Text = "SON SATIŞLAR";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = SystemColors.GradientActiveCaption;
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(btnNewOrder);
            pnlQuickActions.Controls.Add(btnNewPurchase);
            pnlQuickActions.Controls.Add(btnPatientsSearch);
            pnlQuickActions.Controls.Add(btnNewSale);
            pnlQuickActions.Controls.Add(lblQuickActionsTitle);
            pnlQuickActions.Location = new Point(20, 390);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(1040, 130);
            pnlQuickActions.TabIndex = 4;
            // 
            // btnNewOrder
            // 
            btnNewOrder.Cursor = Cursors.Hand;
            btnNewOrder.FlatStyle = FlatStyle.Flat;
            btnNewOrder.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnNewOrder.Location = new Point(780, 55);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(240, 50);
            btnNewOrder.TabIndex = 4;
            btnNewOrder.Text = "+ Yeni Sipariş";
            btnNewOrder.UseVisualStyleBackColor = true;
            // 
            // btnNewPurchase
            // 
            btnNewPurchase.Cursor = Cursors.Hand;
            btnNewPurchase.FlatStyle = FlatStyle.Flat;
            btnNewPurchase.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnNewPurchase.Location = new Point(525, 55);
            btnNewPurchase.Name = "btnNewPurchase";
            btnNewPurchase.Size = new Size(240, 50);
            btnNewPurchase.TabIndex = 3;
            btnNewPurchase.Text = "+ Yeni Satın Alma";
            btnNewPurchase.UseVisualStyleBackColor = true;
            // 
            // btnPatientsSearch
            // 
            btnPatientsSearch.Cursor = Cursors.Hand;
            btnPatientsSearch.FlatStyle = FlatStyle.Flat;
            btnPatientsSearch.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnPatientsSearch.Location = new Point(270, 55);
            btnPatientsSearch.Name = "btnPatientsSearch";
            btnPatientsSearch.Size = new Size(240, 50);
            btnPatientsSearch.TabIndex = 2;
            btnPatientsSearch.Text = "Hasta Sorgula";
            btnPatientsSearch.UseVisualStyleBackColor = true;
            // 
            // btnNewSale
            // 
            btnNewSale.Cursor = Cursors.Hand;
            btnNewSale.FlatStyle = FlatStyle.Flat;
            btnNewSale.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnNewSale.Location = new Point(15, 55);
            btnNewSale.Name = "btnNewSale";
            btnNewSale.Size = new Size(240, 50);
            btnNewSale.TabIndex = 1;
            btnNewSale.Text = "+ Yeni Satış";
            btnNewSale.UseVisualStyleBackColor = true;
            // 
            // lblQuickActionsTitle
            // 
            lblQuickActionsTitle.AutoSize = true;
            lblQuickActionsTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblQuickActionsTitle.Location = new Point(15, 10);
            lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            lblQuickActionsTitle.Size = new Size(134, 25);
            lblQuickActionsTitle.TabIndex = 0;
            lblQuickActionsTitle.Text = "HIZLI İŞLEMLER";
            // 
            // pnlDashboardCards
            // 
            pnlDashboardCards.BackColor = SystemColors.GradientActiveCaption;
            pnlDashboardCards.Controls.Add(pnlTodaySales);
            pnlDashboardCards.Controls.Add(pnlCriticalStock);
            pnlDashboardCards.Controls.Add(pnlTotalStock);
            pnlDashboardCards.Controls.Add(pnlMedicineCount);
            pnlDashboardCards.Location = new Point(20, 220);
            pnlDashboardCards.Name = "pnlDashboardCards";
            pnlDashboardCards.Size = new Size(1040, 150);
            pnlDashboardCards.TabIndex = 3;
            // 
            // pnlTodaySales
            // 
            pnlTodaySales.BorderStyle = BorderStyle.FixedSingle;
            pnlTodaySales.Controls.Add(lblTodaySalesValue);
            pnlTodaySales.Controls.Add(lblTodaySalesTitle);
            pnlTodaySales.Location = new Point(525, 10);
            pnlTodaySales.Name = "pnlTodaySales";
            pnlTodaySales.Size = new Size(245, 130);
            pnlTodaySales.TabIndex = 0;
            // 
            // lblTodaySalesValue
            // 
            lblTodaySalesValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTodaySalesValue.Location = new Point(10, 55);
            lblTodaySalesValue.Name = "lblTodaySalesValue";
            lblTodaySalesValue.Size = new Size(225, 55);
            lblTodaySalesValue.TabIndex = 1;
            lblTodaySalesValue.Text = "0,00 TL";
            lblTodaySalesValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTodaySalesTitle
            // 
            lblTodaySalesTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTodaySalesTitle.Location = new Point(10, 15);
            lblTodaySalesTitle.Name = "lblTodaySalesTitle";
            lblTodaySalesTitle.Size = new Size(225, 30);
            lblTodaySalesTitle.TabIndex = 0;
            lblTodaySalesTitle.Text = "Bugünkü Satış Tutarı";
            lblTodaySalesTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlCriticalStock
            // 
            pnlCriticalStock.BorderStyle = BorderStyle.FixedSingle;
            pnlCriticalStock.Controls.Add(lblCriticalStockValue);
            pnlCriticalStock.Controls.Add(lblCriticalStockTitle);
            pnlCriticalStock.Location = new Point(785, 10);
            pnlCriticalStock.Name = "pnlCriticalStock";
            pnlCriticalStock.Size = new Size(245, 130);
            pnlCriticalStock.TabIndex = 2;
            // 
            // lblCriticalStockValue
            // 
            lblCriticalStockValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblCriticalStockValue.Location = new Point(10, 55);
            lblCriticalStockValue.Name = "lblCriticalStockValue";
            lblCriticalStockValue.Size = new Size(225, 55);
            lblCriticalStockValue.TabIndex = 1;
            lblCriticalStockValue.Text = "0";
            lblCriticalStockValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCriticalStockTitle
            // 
            lblCriticalStockTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblCriticalStockTitle.Location = new Point(10, 15);
            lblCriticalStockTitle.Name = "lblCriticalStockTitle";
            lblCriticalStockTitle.Size = new Size(225, 30);
            lblCriticalStockTitle.TabIndex = 0;
            lblCriticalStockTitle.Text = "Kritik Stok Sayısı";
            lblCriticalStockTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTotalStock
            // 
            pnlTotalStock.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalStock.Controls.Add(lblTotalStockValue);
            pnlTotalStock.Controls.Add(lblTotalStockTitle);
            pnlTotalStock.Location = new Point(265, 10);
            pnlTotalStock.Name = "pnlTotalStock";
            pnlTotalStock.Size = new Size(245, 130);
            pnlTotalStock.TabIndex = 1;
            // 
            // lblTotalStockValue
            // 
            lblTotalStockValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTotalStockValue.Location = new Point(10, 55);
            lblTotalStockValue.Name = "lblTotalStockValue";
            lblTotalStockValue.Size = new Size(225, 55);
            lblTotalStockValue.TabIndex = 1;
            lblTotalStockValue.Text = "0";
            lblTotalStockValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalStockTitle
            // 
            lblTotalStockTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTotalStockTitle.Location = new Point(10, 15);
            lblTotalStockTitle.Name = "lblTotalStockTitle";
            lblTotalStockTitle.Size = new Size(225, 30);
            lblTotalStockTitle.TabIndex = 0;
            lblTotalStockTitle.Text = "Toplam Stok Miktarı";
            lblTotalStockTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMedicineCount
            // 
            pnlMedicineCount.BorderStyle = BorderStyle.FixedSingle;
            pnlMedicineCount.Controls.Add(lblMedicineCountValue);
            pnlMedicineCount.Controls.Add(lblMedicineCountTitle);
            pnlMedicineCount.Location = new Point(5, 10);
            pnlMedicineCount.Name = "pnlMedicineCount";
            pnlMedicineCount.Size = new Size(245, 130);
            pnlMedicineCount.TabIndex = 0;
            // 
            // lblMedicineCountValue
            // 
            lblMedicineCountValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMedicineCountValue.Location = new Point(10, 55);
            lblMedicineCountValue.Name = "lblMedicineCountValue";
            lblMedicineCountValue.Size = new Size(225, 55);
            lblMedicineCountValue.TabIndex = 1;
            lblMedicineCountValue.Text = "0";
            lblMedicineCountValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMedicineCountTitle
            // 
            lblMedicineCountTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMedicineCountTitle.Location = new Point(10, 15);
            lblMedicineCountTitle.Name = "lblMedicineCountTitle";
            lblMedicineCountTitle.Size = new Size(225, 30);
            lblMedicineCountTitle.TabIndex = 0;
            lblMedicineCountTitle.Text = "Toplam İlaç Çeşidi";
            lblMedicineCountTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPharmacyInfo
            // 
            pnlPharmacyInfo.BackColor = SystemColors.GradientActiveCaption;
            pnlPharmacyInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlPharmacyInfo.Controls.Add(lblPharmacyDescription);
            pnlPharmacyInfo.Controls.Add(lblPharmacyName);
            pnlPharmacyInfo.Controls.Add(picPharmacyLogo);
            pnlPharmacyInfo.Location = new Point(20, 90);
            pnlPharmacyInfo.Name = "pnlPharmacyInfo";
            pnlPharmacyInfo.Size = new Size(1040, 110);
            pnlPharmacyInfo.TabIndex = 2;
            // 
            // lblPharmacyDescription
            // 
            lblPharmacyDescription.AutoSize = true;
            lblPharmacyDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPharmacyDescription.Location = new Point(115, 60);
            lblPharmacyDescription.Name = "lblPharmacyDescription";
            lblPharmacyDescription.Size = new Size(254, 23);
            lblPharmacyDescription.TabIndex = 2;
            lblPharmacyDescription.Text = "Eczane Yönetim ve Takip Sistemi";
            // 
            // lblPharmacyName
            // 
            lblPharmacyName.AutoSize = true;
            lblPharmacyName.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPharmacyName.Location = new Point(115, 30);
            lblPharmacyName.Name = "lblPharmacyName";
            lblPharmacyName.Size = new Size(238, 38);
            lblPharmacyName.TabIndex = 1;
            lblPharmacyName.Text = "A ECZA ECZANESİ";
            // 
            // picPharmacyLogo
            // 
            picPharmacyLogo.BorderStyle = BorderStyle.FixedSingle;
            picPharmacyLogo.Location = new Point(15, 15);
            picPharmacyLogo.Name = "picPharmacyLogo";
            picPharmacyLogo.Size = new Size(80, 80);
            picPharmacyLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picPharmacyLogo.TabIndex = 0;
            picPharmacyLogo.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.GradientActiveCaption;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(btnHeaderProfile);
            pnlHeader.Controls.Add(btnHeaderNatifications);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1080, 70);
            pnlHeader.TabIndex = 1;
            // 
            // btnHeaderProfile
            // 
            btnHeaderProfile.Cursor = Cursors.Hand;
            btnHeaderProfile.FlatStyle = FlatStyle.Flat;
            btnHeaderProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnHeaderProfile.Location = new Point(920, 17);
            btnHeaderProfile.Name = "btnHeaderProfile";
            btnHeaderProfile.Size = new Size(100, 35);
            btnHeaderProfile.TabIndex = 4;
            btnHeaderProfile.Text = "Admin";
            btnHeaderProfile.UseVisualStyleBackColor = true;
            // 
            // btnHeaderNatifications
            // 
            btnHeaderNatifications.Cursor = Cursors.Hand;
            btnHeaderNatifications.FlatStyle = FlatStyle.Flat;
            btnHeaderNatifications.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnHeaderNatifications.Location = new Point(790, 17);
            btnHeaderNatifications.Name = "btnHeaderNatifications";
            btnHeaderNatifications.Size = new Size(110, 35);
            btnHeaderNatifications.TabIndex = 3;
            btnHeaderNatifications.Text = "Bildirimler";
            btnHeaderNatifications.UseVisualStyleBackColor = true;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblHeaderTitle.Location = new Point(62, 17);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(108, 38);
            lblHeaderTitle.TabIndex = 2;
            lblHeaderTitle.Text = "A ECZA";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1386, 864);
            Controls.Add(btnMenuToggle);
            Controls.Add(pnlSideMenu);
            Controls.Add(pnlMainContent);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Eczane Yönetim Sistemi";
            Load += FrmMain_Load;
            pnlSideMenu.ResumeLayout(false);
            pnlMainContent.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlRecentNotifications.ResumeLayout(false);
            pnlRecentNotifications.PerformLayout();
            pnlRecentSales.ResumeLayout(false);
            pnlRecentSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales).EndInit();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            pnlDashboardCards.ResumeLayout(false);
            pnlTodaySales.ResumeLayout(false);
            pnlCriticalStock.ResumeLayout(false);
            pnlTotalStock.ResumeLayout(false);
            pnlMedicineCount.ResumeLayout(false);
            pnlPharmacyInfo.ResumeLayout(false);
            pnlPharmacyInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPharmacyLogo).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSideMenu;
        private Button btnPrescriptions;
        private Button btnPatients;
        private Button btnHome;
        private Button btnPurchases;
        private Button btnSales;
        private Button btnStock;
        private Button btnSettings;
        private Button btnDailyOperations;
        private Button btnNotifications;
        private Button btnReports;
        private Button btnAbout;
        private Button btnSupport;
        private Button btnMenuToggle;
        private Panel pnlMainContent;
        private Panel pnlHeader;
        private Button btnHeaderProfile;
        private Button btnHeaderNatifications;
        private Label lblHeaderTitle;
        private Panel pnlPharmacyInfo;
        private Label lblPharmacyDescription;
        private Label lblPharmacyName;
        private PictureBox picPharmacyLogo;
        private Panel pnlDashboardCards;
        private Panel pnlMedicineCount;
        private Panel pnlTotalStock;
        private Label lblMedicineCountValue;
        private Label lblMedicineCountTitle;
        private Label lblTotalStockValue;
        private Label lblTotalStockTitle;
        private Panel pnlTodaySales;
        private Panel pnlCriticalStock;
        private Label lblTodaySalesValue;
        private Label lblTodaySalesTitle;
        private Label lblCriticalStockValue;
        private Label lblCriticalStockTitle;
        private Panel pnlQuickActions;
        private Label lblQuickActionsTitle;
        private Button btnNewOrder;
        private Button btnNewPurchase;
        private Button btnPatientsSearch;
        private Button btnNewSale;
        private Panel pnlRecentSales;
        private DataGridView dgvRecentSales;
        private Label lblRecentSalesTitle;
        private Panel pnlRecentNotifications;
        private ListBox lstRecentNotifications;
        private Label lblRecentNotificationsTitle;
        private Panel pnlFooter;
        private Label lblDatabaseStatus;
        private Label lblFooterVersion;
    }
}