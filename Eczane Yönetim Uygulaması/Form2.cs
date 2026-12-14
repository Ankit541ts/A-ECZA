using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            
            btnNewSale.Click += btnNewSale_Click;
            btnPatientsSearch.Click += btnPatientsSearch_Click;
            btnNewPurchase.Click += btnNewPurchase_Click;
            btnNewOrder.Click += btnNewOrder_Click;

            
            btnHeaderNatifications.Click += btnHeaderNatifications_Click;
            btnHeaderProfile.Click += btnHeaderProfile_Click;

            
            btnHome.Click += btnHome_Click;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            AnaSayfaGuncelle();
        }

        
        private void AnaSayfaGuncelle()
        {
            IlacBilgileriniGuncelle();
            SatisBilgileriniGuncelle();
            SonSatislariGetir();
            SonBildirimleriGetir();
        }

        
        private void IlacBilgileriniGuncelle()
        {
            var aktifIlaclar = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi)
                .ToList();

            
            lblMedicineCountValue.Text =
                aktifIlaclar.Count.ToString();

            
            int toplamStok = aktifIlaclar
                .Sum(x => x.StokMiktari);

            lblTotalStockValue.Text =
                toplamStok.ToString();

            
            int kritikStokSayisi = aktifIlaclar
                .Count(x => x.StokMiktari <= x.MinimumStokSeviyesi);

            lblCriticalStockValue.Text =
                kritikStokSayisi.ToString();
        }

       
        private void SatisBilgileriniGuncelle()
        {
            decimal bugunkuSatis = VeriDeposu.Satislar
                .Where(x => x.SatisTarihi.Date == DateTime.Today)
                .Sum(x => x.ToplamTutar);

            lblTodaySalesValue.Text =
                bugunkuSatis.ToString("N2") + " TL";
        }

        
        private void SonSatislariGetir()
        {
            var sonSatislar = VeriDeposu.Satislar
                .OrderByDescending(x => x.SatisTarihi)
                .Take(5)
                .Select(x => new
                {
                    SatisTarihi = x.SatisTarihi.ToString("dd.MM.yyyy HH:mm"),
                    OdemeTuru = x.OdemeTuru,
                    ToplamTutar = x.ToplamTutar.ToString("N2") + " TL"
                })
                .ToList();

            dgvRecentSales.DataSource = null;
            dgvRecentSales.DataSource = sonSatislar;

            dgvRecentSales.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentSales.ReadOnly = true;
            dgvRecentSales.AllowUserToAddRows = false;
            dgvRecentSales.AllowUserToDeleteRows = false;
            dgvRecentSales.RowHeadersVisible = false;
        }

        
        private void SonBildirimleriGetir()
        {
            lstRecentNotifications.Items.Clear();

            var aktifIlaclar = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi)
                .ToList();

            
            foreach (var ilac in aktifIlaclar
                .Where(x => x.StokMiktari <= x.MinimumStokSeviyesi))
            {
                lstRecentNotifications.Items.Add(
                    "Kritik Stok: " + ilac.IlacAdi +
                    " - Stok: " + ilac.StokMiktari
                );
            }

            
            foreach (var ilac in aktifIlaclar
                .Where(x => x.SonKullanmaTarihi.Date < DateTime.Today))
            {
                lstRecentNotifications.Items.Add(
                    "SKT Geçmiş: " + ilac.IlacAdi
                );
            }

            
            foreach (var ilac in aktifIlaclar
                .Where(x =>
                    x.SonKullanmaTarihi.Date >= DateTime.Today &&
                    x.SonKullanmaTarihi.Date <= DateTime.Today.AddDays(30)))
            {
                lstRecentNotifications.Items.Add(
                    "SKT Yaklaşıyor: " + ilac.IlacAdi +
                    " - " + ilac.SonKullanmaTarihi.ToShortDateString()
                );
            }

            if (lstRecentNotifications.Items.Count == 0)
            {
                lstRecentNotifications.Items.Add(
                    "Şu anda bildiriminiz bulunmuyor."
                );
            }
        }

        private void btnMenuToggle_Click(object sender, EventArgs e)
        {
            if (pnlSideMenu.Visible)
            {
                pnlSideMenu.Visible = false;
                btnMenuToggle.Location = new Point(10, 10);
            }
            else
            {
                pnlSideMenu.Visible = true;
                btnMenuToggle.Location = new Point(280, 10);
            }
        }

        
        private void btnHome_Click(object sender, EventArgs e)
        {
            AnaSayfaGuncelle();
        }

        
        private void btnPatients_Click(object sender, EventArgs e)
        {
            FrmPatients frm = new FrmPatients();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnPrescriptions_Click(object sender, EventArgs e)
        {
            FrmPrescription frm = new FrmPrescription();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnStock_Click(object sender, EventArgs e)
        {
            FrmStock frm = new FrmStock();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnSales_Click(object sender, EventArgs e)
        {
            FrmSales frm = new FrmSales();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

       
        private void btnPurchases_Click(object sender, EventArgs e)
        {
            FrmPurchasing frm = new FrmPurchasing();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnReports_Click(object sender, EventArgs e)
        {
            FrmReports frm = new FrmReports();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            FrmNotifications frm = new FrmNotifications();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnDailyOperations_Click(object sender, EventArgs e)
        {
            FrmDailyClosing frm = new FrmDailyClosing();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnSettings_Click(object sender, EventArgs e)
        {
            FrmSettings frm = new FrmSettings();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnSupport_Click(object sender, EventArgs e)
        {
            FrmSupport frm = new FrmSupport();
            frm.ShowDialog();
        }

       
        private void btnAbout_Click(object sender, EventArgs e)
        {
            FrmAbout frm = new FrmAbout();
            frm.ShowDialog();
        }

        
        private void btnNewSale_Click(object sender, EventArgs e)
        {
            FrmSales frm = new FrmSales();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnPatientsSearch_Click(object sender, EventArgs e)
        {
            FrmPatients frm = new FrmPatients();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnNewPurchase_Click(object sender, EventArgs e)
        {
            FrmPurchasing frm = new FrmPurchasing();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            FrmPurchasing frm = new FrmPurchasing();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

      
        private void btnHeaderNatifications_Click(object sender, EventArgs e)
        {
            FrmNotifications frm = new FrmNotifications();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

        
        private void btnHeaderProfile_Click(object sender, EventArgs e)
        {
            FrmSettings frm = new FrmSettings();
            frm.ShowDialog();

            AnaSayfaGuncelle();
        }

      
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlSideMenu_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}