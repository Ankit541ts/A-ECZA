using System;
using System.Linq;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmDailyClosing : Form
    {
        // Günlük kasa bilgileri
        private static bool GunAcikMi = false;
        private static decimal AcilisKasasi = 0;
        private static DateTime AcilisTarihi;

        public FrmDailyClosing()
        {
            InitializeComponent();

            btnOpenDay.Click += btnOpenDay_Click;
            btnCloseDay.Click += btnCloseDay_Click;

            EkraniGuncelle();
        }

        // Gün açılışı
        private void btnOpenDay_Click(object sender, EventArgs e)
        {
            if (GunAcikMi)
            {
                MessageBox.Show(
                    "Bugün için kasa zaten açık.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            AcilisKasasi = nudOpeningCash.Value;
            AcilisTarihi = DateTime.Today;
            GunAcikMi = true;

            EkraniGuncelle();

            MessageBox.Show(
                "Gün açılışı başarıyla yapıldı.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Gün kapanışı
        private void btnCloseDay_Click(object sender, EventArgs e)
        {
            if (!GunAcikMi)
            {
                MessageBox.Show(
                    "Önce gün açılışı yapmalısınız.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Günü kapatmak istediğinize emin misiniz?",
                "Gün Kapanışı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap != DialogResult.Yes)
                return;

            decimal nakitSatis = NakitSatislariniGetir();
            decimal kartSatis = KartSatislariniGetir();
            decimal toplamSatis = nakitSatis + kartSatis;

            decimal kasaToplami = AcilisKasasi + nakitSatis;

            MessageBox.Show(
                "GÜN KAPANIŞ RAPORU\n\n" +
                "Tarih: " + DateTime.Today.ToShortDateString() + "\n" +
                "Açılış Kasası: " + AcilisKasasi.ToString("N2") + " TL\n" +
                "Nakit Satış: " + nakitSatis.ToString("N2") + " TL\n" +
                "Kart Satış: " + kartSatis.ToString("N2") + " TL\n" +
                "Toplam Satış: " + toplamSatis.ToString("N2") + " TL\n" +
                "Beklenen Nakit Kasa: " + kasaToplami.ToString("N2") + " TL\n" +
                "İşlem Sayısı: " + GunlukSatislariGetir().Count,
                "A ECZA - Gün Sonu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            GunAcikMi = false;

            EkraniGuncelle();
        }

        // Günlük satışları getir
        private System.Collections.Generic.List<Satis> GunlukSatislariGetir()
        {
            return VeriDeposu.Satislar
                .Where(x => x.SatisTarihi.Date == DateTime.Today)
                .ToList();
        }

        // Nakit satışları hesapla
        private decimal NakitSatislariniGetir()
        {
            return GunlukSatislariGetir()
                .Where(x => x.OdemeTuru == "Nakit")
                .Sum(x => x.ToplamTutar);
        }

        // Kart satışlarını hesapla
        private decimal KartSatislariniGetir()
        {
            return GunlukSatislariGetir()
                .Where(x => x.OdemeTuru == "Kart")
                .Sum(x => x.ToplamTutar);
        }

        // Ekrandaki bilgileri güncelle
        private void EkraniGuncelle()
        {
            decimal nakitSatis = NakitSatislariniGetir();
            decimal kartSatis = KartSatislariniGetir();
            decimal toplamSatis = nakitSatis + kartSatis;

            lblTotalSales.Text =
                "Toplam Satış: " + toplamSatis.ToString("N2") + " TL";

            lblCashSales.Text =
                "Nakit Satış: " + nakitSatis.ToString("N2") + " TL";

            lblCardSales.Text =
                "Kart Satış: " + kartSatis.ToString("N2") + " TL";

            lblTransactionCount.Text =
                "İşlem Sayısı: " + GunlukSatislariGetir().Count;

            lblCashStatus.Text = GunAcikMi
                ? "Kasa Durumu: Açık"
                : "Kasa Durumu: Kapalı";

            lblOpeningDate.Text = GunAcikMi
                ? "İşlem Tarihi: " + AcilisTarihi.ToShortDateString()
                : "İşlem Tarihi: -";

            nudOpeningCash.Enabled = !GunAcikMi;
            btnOpenDay.Enabled = !GunAcikMi;
            btnCloseDay.Enabled = GunAcikMi;
        }
    }
}