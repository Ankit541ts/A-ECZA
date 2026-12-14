namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmAddMedicine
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
            pnlMedicineInfo = new Panel();
            txtMedicineDuration = new TextBox();
            txtMedicineUsage = new TextBox();
            txtMedicineQuantity = new TextBox();
            txtMedicineName = new TextBox();
            txtMedicineCode = new TextBox();
            lblMedicineDuration = new Label();
            lblMedicineUsage = new Label();
            lblMedicineQuantity = new Label();
            lblMedicineName = new Label();
            lblMedicineCode = new Label();
            lblMedicineInfoTitle = new Label();
            btnSaveMedicine = new Button();
            btnCancelMedicine = new Button();
            pnlMedicineInfo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMedicineInfo
            // 
            pnlMedicineInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlMedicineInfo.Controls.Add(txtMedicineDuration);
            pnlMedicineInfo.Controls.Add(txtMedicineUsage);
            pnlMedicineInfo.Controls.Add(txtMedicineQuantity);
            pnlMedicineInfo.Controls.Add(txtMedicineName);
            pnlMedicineInfo.Controls.Add(txtMedicineCode);
            pnlMedicineInfo.Controls.Add(lblMedicineDuration);
            pnlMedicineInfo.Controls.Add(lblMedicineUsage);
            pnlMedicineInfo.Controls.Add(lblMedicineQuantity);
            pnlMedicineInfo.Controls.Add(lblMedicineName);
            pnlMedicineInfo.Controls.Add(lblMedicineCode);
            pnlMedicineInfo.Controls.Add(lblMedicineInfoTitle);
            pnlMedicineInfo.Location = new Point(20, 20);
            pnlMedicineInfo.Name = "pnlMedicineInfo";
            pnlMedicineInfo.Size = new Size(590, 420);
            pnlMedicineInfo.TabIndex = 0;
            // 
            // txtMedicineDuration
            // 
            txtMedicineDuration.Location = new Point(160, 298);
            txtMedicineDuration.Name = "txtMedicineDuration";
            txtMedicineDuration.Size = new Size(400, 27);
            txtMedicineDuration.TabIndex = 10;
            // 
            // txtMedicineUsage
            // 
            txtMedicineUsage.Location = new Point(160, 208);
            txtMedicineUsage.Multiline = true;
            txtMedicineUsage.Name = "txtMedicineUsage";
            txtMedicineUsage.Size = new Size(400, 75);
            txtMedicineUsage.TabIndex = 9;
            txtMedicineUsage.TextChanged += textBox4_TextChanged;
            // 
            // txtMedicineQuantity
            // 
            txtMedicineQuantity.Location = new Point(160, 158);
            txtMedicineQuantity.Name = "txtMedicineQuantity";
            txtMedicineQuantity.Size = new Size(400, 27);
            txtMedicineQuantity.TabIndex = 8;
            // 
            // txtMedicineName
            // 
            txtMedicineName.Location = new Point(160, 108);
            txtMedicineName.Name = "txtMedicineName";
            txtMedicineName.Size = new Size(400, 27);
            txtMedicineName.TabIndex = 7;
            // 
            // txtMedicineCode
            // 
            txtMedicineCode.Location = new Point(160, 58);
            txtMedicineCode.Name = "txtMedicineCode";
            txtMedicineCode.Size = new Size(400, 27);
            txtMedicineCode.TabIndex = 6;
            // 
            // lblMedicineDuration
            // 
            lblMedicineDuration.AutoSize = true;
            lblMedicineDuration.Location = new Point(15, 305);
            lblMedicineDuration.Name = "lblMedicineDuration";
            lblMedicineDuration.Size = new Size(110, 20);
            lblMedicineDuration.TabIndex = 5;
            lblMedicineDuration.Text = "Kullanım Süresi";
            // 
            // lblMedicineUsage
            // 
            lblMedicineUsage.AutoSize = true;
            lblMedicineUsage.Location = new Point(15, 215);
            lblMedicineUsage.Name = "lblMedicineUsage";
            lblMedicineUsage.Size = new Size(123, 20);
            lblMedicineUsage.TabIndex = 4;
            lblMedicineUsage.Text = "Kullanım Talimatı";
            // 
            // lblMedicineQuantity
            // 
            lblMedicineQuantity.AutoSize = true;
            lblMedicineQuantity.Location = new Point(15, 165);
            lblMedicineQuantity.Name = "lblMedicineQuantity";
            lblMedicineQuantity.Size = new Size(51, 20);
            lblMedicineQuantity.TabIndex = 3;
            lblMedicineQuantity.Text = "Miktar";
            // 
            // lblMedicineName
            // 
            lblMedicineName.AutoSize = true;
            lblMedicineName.Location = new Point(15, 115);
            lblMedicineName.Name = "lblMedicineName";
            lblMedicineName.Size = new Size(59, 20);
            lblMedicineName.TabIndex = 2;
            lblMedicineName.Text = "İlaç Adı";
            // 
            // lblMedicineCode
            // 
            lblMedicineCode.AutoSize = true;
            lblMedicineCode.Location = new Point(15, 65);
            lblMedicineCode.Name = "lblMedicineCode";
            lblMedicineCode.Size = new Size(71, 20);
            lblMedicineCode.TabIndex = 1;
            lblMedicineCode.Text = "İlaç Kodu";
            // 
            // lblMedicineInfoTitle
            // 
            lblMedicineInfoTitle.AutoSize = true;
            lblMedicineInfoTitle.Location = new Point(15, 10);
            lblMedicineInfoTitle.Name = "lblMedicineInfoTitle";
            lblMedicineInfoTitle.Size = new Size(87, 20);
            lblMedicineInfoTitle.TabIndex = 0;
            lblMedicineInfoTitle.Text = "İlaç Bilgileri";
            // 
            // btnSaveMedicine
            // 
            btnSaveMedicine.Location = new Point(330, 455);
            btnSaveMedicine.Name = "btnSaveMedicine";
            btnSaveMedicine.Size = new Size(120, 40);
            btnSaveMedicine.TabIndex = 1;
            btnSaveMedicine.Text = "İlacı Ekle";
            btnSaveMedicine.UseVisualStyleBackColor = true;
            btnSaveMedicine.Click += btnSaveMedicine_Click;
            // 
            // btnCancelMedicine
            // 
            btnCancelMedicine.Location = new Point(460, 455);
            btnCancelMedicine.Name = "btnCancelMedicine";
            btnCancelMedicine.Size = new Size(120, 40);
            btnCancelMedicine.TabIndex = 2;
            btnCancelMedicine.Text = "İptal";
            btnCancelMedicine.UseVisualStyleBackColor = true;
            btnCancelMedicine.Click += btnCancelMedicine_Click;
            // 
            // FrmAddMedicine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 503);
            Controls.Add(btnCancelMedicine);
            Controls.Add(btnSaveMedicine);
            Controls.Add(pnlMedicineInfo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAddMedicine";
            StartPosition = FormStartPosition.CenterParent;
            Text = "A ECZA - Reçeteye İlaç Ekle";
            pnlMedicineInfo.ResumeLayout(false);
            pnlMedicineInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMedicineInfo;
        private Label lblMedicineInfoTitle;
        private TextBox txtMedicineDuration;
        private TextBox txtMedicineUsage;
        private TextBox txtMedicineQuantity;
        private TextBox txtMedicineName;
        private TextBox txtMedicineCode;
        private Label lblMedicineDuration;
        private Label lblMedicineUsage;
        private Label lblMedicineQuantity;
        private Label lblMedicineName;
        private Label lblMedicineCode;
        private Button btnSaveMedicine;
        private Button btnCancelMedicine;
    }
}