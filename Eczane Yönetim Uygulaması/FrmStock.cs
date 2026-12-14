using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmStock : Form
    {
        public FrmStock()
        {
            InitializeComponent();
        }

        private void lblExpiredMedicineTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnAddStockMedicine_Click(object sender, EventArgs e)
        {
            FrmStockMedicine frm = new FrmStockMedicine();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                StokListesiniGuncelle();
            }
        }

        private void StokListesiniGuncelle()
        {
            dgvStock.Rows.Clear();

            List<Ilac> filtreliIlaclar = new List<Ilac>(VeriDeposu.Ilaclar);

            // Pasif ilaçları listeden çıkar
            filtreliIlaclar.RemoveAll(ilac => !ilac.AktifMi);

            // Arama işlemi
            string aranan = txtStockSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(aranan))
            {
                filtreliIlaclar.RemoveAll(ilac =>
                    !ilac.IlacAdi.Contains(aranan) &&
                    !ilac.IlacKodu.Contains(aranan) &&
                    !ilac.Barkod.Contains(aranan)
                );
            }

            // Filtreleme ve sıralama
            switch (cmbStockFilter.SelectedIndex)
            {
                case 1:
                    filtreliIlaclar.Sort((a, b) =>
                        a.StokMiktari.CompareTo(b.StokMiktari));
                    break;

                case 2:
                    filtreliIlaclar.Sort((a, b) =>
                        b.StokMiktari.CompareTo(a.StokMiktari));
                    break;

                case 3:
                    filtreliIlaclar.Sort((a, b) =>
                        a.SonKullanmaTarihi.CompareTo(b.SonKullanmaTarihi));
                    break;

                case 4:
                    filtreliIlaclar.Sort((a, b) =>
                        b.SonKullanmaTarihi.CompareTo(a.SonKullanmaTarihi));
                    break;

                case 5:
                    filtreliIlaclar.Sort((a, b) =>
                        string.Compare(a.IlacAdi, b.IlacAdi,
                        StringComparison.CurrentCultureIgnoreCase));
                    break;

                case 6:
                    filtreliIlaclar.RemoveAll(ilac =>
                        ilac.StokMiktari > ilac.MinimumStokSeviyesi);
                    break;

                case 7:
                    filtreliIlaclar.RemoveAll(ilac =>
                        ilac.SonKullanmaTarihi.Date >= DateTime.Today);
                    break;
            }

            // Tabloya ilaçları aktar
            foreach (Ilac ilac in filtreliIlaclar)
            {
                dgvStock.Rows.Add(
                    ilac.IlacID,
                    ilac.IlacKodu,
                    ilac.IlacAdi,
                    ilac.Barkod,
                    ilac.Kategori,
                    ilac.SatisFiyati.ToString("N2") + " TL",
                    ilac.StokMiktari,
                    ilac.SonKullanmaTarihi.ToShortDateString(),
                    ilac.MinimumStokSeviyesi
                );
            }

            // Özet kartları
            int toplamIlac = 0;
            int toplamStok = 0;
            int kritikStok = 0;
            int miadiDolmus = 0;

            foreach (Ilac ilac in VeriDeposu.Ilaclar)
            {
                if (!ilac.AktifMi)
                {
                    continue;
                }

                toplamIlac++;
                toplamStok += ilac.StokMiktari;

                if (ilac.StokMiktari <= ilac.MinimumStokSeviyesi)
                {
                    kritikStok++;
                }

                if (ilac.SonKullanmaTarihi.Date < DateTime.Today)
                {
                    miadiDolmus++;
                }
            }

            lblTotalMedicineValue.Text = toplamIlac.ToString();
            lblTotalStockQuantityValue.Text = toplamStok.ToString();
            lblCriticalStockValue.Text = kritikStok.ToString();
            lblExpiredMedicineValue.Text = miadiDolmus.ToString();
        }

        private void pnlStockMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmStock_Load(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        private void txtStockSearch_TextChanged(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        private void cmbStockFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        private void btnEditStockMedicine_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            Ilac secilenIlac = VeriDeposu.Ilaclar.Find(x => x.IlacID == ilacID);

            if (secilenIlac == null)
            {
                MessageBox.Show("İlaç bulunamadı.");
                return;
            }

            FrmStockMedicine frm = new FrmStockMedicine(secilenIlac);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                StokListesiniGuncelle();
            }
        }

        private void btnDeleteStockMedicine_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            Ilac silinecekIlac = VeriDeposu.Ilaclar.Find(x => x.IlacID == ilacID);

            if (silinecekIlac == null)
            {
                MessageBox.Show("İlaç bulunamadı.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili ilacı silmek istediğinize emin misiniz?",
                "A ECZA - İlaç Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                VeriDeposu.Ilaclar.Remove(silinecekIlac);

                StokListesiniGuncelle();

                MessageBox.Show("İlaç başarıyla silindi.");
            }
        }

        private void btnStockEntry_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen stok girişi yapılacak ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            Ilac secilenIlac = VeriDeposu.Ilaclar.Find(x => x.IlacID == ilacID);

            if (secilenIlac == null)
            {
                MessageBox.Show("İlaç bulunamadı.");
                return;
            }

            string giris = Microsoft.VisualBasic.Interaction.InputBox(
                "Eklenecek stok miktarını giriniz:",
                "A ECZA - Stok Girişi",
                "1"
            );

            int miktar;

            if (!int.TryParse(giris, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir stok miktarı giriniz.");
                return;
            }

            secilenIlac.StokMiktari += miktar;

            StokListesiniGuncelle();

            MessageBox.Show("Stok girişi başarıyla tamamlandı.");
        }

        private void btnDeactivateMedicine_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen pasife alınacak ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            Ilac secilenIlac = VeriDeposu.Ilaclar.Find(x => x.IlacID == ilacID);

            if (secilenIlac == null)
            {
                MessageBox.Show("İlaç bulunamadı.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili ilacı pasife almak istediğinize emin misiniz?",
                "A ECZA - İlacı Pasife Al",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                secilenIlac.AktifMi = false;

                StokListesiniGuncelle();

                MessageBox.Show("İlaç başarıyla pasife alındı.");
            }
        }
    }
}