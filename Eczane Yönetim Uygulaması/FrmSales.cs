using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmSales : Form
    {
        private List<SatisKalemi> sepet = new List<SatisKalemi>();
        public FrmSales()
        {
            InitializeComponent();
        }

        private void FrmSales_Load(object sender, EventArgs e)
        {

        }
        private void SepetiGuncelle()
        {
            dgvSalesCart.Rows.Clear();

            decimal genelToplam = 0;

            foreach (SatisKalemi urun in sepet)
            {
                dgvSalesCart.Rows.Add(
                    urun.IlacKodu,
                    urun.IlacAdi,
                    urun.BirimFiyat.ToString("N2"),
                    urun.Miktar,
                    urun.Toplam.ToString("N2"),
                    urun.IlacID
                );

                genelToplam += urun.Toplam;
            }

            lblSalesTotal.Text = "Genel Toplam: " + genelToplam.ToString("N2") + " TL";
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            string aranan = txtSalesMedicineSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                MessageBox.Show("Lütfen ilaç adı, kodu veya barkodu giriniz.");
                return;
            }

            Ilac ilac = VeriDeposu.Ilaclar.FirstOrDefault(x =>
                x.AktifMi &&
                (
                    x.IlacAdi.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.IlacKodu.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Barkod.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0
                )
            );

            if (ilac == null)
            {
                MessageBox.Show("Aradığınız ilaç bulunamadı.");
                return;
            }

            int miktar = (int)nudSalesQuantity.Value;

            SatisKalemi mevcutUrun = sepet.FirstOrDefault(x => x.IlacID == ilac.IlacID);

            int sepettekiMiktar = mevcutUrun == null ? 0 : mevcutUrun.Miktar;

            if (sepettekiMiktar + miktar > ilac.StokMiktari)
            {
                MessageBox.Show("Yetersiz stok! Mevcut stok: " + ilac.StokMiktari);
                return;
            }

            if (mevcutUrun == null)
            {
                SatisKalemi yeniUrun = new SatisKalemi();

                yeniUrun.IlacID = ilac.IlacID;
                yeniUrun.IlacKodu = ilac.IlacKodu;
                yeniUrun.IlacAdi = ilac.IlacAdi;
                yeniUrun.BirimFiyat = ilac.SatisFiyati;
                yeniUrun.Miktar = miktar;
                yeniUrun.Toplam = yeniUrun.BirimFiyat * miktar;

                sepet.Add(yeniUrun);
            }
            else
            {
                mevcutUrun.Miktar += miktar;
                mevcutUrun.Toplam = mevcutUrun.BirimFiyat * mevcutUrun.Miktar;
            }

            SepetiGuncelle();

            txtSalesMedicineSearch.Clear();
            nudSalesQuantity.Value = 1;

            MessageBox.Show("İlaç sepete eklendi.");
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvSalesCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sepetten çıkarmak istediğiniz ürünü seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvSalesCart.SelectedRows[0].Cells["colSalesMedicineID"].Value
            );

            SatisKalemi urun = sepet.FirstOrDefault(x => x.IlacID == ilacID);

            if (urun != null)
            {
                sepet.Remove(urun);
                SepetiGuncelle();

                MessageBox.Show("Ürün sepetten çıkarıldı.");
            }
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (sepet.Count == 0)
            {
                MessageBox.Show("Sepetinizde ürün bulunmuyor.");
                return;
            }

            if (cmbSalesPaymentType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ödeme türünü seçiniz.");
                return;
            }

            // Satış öncesinde stokları tekrar kontrol et
            foreach (SatisKalemi urun in sepet)
            {
                Ilac ilac = VeriDeposu.Ilaclar.FirstOrDefault(x => x.IlacID == urun.IlacID);

                if (ilac == null || !ilac.AktifMi || ilac.StokMiktari < urun.Miktar)
                {
                    MessageBox.Show(
                        urun.IlacAdi + " için yeterli stok bulunmuyor. Satış gerçekleştirilemedi."
                    );
                    return;
                }
            }

            // Satış kaydını oluştur
            Satis yeniSatis = new Satis();

            yeniSatis.SatisID = VeriDeposu.Satislar.Count + 1;
            yeniSatis.SatisTarihi = DateTime.Now;
            yeniSatis.OdemeTuru = cmbSalesPaymentType.Text;
            yeniSatis.ToplamTutar = sepet.Sum(x => x.Toplam);

            yeniSatis.Urunler = new List<SatisKalemi>(
                sepet.Select(x => new SatisKalemi
                {
                    IlacID = x.IlacID,
                    IlacKodu = x.IlacKodu,
                    IlacAdi = x.IlacAdi,
                    BirimFiyat = x.BirimFiyat,
                    Miktar = x.Miktar,
                    Toplam = x.Toplam
                })
            );

            // Stokları düş
            foreach (SatisKalemi urun in sepet)
            {
                Ilac ilac = VeriDeposu.Ilaclar.First(x => x.IlacID == urun.IlacID);
                ilac.StokMiktari -= urun.Miktar;
            }

            // Satışı kaydet
            VeriDeposu.Satislar.Add(yeniSatis);

            decimal toplam = yeniSatis.ToplamTutar;

            // Sepeti temizle
            sepet.Clear();
            SepetiGuncelle();

            cmbSalesPaymentType.SelectedIndex = -1;

            MessageBox.Show(
                "Satış başarıyla tamamlandı!\n\n" +
                "Satış No: " + yeniSatis.SatisID + "\n" +
                "Ödeme Türü: " + yeniSatis.OdemeTuru + "\n" +
                "Toplam Tutar: " + toplam.ToString("N2") + " TL",
                "A ECZA - Satış Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
