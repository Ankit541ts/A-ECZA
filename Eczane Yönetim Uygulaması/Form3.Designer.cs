namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmPatients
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
            components = new System.ComponentModel.Container();
            pnlPatientsHeader = new Panel();
            lblPatientsHeaderTitle = new Label();
            pnlPatientsSearch = new Panel();
            btnPatientSearch = new Button();
            txtPatientSearch = new TextBox();
            lblPatientsSearch = new Label();
            lblPatientsSearchTitle = new Label();
            pnlPatientDetails = new Panel();
            btnClearPatient = new Button();
            btnPatientHistory = new Button();
            btnUpdatePatient = new Button();
            btnSavePatient = new Button();
            dtpPatientRegistrationDate = new DateTimePicker();
            lblPatientRegistrationDate = new Label();
            txtPatientAddress = new TextBox();
            lblPatientAddress = new Label();
            cmbPatientGender = new ComboBox();
            lblPatientGender = new Label();
            txtPatientPhone = new TextBox();
            lblPatientPhone = new Label();
            dtpPatientBirthDate = new DateTimePicker();
            lblPatientBirthDate = new Label();
            txtPatientLastName = new TextBox();
            lblPatientLastName = new Label();
            txtPatientFirstName = new TextBox();
            lblPatientFirstName = new Label();
            txtPatientTC = new TextBox();
            lblPatientTC = new Label();
            lblPatientDetailsTitle = new Label();
            pnlPatientList = new Panel();
            dgvPatients = new DataGridView();
            HASTAID = new DataGridViewTextBoxColumn();
            TCKimlikNo = new DataGridViewTextBoxColumn();
            Ad = new DataGridViewTextBoxColumn();
            Soyad = new DataGridViewTextBoxColumn();
            Telefon = new DataGridViewTextBoxColumn();
            KayitTarihi = new DataGridViewTextBoxColumn();
            DogumTarihi = new DataGridViewTextBoxColumn();
            Cinsiyet = new DataGridViewTextBoxColumn();
            Adres = new DataGridViewTextBoxColumn();
            lblPatientCount = new Label();
            lblPatientListTitle = new Label();
            hastaBindingSource = new BindingSource(components);
            pnlPatientsHeader.SuspendLayout();
            pnlPatientsSearch.SuspendLayout();
            pnlPatientDetails.SuspendLayout();
            pnlPatientList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hastaBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlPatientsHeader
            // 
            pnlPatientsHeader.BackColor = SystemColors.GradientActiveCaption;
            pnlPatientsHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlPatientsHeader.Controls.Add(lblPatientsHeaderTitle);
            pnlPatientsHeader.Location = new Point(20, 15);
            pnlPatientsHeader.Name = "pnlPatientsHeader";
            pnlPatientsHeader.Size = new Size(1140, 60);
            pnlPatientsHeader.TabIndex = 0;
            // 
            // lblPatientsHeaderTitle
            // 
            lblPatientsHeaderTitle.AutoSize = true;
            lblPatientsHeaderTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPatientsHeaderTitle.Location = new Point(20, 18);
            lblPatientsHeaderTitle.Name = "lblPatientsHeaderTitle";
            lblPatientsHeaderTitle.Size = new Size(233, 38);
            lblPatientsHeaderTitle.TabIndex = 0;
            lblPatientsHeaderTitle.Text = "HASTA YÖNETİMİ";
            // 
            // pnlPatientsSearch
            // 
            pnlPatientsSearch.BackColor = SystemColors.GradientActiveCaption;
            pnlPatientsSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlPatientsSearch.Controls.Add(btnPatientSearch);
            pnlPatientsSearch.Controls.Add(txtPatientSearch);
            pnlPatientsSearch.Controls.Add(lblPatientsSearch);
            pnlPatientsSearch.Controls.Add(lblPatientsSearchTitle);
            pnlPatientsSearch.Location = new Point(20, 90);
            pnlPatientsSearch.Name = "pnlPatientsSearch";
            pnlPatientsSearch.Size = new Size(1140, 110);
            pnlPatientsSearch.TabIndex = 1;
            // 
            // btnPatientSearch
            // 
            btnPatientSearch.Cursor = Cursors.Hand;
            btnPatientSearch.Location = new Point(640, 45);
            btnPatientSearch.Name = "btnPatientSearch";
            btnPatientSearch.Size = new Size(110, 35);
            btnPatientSearch.TabIndex = 3;
            btnPatientSearch.Text = "ARA";
            btnPatientSearch.UseVisualStyleBackColor = true;
            btnPatientSearch.Click += btnPatientSearch_Click;
            // 
            // txtPatientSearch
            // 
            txtPatientSearch.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPatientSearch.Location = new Point(220, 48);
            txtPatientSearch.Name = "txtPatientSearch";
            txtPatientSearch.Size = new Size(400, 31);
            txtPatientSearch.TabIndex = 2;
            // 
            // lblPatientsSearch
            // 
            lblPatientsSearch.AutoSize = true;
            lblPatientsSearch.Location = new Point(15, 55);
            lblPatientsSearch.Name = "lblPatientsSearch";
            lblPatientsSearch.Size = new Size(186, 20);
            lblPatientsSearch.TabIndex = 1;
            lblPatientsSearch.Text = "T. C. Kimlik No / Ad Soyad:";
            // 
            // lblPatientsSearchTitle
            // 
            lblPatientsSearchTitle.AutoSize = true;
            lblPatientsSearchTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPatientsSearchTitle.Location = new Point(15, 10);
            lblPatientsSearchTitle.Name = "lblPatientsSearchTitle";
            lblPatientsSearchTitle.Size = new Size(107, 25);
            lblPatientsSearchTitle.TabIndex = 0;
            lblPatientsSearchTitle.Text = "HASTA ARA";
            // 
            // pnlPatientDetails
            // 
            pnlPatientDetails.BackColor = SystemColors.GradientActiveCaption;
            pnlPatientDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlPatientDetails.Controls.Add(btnClearPatient);
            pnlPatientDetails.Controls.Add(btnPatientHistory);
            pnlPatientDetails.Controls.Add(btnUpdatePatient);
            pnlPatientDetails.Controls.Add(btnSavePatient);
            pnlPatientDetails.Controls.Add(dtpPatientRegistrationDate);
            pnlPatientDetails.Controls.Add(lblPatientRegistrationDate);
            pnlPatientDetails.Controls.Add(txtPatientAddress);
            pnlPatientDetails.Controls.Add(lblPatientAddress);
            pnlPatientDetails.Controls.Add(cmbPatientGender);
            pnlPatientDetails.Controls.Add(lblPatientGender);
            pnlPatientDetails.Controls.Add(txtPatientPhone);
            pnlPatientDetails.Controls.Add(lblPatientPhone);
            pnlPatientDetails.Controls.Add(dtpPatientBirthDate);
            pnlPatientDetails.Controls.Add(lblPatientBirthDate);
            pnlPatientDetails.Controls.Add(txtPatientLastName);
            pnlPatientDetails.Controls.Add(lblPatientLastName);
            pnlPatientDetails.Controls.Add(txtPatientFirstName);
            pnlPatientDetails.Controls.Add(lblPatientFirstName);
            pnlPatientDetails.Controls.Add(txtPatientTC);
            pnlPatientDetails.Controls.Add(lblPatientTC);
            pnlPatientDetails.Controls.Add(lblPatientDetailsTitle);
            pnlPatientDetails.Location = new Point(20, 220);
            pnlPatientDetails.Name = "pnlPatientDetails";
            pnlPatientDetails.Size = new Size(550, 530);
            pnlPatientDetails.TabIndex = 2;
            // 
            // btnClearPatient
            // 
            btnClearPatient.Cursor = Cursors.Hand;
            btnClearPatient.FlatStyle = FlatStyle.Flat;
            btnClearPatient.Location = new Point(320, 475);
            btnClearPatient.Name = "btnClearPatient";
            btnClearPatient.Size = new Size(100, 50);
            btnClearPatient.TabIndex = 20;
            btnClearPatient.Text = "TEMİZLE";
            btnClearPatient.UseVisualStyleBackColor = true;
            btnClearPatient.Click += button2_Click;
            // 
            // btnPatientHistory
            // 
            btnPatientHistory.Cursor = Cursors.Hand;
            btnPatientHistory.FlatStyle = FlatStyle.Flat;
            btnPatientHistory.Location = new Point(435, 475);
            btnPatientHistory.Name = "btnPatientHistory";
            btnPatientHistory.Size = new Size(100, 50);
            btnPatientHistory.TabIndex = 19;
            btnPatientHistory.Text = "HASTA GEÇMİŞİ";
            btnPatientHistory.UseVisualStyleBackColor = true;
            btnPatientHistory.Click += btnPatientHistory_Click;
            // 
            // btnUpdatePatient
            // 
            btnUpdatePatient.Cursor = Cursors.Hand;
            btnUpdatePatient.FlatStyle = FlatStyle.Flat;
            btnUpdatePatient.Location = new Point(185, 475);
            btnUpdatePatient.Name = "btnUpdatePatient";
            btnUpdatePatient.Size = new Size(120, 50);
            btnUpdatePatient.TabIndex = 18;
            btnUpdatePatient.Text = "GÜNCELLE";
            btnUpdatePatient.UseVisualStyleBackColor = true;
            btnUpdatePatient.Click += btnUpdatePatient_Click;
            // 
            // btnSavePatient
            // 
            btnSavePatient.Cursor = Cursors.Hand;
            btnSavePatient.FlatStyle = FlatStyle.Flat;
            btnSavePatient.Location = new Point(20, 475);
            btnSavePatient.Name = "btnSavePatient";
            btnSavePatient.Size = new Size(150, 50);
            btnSavePatient.TabIndex = 17;
            btnSavePatient.Text = "HASTA KAYDET";
            btnSavePatient.UseVisualStyleBackColor = true;
            btnSavePatient.Click += btnSavePatient_Click;
            // 
            // dtpPatientRegistrationDate
            // 
            dtpPatientRegistrationDate.Format = DateTimePickerFormat.Short;
            dtpPatientRegistrationDate.Location = new Point(180, 408);
            dtpPatientRegistrationDate.Name = "dtpPatientRegistrationDate";
            dtpPatientRegistrationDate.Size = new Size(330, 27);
            dtpPatientRegistrationDate.TabIndex = 16;
            // 
            // lblPatientRegistrationDate
            // 
            lblPatientRegistrationDate.AutoSize = true;
            lblPatientRegistrationDate.Location = new Point(20, 415);
            lblPatientRegistrationDate.Name = "lblPatientRegistrationDate";
            lblPatientRegistrationDate.Size = new Size(84, 20);
            lblPatientRegistrationDate.TabIndex = 15;
            lblPatientRegistrationDate.Text = "Kayıt Tarihi:";
            // 
            // txtPatientAddress
            // 
            txtPatientAddress.Location = new Point(180, 358);
            txtPatientAddress.Multiline = true;
            txtPatientAddress.Name = "txtPatientAddress";
            txtPatientAddress.Size = new Size(330, 45);
            txtPatientAddress.TabIndex = 14;
            // 
            // lblPatientAddress
            // 
            lblPatientAddress.AutoSize = true;
            lblPatientAddress.Location = new Point(20, 365);
            lblPatientAddress.Name = "lblPatientAddress";
            lblPatientAddress.Size = new Size(50, 20);
            lblPatientAddress.TabIndex = 13;
            lblPatientAddress.Text = "Adres:";
            // 
            // cmbPatientGender
            // 
            cmbPatientGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatientGender.FormattingEnabled = true;
            cmbPatientGender.Items.AddRange(new object[] { "Kadın ", "Erkek" });
            cmbPatientGender.Location = new Point(180, 308);
            cmbPatientGender.Name = "cmbPatientGender";
            cmbPatientGender.Size = new Size(330, 28);
            cmbPatientGender.TabIndex = 12;
            // 
            // lblPatientGender
            // 
            lblPatientGender.AutoSize = true;
            lblPatientGender.Location = new Point(20, 315);
            lblPatientGender.Name = "lblPatientGender";
            lblPatientGender.Size = new Size(63, 20);
            lblPatientGender.TabIndex = 11;
            lblPatientGender.Text = "Cinsiyet:";
            // 
            // txtPatientPhone
            // 
            txtPatientPhone.Location = new Point(180, 258);
            txtPatientPhone.MaxLength = 15;
            txtPatientPhone.Name = "txtPatientPhone";
            txtPatientPhone.Size = new Size(330, 27);
            txtPatientPhone.TabIndex = 10;
            // 
            // lblPatientPhone
            // 
            lblPatientPhone.AutoSize = true;
            lblPatientPhone.Location = new Point(20, 265);
            lblPatientPhone.Name = "lblPatientPhone";
            lblPatientPhone.Size = new Size(61, 20);
            lblPatientPhone.TabIndex = 9;
            lblPatientPhone.Text = "Telefon:";
            // 
            // dtpPatientBirthDate
            // 
            dtpPatientBirthDate.Format = DateTimePickerFormat.Short;
            dtpPatientBirthDate.Location = new Point(180, 208);
            dtpPatientBirthDate.Name = "dtpPatientBirthDate";
            dtpPatientBirthDate.Size = new Size(330, 27);
            dtpPatientBirthDate.TabIndex = 8;
            // 
            // lblPatientBirthDate
            // 
            lblPatientBirthDate.AutoSize = true;
            lblPatientBirthDate.Location = new Point(20, 215);
            lblPatientBirthDate.Name = "lblPatientBirthDate";
            lblPatientBirthDate.Size = new Size(101, 20);
            lblPatientBirthDate.TabIndex = 7;
            lblPatientBirthDate.Text = "Doğum Tarihi:";
            // 
            // txtPatientLastName
            // 
            txtPatientLastName.Location = new Point(180, 158);
            txtPatientLastName.Name = "txtPatientLastName";
            txtPatientLastName.Size = new Size(330, 27);
            txtPatientLastName.TabIndex = 6;
            // 
            // lblPatientLastName
            // 
            lblPatientLastName.AutoSize = true;
            lblPatientLastName.Location = new Point(20, 165);
            lblPatientLastName.Name = "lblPatientLastName";
            lblPatientLastName.Size = new Size(53, 20);
            lblPatientLastName.TabIndex = 5;
            lblPatientLastName.Text = "Soyad:";
            // 
            // txtPatientFirstName
            // 
            txtPatientFirstName.Location = new Point(180, 108);
            txtPatientFirstName.Name = "txtPatientFirstName";
            txtPatientFirstName.Size = new Size(330, 27);
            txtPatientFirstName.TabIndex = 4;
            // 
            // lblPatientFirstName
            // 
            lblPatientFirstName.AutoSize = true;
            lblPatientFirstName.Location = new Point(20, 115);
            lblPatientFirstName.Name = "lblPatientFirstName";
            lblPatientFirstName.Size = new Size(31, 20);
            lblPatientFirstName.TabIndex = 3;
            lblPatientFirstName.Text = "Ad:";
            // 
            // txtPatientTC
            // 
            txtPatientTC.Location = new Point(180, 58);
            txtPatientTC.MaxLength = 11;
            txtPatientTC.Name = "txtPatientTC";
            txtPatientTC.Size = new Size(330, 27);
            txtPatientTC.TabIndex = 2;
            // 
            // lblPatientTC
            // 
            lblPatientTC.AutoSize = true;
            lblPatientTC.Location = new Point(20, 65);
            lblPatientTC.Name = "lblPatientTC";
            lblPatientTC.Size = new Size(104, 20);
            lblPatientTC.TabIndex = 1;
            lblPatientTC.Text = "T.C. Kimlik No:";
            // 
            // lblPatientDetailsTitle
            // 
            lblPatientDetailsTitle.AutoSize = true;
            lblPatientDetailsTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPatientDetailsTitle.Location = new Point(15, 15);
            lblPatientDetailsTitle.Name = "lblPatientDetailsTitle";
            lblPatientDetailsTitle.Size = new Size(144, 25);
            lblPatientDetailsTitle.TabIndex = 0;
            lblPatientDetailsTitle.Text = "HASTA BİLGİLERİ";
            // 
            // pnlPatientList
            // 
            pnlPatientList.BackColor = SystemColors.GradientActiveCaption;
            pnlPatientList.BorderStyle = BorderStyle.FixedSingle;
            pnlPatientList.Controls.Add(dgvPatients);
            pnlPatientList.Controls.Add(lblPatientCount);
            pnlPatientList.Controls.Add(lblPatientListTitle);
            pnlPatientList.Location = new Point(590, 220);
            pnlPatientList.Name = "pnlPatientList";
            pnlPatientList.Size = new Size(550, 530);
            pnlPatientList.TabIndex = 3;
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { HASTAID, TCKimlikNo, Ad, Soyad, Telefon, KayitTarihi, DogumTarihi, Cinsiyet, Adres });
            dgvPatients.Location = new Point(15, 55);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(520, 450);
            dgvPatients.TabIndex = 2;
            dgvPatients.CellContentClick += dgvPatients_CellContentClick;
            // 
            // HASTAID
            // 
            HASTAID.HeaderText = "Hasta ID";
            HASTAID.MinimumWidth = 6;
            HASTAID.Name = "HASTAID";
            HASTAID.ReadOnly = true;
            // 
            // TCKimlikNo
            // 
            TCKimlikNo.HeaderText = "T.C. Kimlik No";
            TCKimlikNo.MinimumWidth = 6;
            TCKimlikNo.Name = "TCKimlikNo";
            TCKimlikNo.ReadOnly = true;
            // 
            // Ad
            // 
            Ad.HeaderText = "Ad";
            Ad.MinimumWidth = 6;
            Ad.Name = "Ad";
            Ad.ReadOnly = true;
            // 
            // Soyad
            // 
            Soyad.HeaderText = "Soyad";
            Soyad.MinimumWidth = 6;
            Soyad.Name = "Soyad";
            Soyad.ReadOnly = true;
            // 
            // Telefon
            // 
            Telefon.HeaderText = "Telefon";
            Telefon.MinimumWidth = 6;
            Telefon.Name = "Telefon";
            Telefon.ReadOnly = true;
            // 
            // KayitTarihi
            // 
            KayitTarihi.HeaderText = "Kayıt Tarihi";
            KayitTarihi.MinimumWidth = 6;
            KayitTarihi.Name = "KayitTarihi";
            KayitTarihi.ReadOnly = true;
            // 
            // DogumTarihi
            // 
            DogumTarihi.HeaderText = "Doğum Tarihi";
            DogumTarihi.MinimumWidth = 6;
            DogumTarihi.Name = "DogumTarihi";
            DogumTarihi.ReadOnly = true;
            // 
            // Cinsiyet
            // 
            Cinsiyet.HeaderText = "Cinsiyet";
            Cinsiyet.MinimumWidth = 6;
            Cinsiyet.Name = "Cinsiyet";
            Cinsiyet.ReadOnly = true;
            // 
            // Adres
            // 
            Adres.HeaderText = "Adres";
            Adres.MinimumWidth = 6;
            Adres.Name = "Adres";
            Adres.ReadOnly = true;
            // 
            // lblPatientCount
            // 
            lblPatientCount.AutoSize = true;
            lblPatientCount.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPatientCount.Location = new Point(380, 18);
            lblPatientCount.Name = "lblPatientCount";
            lblPatientCount.Size = new Size(139, 25);
            lblPatientCount.TabIndex = 1;
            lblPatientCount.Text = "Toplam Hasta: 0";
            // 
            // lblPatientListTitle
            // 
            lblPatientListTitle.AutoSize = true;
            lblPatientListTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPatientListTitle.Location = new Point(15, 15);
            lblPatientListTitle.Name = "lblPatientListTitle";
            lblPatientListTitle.Size = new Size(162, 25);
            lblPatientListTitle.TabIndex = 0;
            lblPatientListTitle.Text = "KAYITLI HASTALAR";
            // 
            // hastaBindingSource
            // 
            hastaBindingSource.DataSource = typeof(Hasta);
            // 
            // FrmPatients
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 803);
            Controls.Add(pnlPatientList);
            Controls.Add(pnlPatientDetails);
            Controls.Add(pnlPatientsSearch);
            Controls.Add(pnlPatientsHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPatients";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A EZCA - HASTA YÖNETİMİ";
            Load += FrmPatients_Load;
            pnlPatientsHeader.ResumeLayout(false);
            pnlPatientsHeader.PerformLayout();
            pnlPatientsSearch.ResumeLayout(false);
            pnlPatientsSearch.PerformLayout();
            pnlPatientDetails.ResumeLayout(false);
            pnlPatientDetails.PerformLayout();
            pnlPatientList.ResumeLayout(false);
            pnlPatientList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ((System.ComponentModel.ISupportInitialize)hastaBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPatientsHeader;
        private Label lblPatientsHeaderTitle;
        private Panel pnlPatientsSearch;
        private TextBox txtPatientSearch;
        private Label lblPatientsSearch;
        private Label lblPatientsSearchTitle;
        private Button btnPatientSearch;
        private Panel pnlPatientDetails;
        private TextBox txtPatientFirstName;
        private Label lblPatientFirstName;
        private TextBox txtPatientTC;
        private Label lblPatientTC;
        private Label lblPatientDetailsTitle;
        private DateTimePicker dtpPatientBirthDate;
        private Label lblPatientBirthDate;
        private TextBox txtPatientLastName;
        private Label lblPatientLastName;
        private ComboBox cmbPatientGender;
        private Label lblPatientGender;
        private TextBox txtPatientPhone;
        private Label lblPatientPhone;
        private Button btnSavePatient;
        private DateTimePicker dtpPatientRegistrationDate;
        private Label lblPatientRegistrationDate;
        private TextBox txtPatientAddress;
        private Label lblPatientAddress;
        private Button btnClearPatient;
        private Button btnPatientHistory;
        private Button btnUpdatePatient;
        private Panel pnlPatientList;
        private Label lblPatientListTitle;
        private DataGridView dgvPatients;
        private Label lblPatientCount;
        private BindingSource hastaBindingSource;
        private DataGridViewTextBoxColumn HASTAID;
        private DataGridViewTextBoxColumn TCKimlikNo;
        private DataGridViewTextBoxColumn Ad;
        private DataGridViewTextBoxColumn Soyad;
        private DataGridViewTextBoxColumn Telefon;
        private DataGridViewTextBoxColumn KayitTarihi;
        private DataGridViewTextBoxColumn DogumTarihi;
        private DataGridViewTextBoxColumn Cinsiyet;
        private DataGridViewTextBoxColumn Adres;
    }
}