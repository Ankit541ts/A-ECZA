using System;
using System.Linq;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmNotifications : Form
    {
        public FrmNotifications()
        {
            InitializeComponent();

            btnRefreshNotifications.Click += btnRefreshNotifications_Click;

            BildirimleriGetir();
        }

        private void btnRefreshNotifications_Click(object sender, EventArgs e)
        {
            BildirimleriGetir();
        }

        private void BildirimleriGetir()
        {
            dgvNotifications.Rows.Clear();
            dgvNotifications.Columns.Clear();

            dgvNotifications.Columns.Add("BildirimTuru", "Bildirim Türü");
            dgvNotifications.Columns.Add("IlacKodu", "İlaç Kodu");
            dgvNotifications.Columns.Add("IlacAdi", "İlaç Adı");
            dgvNotifications.Columns.Add("StokMiktari", "Stok Miktarı");
            dgvNotifications.Columns.Add("SonKullanma", "Son Kullanma Tarihi");
            dgvNotifications.Columns.Add("Aciklama", "Açıklama");

            // Kritik stok bildirimleri
            var kritikIlaclar = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi &&
                            x.StokMiktari <= x.MinimumStokSeviyesi)
                .ToList();

            foreach (var ilac in kritikIlaclar)
            {
                dgvNotifications.Rows.Add(
                    "Kritik Stok",
                    ilac.IlacKodu,
                    ilac.IlacAdi,
                    ilac.StokMiktari,
                    ilac.SonKullanmaTarihi.ToShortDateString(),
                    "İlaç minimum stok seviyesine ulaştı."
                );
            }

            // Miadı geçmiş ilaç bildirimleri
            var miadiDolmusIlaclar = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi &&
                            x.SonKullanmaTarihi.Date < DateTime.Today)
                .ToList();

            foreach (var ilac in miadiDolmusIlaclar)
            {
                dgvNotifications.Rows.Add(
                    "Miadı Dolmuş",
                    ilac.IlacKodu,
                    ilac.IlacAdi,
                    ilac.StokMiktari,
                    ilac.SonKullanmaTarihi.ToShortDateString(),
                    "İlacın son kullanma tarihi geçmiş."
                );
            }

            // Yaklaşan miat bildirimleri (30 gün içinde)
            var yaklasanMiatlar = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi &&
                            x.SonKullanmaTarihi.Date >= DateTime.Today &&
                            x.SonKullanmaTarihi.Date <= DateTime.Today.AddDays(30))
                .ToList();

            foreach (var ilac in yaklasanMiatlar)
            {
                dgvNotifications.Rows.Add(
                    "Yaklaşan Miat",
                    ilac.IlacKodu,
                    ilac.IlacAdi,
                    ilac.StokMiktari,
                    ilac.SonKullanmaTarihi.ToShortDateString(),
                    "İlacın miadı 30 gün içinde dolacak."
                );
            }

            // Bildirim sayısı
            lblNotificationCount.Text =
                "Toplam Bildirim: " + dgvNotifications.Rows.Count;

            // Grid görünümü
            dgvNotifications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvNotifications.ReadOnly = true;
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToDeleteRows = false;
            dgvNotifications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }
    }
}