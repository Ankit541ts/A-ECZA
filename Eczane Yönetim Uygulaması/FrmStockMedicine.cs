using System;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmStockMedicine : Form
    {
        private Ilac duzenlenenIlac = null;

        // Yeni ilaç eklemek için
        public FrmStockMedicine()
        {
            InitializeComponent();
        }

        // Mevcut ilacı düzenlemek için
        public FrmStockMedicine(Ilac ilac)
        {
            InitializeComponent();

            duzenlenenIlac = ilac;

            txtMedicineCode.Text = ilac.IlacKodu;
            txtMedicineName.Text = ilac.IlacAdi;
            txtMedicineBarcode.Text = ilac.Barkod;
            cmbMedicineCategory.SelectedItem = ilac.Kategori;
            txtMedicinePrice.Text = ilac.SatisFiyati.ToString();
            txtMedicineStockQuantity.Text = ilac.StokMiktari.ToString();
            dtpMedicineExpiryDate.Value = ilac.SonKullanmaTarihi;

            btnSaveStockMedicine.Text = "Değişiklikleri Kaydet";
            this.Text = "A ECZA - İlaç Düzenle";
        }

        private void FrmStockMedicine_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveStockMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineCode.Text) ||
                string.IsNullOrWhiteSpace(txtMedicineName.Text) ||
                string.IsNullOrWhiteSpace(txtMedicineBarcode.Text) ||
                cmbMedicineCategory.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtMedicinePrice.Text) ||
                string.IsNullOrWhiteSpace(txtMedicineStockQuantity.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            decimal fiyat;

            if (!decimal.TryParse(txtMedicinePrice.Text, out fiyat) || fiyat <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir satış fiyatı giriniz.");
                return;
            }

            int stokMiktari;

            if (!int.TryParse(txtMedicineStockQuantity.Text, out stokMiktari) ||
                stokMiktari < 0)
            {
                MessageBox.Show("Lütfen geçerli bir stok miktarı giriniz.");
                return;
            }

            if (duzenlenenIlac == null)
            {
                Ilac yeniIlac = new Ilac();

                yeniIlac.IlacID = VeriDeposu.Ilaclar.Count + 1;
                yeniIlac.MinimumStokSeviyesi = 5;

                VeriDeposu.Ilaclar.Add(yeniIlac);

                duzenlenenIlac = yeniIlac;
            }

            duzenlenenIlac.IlacKodu = txtMedicineCode.Text.Trim();
            duzenlenenIlac.IlacAdi = txtMedicineName.Text.Trim();
            duzenlenenIlac.Barkod = txtMedicineBarcode.Text.Trim();
            duzenlenenIlac.Kategori = cmbMedicineCategory.Text;
            duzenlenenIlac.SatisFiyati = fiyat;
            duzenlenenIlac.StokMiktari = stokMiktari;
            duzenlenenIlac.SonKullanmaTarihi = dtpMedicineExpiryDate.Value;

            MessageBox.Show(
                "İlaç bilgileri başarıyla kaydedildi.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelStockMedicin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}