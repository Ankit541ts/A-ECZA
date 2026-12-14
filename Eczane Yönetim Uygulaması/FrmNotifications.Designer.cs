namespace Eczane_Yönetim_Uygulaması
{
    partial class FrmNotifications
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlNotificationsMain;
        private System.Windows.Forms.Label lblNotificationsTitle;
        private System.Windows.Forms.Label lblNotificationsDescription;
        private System.Windows.Forms.DataGridView dgvNotifications;
        private System.Windows.Forms.Button btnRefreshNotifications;
        private System.Windows.Forms.Label lblNotificationCount;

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
            this.pnlNotificationsMain = new System.Windows.Forms.Panel();
            this.lblNotificationsTitle = new System.Windows.Forms.Label();
            this.lblNotificationsDescription = new System.Windows.Forms.Label();
            this.dgvNotifications = new System.Windows.Forms.DataGridView();
            this.btnRefreshNotifications = new System.Windows.Forms.Button();
            this.lblNotificationCount = new System.Windows.Forms.Label();

            this.pnlNotificationsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).BeginInit();
            this.SuspendLayout();

            // 
            // FrmNotifications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Name = "FrmNotifications";
            this.Text = "A ECZA - Bildirimler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // 
            // pnlNotificationsMain
            // 
            this.pnlNotificationsMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotificationsMain.Location = new System.Drawing.Point(0, 0);
            this.pnlNotificationsMain.Name = "pnlNotificationsMain";
            this.pnlNotificationsMain.Size = new System.Drawing.Size(1182, 703);
            this.pnlNotificationsMain.TabIndex = 0;

            // 
            // lblNotificationsTitle
            // 
            this.lblNotificationsTitle.AutoSize = true;
            this.lblNotificationsTitle.Font = new System.Drawing.Font(
                "Segoe UI",
                20F,
                System.Drawing.FontStyle.Bold
            );
            this.lblNotificationsTitle.Location = new System.Drawing.Point(30, 25);
            this.lblNotificationsTitle.Name = "lblNotificationsTitle";
            this.lblNotificationsTitle.Size = new System.Drawing.Size(180, 37);
            this.lblNotificationsTitle.TabIndex = 1;
            this.lblNotificationsTitle.Text = "Bildirimler";

            // 
            // lblNotificationsDescription
            // 
            this.lblNotificationsDescription.AutoSize = true;
            this.lblNotificationsDescription.Font = new System.Drawing.Font(
                "Segoe UI",
                10F,
                System.Drawing.FontStyle.Regular
            );
            this.lblNotificationsDescription.Location = new System.Drawing.Point(32, 75);
            this.lblNotificationsDescription.Name = "lblNotificationsDescription";
            this.lblNotificationsDescription.Size = new System.Drawing.Size(400, 19);
            this.lblNotificationsDescription.TabIndex = 2;
            this.lblNotificationsDescription.Text =
                "Kritik stok, miadı geçmiş ve yaklaşan miat bildirimlerini görüntüleyin.";

            // 
            // dgvNotifications
            // 
            this.dgvNotifications.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotifications.Location = new System.Drawing.Point(30, 120);
            this.dgvNotifications.Name = "dgvNotifications";
            this.dgvNotifications.Size = new System.Drawing.Size(1045, 450);
            this.dgvNotifications.TabIndex = 3;

            this.dgvNotifications.ReadOnly = true;
            this.dgvNotifications.AllowUserToAddRows = false;
            this.dgvNotifications.AllowUserToDeleteRows = false;
            this.dgvNotifications.RowHeadersVisible = false;
            this.dgvNotifications.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotifications.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // 
            // btnRefreshNotifications
            // 
            this.btnRefreshNotifications.Location = new System.Drawing.Point(30, 600);
            this.btnRefreshNotifications.Name = "btnRefreshNotifications";
            this.btnRefreshNotifications.Size = new System.Drawing.Size(180, 40);
            this.btnRefreshNotifications.TabIndex = 4;
            this.btnRefreshNotifications.Text = "Bildirimleri Yenile";
            this.btnRefreshNotifications.UseVisualStyleBackColor = true;

            // 
            // lblNotificationCount
            // 
            this.lblNotificationCount.AutoSize = true;
            this.lblNotificationCount.Font = new System.Drawing.Font(
                "Segoe UI",
                11F,
                System.Drawing.FontStyle.Bold
            );
            this.lblNotificationCount.Location = new System.Drawing.Point(250, 610);
            this.lblNotificationCount.Name = "lblNotificationCount";
            this.lblNotificationCount.Size = new System.Drawing.Size(150, 20);
            this.lblNotificationCount.TabIndex = 5;
            this.lblNotificationCount.Text = "Toplam Bildirim: 0";

            // 
            // Controls
            // 
            this.pnlNotificationsMain.Controls.Add(this.lblNotificationsTitle);
            this.pnlNotificationsMain.Controls.Add(this.lblNotificationsDescription);
            this.pnlNotificationsMain.Controls.Add(this.dgvNotifications);
            this.pnlNotificationsMain.Controls.Add(this.btnRefreshNotifications);
            this.pnlNotificationsMain.Controls.Add(this.lblNotificationCount);

            this.Controls.Add(this.pnlNotificationsMain);

            this.pnlNotificationsMain.ResumeLayout(false);
            this.pnlNotificationsMain.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).EndInit();
            this.ResumeLayout(false);
        }
    }
}