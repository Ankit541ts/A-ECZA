namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmAbout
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
            pnlAboutMain = new Panel();
            lblAboutTitle = new Label();
            lblAboutDescription = new Label();
            grpApplicationInfo = new GroupBox();
            lblAppName = new Label();
            this.lblAppType = new Label();
            this.lblAppVersion = new Label();
            this.lblDevelopment = new Label();
            lblDatabase = new Label();
            grpProjectDescription = new GroupBox();
            lblProjectDescription = new Label();
            pnlAboutMain.SuspendLayout();
            grpApplicationInfo.SuspendLayout();
            grpProjectDescription.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAboutMain
            // 
            pnlAboutMain.Controls.Add(grpProjectDescription);
            pnlAboutMain.Controls.Add(grpApplicationInfo);
            pnlAboutMain.Controls.Add(lblAboutDescription);
            pnlAboutMain.Controls.Add(lblAboutTitle);
            pnlAboutMain.Dock = DockStyle.Fill;
            pnlAboutMain.Location = new Point(0, 0);
            pnlAboutMain.Name = "pnlAboutMain";
            pnlAboutMain.Size = new Size(1182, 703);
            pnlAboutMain.TabIndex = 0;
            // 
            // lblAboutTitle
            // 
            lblAboutTitle.AutoSize = true;
            lblAboutTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAboutTitle.Location = new Point(30, 25);
            lblAboutTitle.Name = "lblAboutTitle";
            lblAboutTitle.Size = new Size(278, 46);
            lblAboutTitle.TabIndex = 0;
            lblAboutTitle.Text = "A ECZA Hakkında";
            // 
            // lblAboutDescription
            // 
            lblAboutDescription.AutoSize = true;
            lblAboutDescription.Location = new Point(32, 75);
            lblAboutDescription.Name = "lblAboutDescription";
            lblAboutDescription.Size = new Size(377, 20);
            lblAboutDescription.TabIndex = 1;
            lblAboutDescription.Text = "A ECZA Eczane Yönetim Sistemi hakkında genel bilgiler.";
            lblAboutDescription.Click += label2_Click;
            // 
            // grpApplicationInfo
            // 
            grpApplicationInfo.Controls.Add(lblDatabase);
            grpApplicationInfo.Controls.Add(this.lblDevelopment);
            grpApplicationInfo.Controls.Add(this.lblAppVersion);
            grpApplicationInfo.Controls.Add(this.lblAppType);
            grpApplicationInfo.Controls.Add(lblAppName);
            grpApplicationInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            grpApplicationInfo.Location = new Point(30, 130);
            grpApplicationInfo.Name = "grpApplicationInfo";
            grpApplicationInfo.Size = new Size(1045, 250);
            grpApplicationInfo.TabIndex = 2;
            grpApplicationInfo.TabStop = false;
            grpApplicationInfo.Text = "Uygulama Bilgileri";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Location = new Point(25, 45);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(183, 23);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Uygulama Adı: A ECZA";
            // 
            // lblAppType
            // 
            this.lblAppType.AutoSize = true;
            this.lblAppType.Location = new Point(25, 85);
            this.lblAppType.Name = "lblAppType";
            this.lblAppType.Size = new Size(315, 23);
            this.lblAppType.TabIndex = 1;
            this.lblAppType.Text = "Uygulama Türü: Eczane Yönetim Sistemi";
            // 
            // lblAppVersion
            // 
            this.lblAppVersion.AutoSize = true;
            this.lblAppVersion.Location = new Point(25, 127);
            this.lblAppVersion.Name = "lblAppVersion";
            this.lblAppVersion.Size = new Size(104, 23);
            this.lblAppVersion.TabIndex = 2;
            this.lblAppVersion.Text = "Sürüm: 1.0.0";
            // 
            // lblDevelopment
            // 
            this.lblDevelopment.AutoSize = true;
            this.lblDevelopment.Location = new Point(25, 165);
            this.lblDevelopment.Name = "lblDevelopment";
            this.lblDevelopment.Size = new Size(299, 23);
            this.lblDevelopment.TabIndex = 3;
            this.lblDevelopment.Text = "Geliştirme Ortamı: C# Windows Forms";
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(25, 200);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(244, 23);
            lblDatabase.TabIndex = 4;
            lblDatabase.Text = "Veritabanı: Henüz belirlenmedi";
            lblDatabase.Click += label5_Click;
            // 
            // grpProjectDescription
            // 
            grpProjectDescription.Controls.Add(lblProjectDescription);
            grpProjectDescription.Location = new Point(30, 410);
            grpProjectDescription.Name = "grpProjectDescription";
            grpProjectDescription.Size = new Size(1045, 130);
            grpProjectDescription.TabIndex = 3;
            grpProjectDescription.TabStop = false;
            grpProjectDescription.Text = "Proje Hakkında";
            // 
            // lblProjectDescription
            // 
            lblProjectDescription.Location = new Point(25, 45);
            lblProjectDescription.Name = "lblProjectDescription";
            lblProjectDescription.Size = new Size(980, 55);
            lblProjectDescription.TabIndex = 0;
            lblProjectDescription.Text = "A ECZA, eczanelerin hasta, reçete, stok, satış, satın alma ve raporlama işlemlerini tek bir sistem üzerinden yönetebilmesi amacıyla geliştirilmiş bir eczane yönetim uygulamasıdır.";
            // 
            // FrmAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlAboutMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Hakkında";
            pnlAboutMain.ResumeLayout(false);
            pnlAboutMain.PerformLayout();
            grpApplicationInfo.ResumeLayout(false);
            grpApplicationInfo.PerformLayout();
            grpProjectDescription.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAboutMain;
        private GroupBox grpApplicationInfo;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblAppName;
        private Label lblAppType;
        private Label lblAboutDescription;
        private Label lblAboutTitle;
        private Label lblDatabase;
        private GroupBox grpProjectDescription;
        private Label lblProjectDescription;
        private Label lblAppVersion;
        private Label lblDevelopment;
    }
}