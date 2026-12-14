namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLoginCard = new Panel();
            btnLogin = new Button();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSystemTitle = new Label();
            lblAppTitle = new Label();
            picLogo = new PictureBox();
            lblVersion = new Label();
            pnlLoginCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(chkShowPassword);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(lblPassword);
            pnlLoginCard.Controls.Add(txtUsername);
            pnlLoginCard.Controls.Add(lblUsername);
            pnlLoginCard.Controls.Add(lblSystemTitle);
            pnlLoginCard.Controls.Add(lblAppTitle);
            pnlLoginCard.Controls.Add(picLogo);
            pnlLoginCard.Location = new Point(300, 100);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(400, 450);
            pnlLoginCard.TabIndex = 0;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ControlDarkDark;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnLogin.ForeColor = SystemColors.Window;
            btnLogin.Location = new Point(50, 395);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 40);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "GİRİŞ YAP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(50, 370);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(119, 24);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Şifreyi Göster";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPassword.Location = new Point(50, 335);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 31);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPassword.Location = new Point(50, 310);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(43, 23);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Şifre";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUsername.Location = new Point(50, 260);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 31);
            txtUsername.TabIndex = 4;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblUsername.Location = new Point(50, 235);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(103, 23);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // lblSystemTitle
            // 
            lblSystemTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSystemTitle.Location = new Point(50, 185);
            lblSystemTitle.Name = "lblSystemTitle";
            lblSystemTitle.Size = new Size(300, 30);
            lblSystemTitle.TabIndex = 2;
            lblSystemTitle.Text = "ECZANE YÖNETİM SİSTEMİ";
            lblSystemTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Font = new Font("Segoe UI Light", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAppTitle.Location = new Point(50, 140);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(300, 40);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "A ECZA";
            lblAppTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // picLogo
            // 
            picLogo.BorderStyle = BorderStyle.FixedSingle;
            picLogo.Location = new Point(150, 25);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(100, 100);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(12, 628);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(149, 20);
            lblVersion.TabIndex = 9;
            lblVersion.Text = "A ECZA * Sürüm 1.0.0";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(982, 657);
            Controls.Add(lblVersion);
            Controls.Add(pnlLoginCard);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eczane Yönetim Uygulaması";
            Load += Form1_Load;
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlLoginCard;
        private Label lblAppTitle;
        private PictureBox picLogo;
        private Label lblSystemTitle;
        private TextBox txtUsername;
        private Label lblUsername;
        private CheckBox chkShowPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnLogin;
        private Label lblVersion;
    }
}
