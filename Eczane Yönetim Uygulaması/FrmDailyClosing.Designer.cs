using System;
using System.Drawing;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmDailyClosing
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlDailyClosingMain = new Panel();
            grpDailySummary = new GroupBox();
            lblTransactionCount = new Label();
            lblCardSales = new Label();
            lblCashSales = new Label();
            lblTotalSales = new Label();
            btnCloseDay = new Button();
            btnOpenDay = new Button();
            grpCashInfo = new GroupBox();
            nudOpeningCash = new NumericUpDown();
            lblOpeningDate = new Label();
            lblCashStatus = new Label();
            lblOpeningCash = new Label();
            lblDailyClosinDescription = new Label();
            lblDailyClosingTitle = new Label();

            pnlDailyClosingMain.SuspendLayout();
            grpDailySummary.SuspendLayout();
            grpCashInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOpeningCash).BeginInit();

            SuspendLayout();

            // 
            // pnlDailyClosingMain
            // 
            pnlDailyClosingMain.Controls.Add(grpDailySummary);
            pnlDailyClosingMain.Controls.Add(btnCloseDay);
            pnlDailyClosingMain.Controls.Add(btnOpenDay);
            pnlDailyClosingMain.Controls.Add(grpCashInfo);
            pnlDailyClosingMain.Controls.Add(lblDailyClosinDescription);
            pnlDailyClosingMain.Controls.Add(lblDailyClosingTitle);
            pnlDailyClosingMain.Dock = DockStyle.Fill;
            pnlDailyClosingMain.Location = new Point(0, 0);
            pnlDailyClosingMain.Name = "pnlDailyClosingMain";
            pnlDailyClosingMain.Size = new Size(1182, 703);
            pnlDailyClosingMain.TabIndex = 0;

            // 
            // grpDailySummary
            // 
            grpDailySummary.Controls.Add(lblTransactionCount);
            grpDailySummary.Controls.Add(lblCardSales);
            grpDailySummary.Controls.Add(lblCashSales);
            grpDailySummary.Controls.Add(lblTotalSales);
            grpDailySummary.Font = new Font(
                "Segoe UI",
                10.2F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                162
            );
            grpDailySummary.Location = new Point(30, 370);
            grpDailySummary.Name = "grpDailySummary";
            grpDailySummary.Size = new Size(1045, 200);
            grpDailySummary.TabIndex = 5;
            grpDailySummary.TabStop = false;
            grpDailySummary.Text = "Günlük Satış Özeti";

            // 
            // lblTransactionCount
            // 
            lblTransactionCount.AutoSize = true;
            lblTransactionCount.Location = new Point(500, 90);
            lblTransactionCount.Name = "lblTransactionCount";
            lblTransactionCount.Size = new Size(114, 23);
            lblTransactionCount.TabIndex = 3;
            lblTransactionCount.Text = "İşlem Sayısı: 0";

            // 
            // lblCardSales
            // 
            lblCardSales.AutoSize = true;
            lblCardSales.Location = new Point(500, 45);
            lblCardSales.Name = "lblCardSales";
            lblCardSales.Size = new Size(143, 23);
            lblCardSales.TabIndex = 2;
            lblCardSales.Text = "Kart Satış: 0,00 TL";

            // 
            // lblCashSales
            // 
            lblCashSales.AutoSize = true;
            lblCashSales.Location = new Point(25, 90);
            lblCashSales.Name = "lblCashSales";
            lblCashSales.Size = new Size(152, 23);
            lblCashSales.TabIndex = 1;
            lblCashSales.Text = "Nakit Satış: 0,00 TL";

            // 
            // lblTotalSales
            // 
            lblTotalSales.AutoSize = true;
            lblTotalSales.Location = new Point(25, 45);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(167, 23);
            lblTotalSales.TabIndex = 0;
            lblTotalSales.Text = "Toplam Satış: 0,00 TL";

            // 
            // btnCloseDay
            // 
            btnCloseDay.Font = new Font(
                "Segoe UI",
                10.2F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                162
            );
            btnCloseDay.Location = new Point(250, 295);
            btnCloseDay.Name = "btnCloseDay";
            btnCloseDay.Size = new Size(200, 45);
            btnCloseDay.TabIndex = 4;
            btnCloseDay.Text = "Gün Kapanışı Yap";
            btnCloseDay.UseVisualStyleBackColor = true;

            // 
            // btnOpenDay
            // 
            btnOpenDay.Font = new Font(
                "Segoe UI",
                10.2F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                162
            );
            btnOpenDay.Location = new Point(30, 295);
            btnOpenDay.Name = "btnOpenDay";
            btnOpenDay.Size = new Size(200, 45);
            btnOpenDay.TabIndex = 3;
            btnOpenDay.Text = "Gün Açılışı Yap";
            btnOpenDay.UseVisualStyleBackColor = true;

            // 
            // grpCashInfo
            // 
            grpCashInfo.Controls.Add(nudOpeningCash);
            grpCashInfo.Controls.Add(lblOpeningDate);
            grpCashInfo.Controls.Add(lblCashStatus);
            grpCashInfo.Controls.Add(lblOpeningCash);
            grpCashInfo.Font = new Font(
                "Segoe UI",
                10.2F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                162
            );
            grpCashInfo.Location = new Point(30, 120);
            grpCashInfo.Name = "grpCashInfo";
            grpCashInfo.Size = new Size(1045, 150);
            grpCashInfo.TabIndex = 2;
            grpCashInfo.TabStop = false;
            grpCashInfo.Text = "Kasa Bilgileri";

            // 
            // nudOpeningCash
            // 
            nudOpeningCash.DecimalPlaces = 2;
            nudOpeningCash.Location = new Point(190, 37);
            nudOpeningCash.Maximum = new decimal(
                new int[] { 10000000, 0, 0, 0 }
            );
            nudOpeningCash.Name = "nudOpeningCash";
            nudOpeningCash.Size = new Size(150, 30);
            nudOpeningCash.TabIndex = 3;
            nudOpeningCash.ThousandsSeparator = true;

            // 
            // lblOpeningDate
            // 
            lblOpeningDate.AutoSize = true;
            lblOpeningDate.Location = new Point(500, 40);
            lblOpeningDate.Name = "lblOpeningDate";
            lblOpeningDate.Size = new Size(111, 23);
            lblOpeningDate.TabIndex = 2;
            lblOpeningDate.Text = "İşlem Tarihi: -";

            // 
            // lblCashStatus
            // 
            lblCashStatus.AutoSize = true;
            lblCashStatus.Location = new Point(25, 85);
            lblCashStatus.Name = "lblCashStatus";
            lblCashStatus.Size = new Size(168, 23);
            lblCashStatus.TabIndex = 1;
            lblCashStatus.Text = "Kasa Durumu: Kapalı";

            // 
            // lblOpeningCash
            // 
            lblOpeningCash.AutoSize = true;
            lblOpeningCash.Location = new Point(25, 40);
            lblOpeningCash.Name = "lblOpeningCash";
            lblOpeningCash.Size = new Size(135, 23);
            lblOpeningCash.TabIndex = 0;
            lblOpeningCash.Text = "Açılış Kasası (TL):";

            // 
            // lblDailyClosinDescription
            // 
            lblDailyClosinDescription.AutoSize = true;
            lblDailyClosinDescription.Location = new Point(32, 75);
            lblDailyClosinDescription.Name = "lblDailyClosinDescription";
            lblDailyClosinDescription.Size = new Size(397, 20);
            lblDailyClosinDescription.TabIndex = 1;
            lblDailyClosinDescription.Text =
                "Günlük kasa işlemlerinizi ve satış özetinizi buradan yönetin.";

            // 
            // lblDailyClosingTitle
            // 
            lblDailyClosingTitle.AutoSize = true;
            lblDailyClosingTitle.Font = new Font(
                "Segoe UI",
                19.8000011F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                162
            );
            lblDailyClosingTitle.Location = new Point(30, 25);
            lblDailyClosingTitle.Name = "lblDailyClosingTitle";
            lblDailyClosingTitle.Size = new Size(312, 46);
            lblDailyClosingTitle.TabIndex = 0;
            lblDailyClosingTitle.Text = "Gün Açılış / Kapanış";

            // 
            // FrmDailyClosing
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlDailyClosingMain);
            Name = "FrmDailyClosing";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A ECZA - Gün Açılış / Kapanış";

            pnlDailyClosingMain.ResumeLayout(false);
            pnlDailyClosingMain.PerformLayout();
            grpDailySummary.ResumeLayout(false);
            grpDailySummary.PerformLayout();
            grpCashInfo.ResumeLayout(false);
            grpCashInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudOpeningCash).EndInit();

            ResumeLayout(false);
        }

        private Panel pnlDailyClosingMain;
        private Label lblDailyClosingTitle;
        private GroupBox grpCashInfo;
        private Label lblOpeningCash;
        private Label lblCashStatus;
        private Label lblOpeningDate;
        private Label lblDailyClosinDescription;
        private NumericUpDown nudOpeningCash;
        private GroupBox grpDailySummary;
        private Label lblTransactionCount;
        private Label lblCashSales;
        private Label lblCardSales;
        private Label lblTotalSales;
        private Button btnCloseDay;
        private Button btnOpenDay;
    }
}