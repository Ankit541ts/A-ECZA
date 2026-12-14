namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmSettings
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
            pnlSettingsMain = new Panel();
            grpUserInfo = new GroupBox();
            txtUserRole = new TextBox();
            txtUserName = new TextBox();
            lblUserRole = new Label();
            lblUserName = new Label();
            grpPharmacyInfo = new GroupBox();
            btnSelectLogo = new Button();
            picPharmacyLogo = new PictureBox();
            lblPharmacyLogo = new Label();
            txtPharmacyAddress = new TextBox();
            lblPharmacyAddress = new Label();
            txtPharmacyEmail = new TextBox();
            lblPharmacyEmail = new Label();
            txtPharmacyPhone = new TextBox();
            lblPharmacyPhone = new Label();
            txtPharmacistName = new TextBox();
            lblPharmacistName = new Label();
            txtPharmacyName = new TextBox();
            lblPharmacyName = new Label();
            lblSettingsDescription = new Label();
            lblSettingsTitle = new Label();
            btnSaveSettings = new Button();
            pnlSettingsMain.SuspendLayout();
            grpUserInfo.SuspendLayout();
            grpPharmacyInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPharmacyLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlSettingsMain
            // 
            pnlSettingsMain.Controls.Add(btnSaveSettings);
            pnlSettingsMain.Controls.Add(grpUserInfo);
            pnlSettingsMain.Controls.Add(grpPharmacyInfo);
            pnlSettingsMain.Controls.Add(lblSettingsDescription);
            pnlSettingsMain.Controls.Add(lblSettingsTitle);
            pnlSettingsMain.Dock = DockStyle.Fill;
            pnlSettingsMain.Location = new Point(0, 0);
            pnlSettingsMain.Name = "pnlSettingsMain";
            pnlSettingsMain.Size = new Size(1182, 703);
            pnlSettingsMain.TabIndex = 0;
            // 
            // grpUserInfo
            // 
            grpUserInfo.Controls.Add(txtUserRole);
            grpUserInfo.Controls.Add(txtUserName);
            grpUserInfo.Controls.Add(lblUserRole);
            grpUserInfo.Controls.Add(lblUserName);
            grpUserInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            grpUserInfo.Location = new Point(30, 410);
            grpUserInfo.Name = "grpUserInfo";
            grpUserInfo.Size = new Size(1045, 150);
            grpUserInfo.TabIndex = 3;
            grpUserInfo.TabStop = false;
            grpUserInfo.Text = "Kullanıcı Bilgileri";
            // 
            // txtUserRole
            // 
            txtUserRole.Location = new Point(680, 42);
            txtUserRole.Name = "txtUserRole";
            txtUserRole.Size = new Size(300, 30);
            txtUserRole.TabIndex = 3;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(180, 42);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(300, 30);
            txtUserName.TabIndex = 2;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Location = new Point(550, 45);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(111, 23);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Görev / Yetki:";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(25, 45);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(107, 23);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Kullanıcı Adı:";
            // 
            // grpPharmacyInfo
            // 
            grpPharmacyInfo.Controls.Add(btnSelectLogo);
            grpPharmacyInfo.Controls.Add(picPharmacyLogo);
            grpPharmacyInfo.Controls.Add(lblPharmacyLogo);
            grpPharmacyInfo.Controls.Add(txtPharmacyAddress);
            grpPharmacyInfo.Controls.Add(lblPharmacyAddress);
            grpPharmacyInfo.Controls.Add(txtPharmacyEmail);
            grpPharmacyInfo.Controls.Add(lblPharmacyEmail);
            grpPharmacyInfo.Controls.Add(txtPharmacyPhone);
            grpPharmacyInfo.Controls.Add(lblPharmacyPhone);
            grpPharmacyInfo.Controls.Add(txtPharmacistName);
            grpPharmacyInfo.Controls.Add(lblPharmacistName);
            grpPharmacyInfo.Controls.Add(txtPharmacyName);
            grpPharmacyInfo.Controls.Add(lblPharmacyName);
            grpPharmacyInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            grpPharmacyInfo.Location = new Point(30, 120);
            grpPharmacyInfo.Name = "grpPharmacyInfo";
            grpPharmacyInfo.Size = new Size(1045, 260);
            grpPharmacyInfo.TabIndex = 2;
            grpPharmacyInfo.TabStop = false;
            grpPharmacyInfo.Text = "Eczane Bilgileri";
            // 
            // btnSelectLogo
            // 
            btnSelectLogo.Location = new Point(800, 190);
            btnSelectLogo.Name = "btnSelectLogo";
            btnSelectLogo.Size = new Size(100, 35);
            btnSelectLogo.TabIndex = 12;
            btnSelectLogo.Text = "Logo Seç";
            btnSelectLogo.UseVisualStyleBackColor = true;
            btnSelectLogo.Click += btnSelectLogo_Click;
            // 
            // picPharmacyLogo
            // 
            picPharmacyLogo.BorderStyle = BorderStyle.FixedSingle;
            picPharmacyLogo.Location = new Point(680, 170);
            picPharmacyLogo.Name = "picPharmacyLogo";
            picPharmacyLogo.Size = new Size(100, 75);
            picPharmacyLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picPharmacyLogo.TabIndex = 11;
            picPharmacyLogo.TabStop = false;
            // 
            // lblPharmacyLogo
            // 
            lblPharmacyLogo.AutoSize = true;
            lblPharmacyLogo.Location = new Point(550, 180);
            lblPharmacyLogo.Name = "lblPharmacyLogo";
            lblPharmacyLogo.Size = new Size(127, 23);
            lblPharmacyLogo.TabIndex = 10;
            lblPharmacyLogo.Text = "Eczane Logosu:";
            // 
            // txtPharmacyAddress
            // 
            txtPharmacyAddress.Location = new Point(680, 87);
            txtPharmacyAddress.Name = "txtPharmacyAddress";
            txtPharmacyAddress.Size = new Size(300, 30);
            txtPharmacyAddress.TabIndex = 9;
            // 
            // lblPharmacyAddress
            // 
            lblPharmacyAddress.AutoSize = true;
            lblPharmacyAddress.Location = new Point(550, 90);
            lblPharmacyAddress.Name = "lblPharmacyAddress";
            lblPharmacyAddress.Size = new Size(57, 23);
            lblPharmacyAddress.TabIndex = 8;
            lblPharmacyAddress.Text = "Adres:";
            // 
            // txtPharmacyEmail
            // 
            txtPharmacyEmail.Location = new Point(180, 175);
            txtPharmacyEmail.Name = "txtPharmacyEmail";
            txtPharmacyEmail.Size = new Size(300, 30);
            txtPharmacyEmail.TabIndex = 7;
            // 
            // lblPharmacyEmail
            // 
            lblPharmacyEmail.AutoSize = true;
            lblPharmacyEmail.Location = new Point(25, 182);
            lblPharmacyEmail.Name = "lblPharmacyEmail";
            lblPharmacyEmail.Size = new Size(72, 23);
            lblPharmacyEmail.TabIndex = 6;
            lblPharmacyEmail.Text = "E-posta:";
            // 
            // txtPharmacyPhone
            // 
            txtPharmacyPhone.Location = new Point(180, 135);
            txtPharmacyPhone.Name = "txtPharmacyPhone";
            txtPharmacyPhone.Size = new Size(300, 30);
            txtPharmacyPhone.TabIndex = 5;
            // 
            // lblPharmacyPhone
            // 
            lblPharmacyPhone.AutoSize = true;
            lblPharmacyPhone.Location = new Point(25, 135);
            lblPharmacyPhone.Name = "lblPharmacyPhone";
            lblPharmacyPhone.Size = new Size(68, 23);
            lblPharmacyPhone.TabIndex = 4;
            lblPharmacyPhone.Text = "Telefon:";
            // 
            // txtPharmacistName
            // 
            txtPharmacistName.Location = new Point(180, 87);
            txtPharmacistName.Name = "txtPharmacistName";
            txtPharmacistName.Size = new Size(300, 30);
            txtPharmacistName.TabIndex = 3;
            // 
            // lblPharmacistName
            // 
            lblPharmacistName.AutoSize = true;
            lblPharmacistName.Location = new Point(25, 90);
            lblPharmacistName.Name = "lblPharmacistName";
            lblPharmacistName.Size = new Size(90, 23);
            lblPharmacistName.TabIndex = 2;
            lblPharmacistName.Text = "Eczacı Adı:";
            // 
            // txtPharmacyName
            // 
            txtPharmacyName.Location = new Point(180, 42);
            txtPharmacyName.Name = "txtPharmacyName";
            txtPharmacyName.Size = new Size(300, 30);
            txtPharmacyName.TabIndex = 1;
            // 
            // lblPharmacyName
            // 
            lblPharmacyName.AutoSize = true;
            lblPharmacyName.Location = new Point(25, 45);
            lblPharmacyName.Name = "lblPharmacyName";
            lblPharmacyName.Size = new Size(97, 23);
            lblPharmacyName.TabIndex = 0;
            lblPharmacyName.Text = "Eczane Adı:";
            // 
            // lblSettingsDescription
            // 
            lblSettingsDescription.AutoSize = true;
            lblSettingsDescription.Location = new Point(32, 75);
            lblSettingsDescription.Name = "lblSettingsDescription";
            lblSettingsDescription.Size = new Size(325, 20);
            lblSettingsDescription.TabIndex = 1;
            lblSettingsDescription.Text = "Eczane ve kullanıcı bilgilerinizi buradan yönetin.";
            // 
            // lblSettingsTitle
            // 
            lblSettingsTitle.AutoSize = true;
            lblSettingsTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSettingsTitle.Location = new Point(30, 25);
            lblSettingsTitle.Name = "lblSettingsTitle";
            lblSettingsTitle.Size = new Size(253, 46);
            lblSettingsTitle.TabIndex = 0;
            lblSettingsTitle.Text = "Profil ve Ayarlar";
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnSaveSettings.Location = new Point(30, 590);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(180, 45);
            btnSaveSettings.TabIndex = 4;
            btnSaveSettings.Text = "Bilgileri Kaydet";
            btnSaveSettings.UseVisualStyleBackColor = true;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // FrmSettings
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlSettingsMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Profil ve Ayarlar";
            pnlSettingsMain.ResumeLayout(false);
            pnlSettingsMain.PerformLayout();
            grpUserInfo.ResumeLayout(false);
            grpUserInfo.PerformLayout();
            grpPharmacyInfo.ResumeLayout(false);
            grpPharmacyInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPharmacyLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSettingsMain;
        private GroupBox grpPharmacyInfo;
        private Label lblPharmacyName;
        private Label lblSettingsDescription;
        private Label lblSettingsTitle;
        private TextBox txtPharmacyAddress;
        private Label lblPharmacyAddress;
        private TextBox txtPharmacyEmail;
        private Label lblPharmacyEmail;
        private TextBox txtPharmacyPhone;
        private Label lblPharmacyPhone;
        private TextBox txtPharmacistName;
        private Label lblPharmacistName;
        private TextBox txtPharmacyName;
        private GroupBox grpUserInfo;
        private TextBox textBox2;
        private TextBox txtUserName;
        private TextBox txtUserRole;
        private Label lblUserRole;
        private Label lblUserName;
        private Button btnSelectLogo;
        private PictureBox picPharmacyLogo;
        private Label lblPharmacyLogo;
        private Button btnSaveSettings;
    }
}