namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmSupport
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
            pnlSupportMain = new Panel();
            lblSupportTitle = new Label();
            lblSupportDescription = new Label();
            grpContactInfo = new GroupBox();
            lblSupportEmail = new Label();
            lblSupportPhone = new Label();
            lblSupportHours = new Label();
            lblDeveloperInfo = new Label();
            pnlSupportMain.SuspendLayout();
            grpContactInfo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSupportMain
            // 
            pnlSupportMain.Controls.Add(grpContactInfo);
            pnlSupportMain.Controls.Add(lblSupportDescription);
            pnlSupportMain.Controls.Add(lblSupportTitle);
            pnlSupportMain.Dock = DockStyle.Fill;
            pnlSupportMain.Location = new Point(0, 0);
            pnlSupportMain.Name = "pnlSupportMain";
            pnlSupportMain.Size = new Size(1182, 703);
            pnlSupportMain.TabIndex = 0;
            // 
            // lblSupportTitle
            // 
            lblSupportTitle.AutoSize = true;
            lblSupportTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSupportTitle.Location = new Point(30, 25);
            lblSupportTitle.Name = "lblSupportTitle";
            lblSupportTitle.Size = new Size(251, 46);
            lblSupportTitle.TabIndex = 0;
            lblSupportTitle.Text = "Destek Merkezi";
            // 
            // lblSupportDescription
            // 
            lblSupportDescription.AutoSize = true;
            lblSupportDescription.Location = new Point(32, 75);
            lblSupportDescription.Name = "lblSupportDescription";
            lblSupportDescription.Size = new Size(519, 20);
            lblSupportDescription.TabIndex = 1;
            lblSupportDescription.Text = "A ECZA kullanımıyla ilgili destek ve iletişim bilgilerine buradan ulaşabilirsiniz.";
            // 
            // grpContactInfo
            // 
            grpContactInfo.Controls.Add(lblDeveloperInfo);
            grpContactInfo.Controls.Add(lblSupportHours);
            grpContactInfo.Controls.Add(lblSupportPhone);
            grpContactInfo.Controls.Add(lblSupportEmail);
            grpContactInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            grpContactInfo.Location = new Point(30, 130);
            grpContactInfo.Name = "grpContactInfo";
            grpContactInfo.Size = new Size(1045, 220);
            grpContactInfo.TabIndex = 2;
            grpContactInfo.TabStop = false;
            grpContactInfo.Text = "İletişim Bilgileri";
            // 
            // lblSupportEmail
            // 
            lblSupportEmail.AutoSize = true;
            lblSupportEmail.Location = new Point(25, 40);
            lblSupportEmail.Name = "lblSupportEmail";
            lblSupportEmail.Size = new Size(278, 23);
            lblSupportEmail.TabIndex = 0;
            lblSupportEmail.Text = "Destek E-posta: destek@aecza.com";
            // 
            // lblSupportPhone
            // 
            lblSupportPhone.AutoSize = true;
            lblSupportPhone.Location = new Point(25, 80);
            lblSupportPhone.Name = "lblSupportPhone";
            lblSupportPhone.Size = new Size(243, 23);
            lblSupportPhone.TabIndex = 1;
            lblSupportPhone.Text = "Destek Telefon: 0850 000 00 00";
            // 
            // lblSupportHours
            // 
            lblSupportHours.AutoSize = true;
            lblSupportHours.Location = new Point(25, 119);
            lblSupportHours.Name = "lblSupportHours";
            lblSupportHours.Size = new Size(303, 23);
            lblSupportHours.TabIndex = 2;
            lblSupportHours.Text = "Çalışma Saatleri: Hafta içi 09:00 - 18:00";
            // 
            // lblDeveloperInfo
            // 
            lblDeveloperInfo.AutoSize = true;
            lblDeveloperInfo.Location = new Point(25, 155);
            lblDeveloperInfo.Name = "lblDeveloperInfo";
            lblDeveloperInfo.Size = new Size(228, 23);
            lblDeveloperInfo.TabIndex = 3;
            lblDeveloperInfo.Text = "Geliştirici: A ECZA Proje Ekibi";
            // 
            // FrmSupport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlSupportMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSupport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Destek Merkezi";
            pnlSupportMain.ResumeLayout(false);
            pnlSupportMain.PerformLayout();
            grpContactInfo.ResumeLayout(false);
            grpContactInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSupportMain;
        private Label lblSupportDescription;
        private Label lblSupportTitle;
        private GroupBox grpContactInfo;
        private Label lblDeveloperInfo;
        private Label lblSupportHours;
        private Label lblSupportPhone;
        private Label lblSupportEmail;
    }
}