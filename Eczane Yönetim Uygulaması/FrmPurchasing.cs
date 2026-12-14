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
    public partial class FrmPurchasing : Form
    {
        public FrmPurchasing()
        {
            InitializeComponent();
        }

        
        private void FrmPurchasing_Load(object sender, EventArgs e)
        {
            TedarikciListesiniGuncelle();
            IlacListesiniGuncelle();
            SiparisListesiniGuncelle();
        }

        
        private void TedarikciListesiniGuncelle()
        {
            cmbOrderSupplier.DataSource = null;

            cmbOrderSupplier.DataSource = VeriDeposu.Tedarikciler.ToList();

            cmbOrderSupplier.DisplayMember = "TedarikciAdi";
            cmbOrderSupplier.ValueMember = "TedarikciID";

            cmbOrderSupplier.SelectedIndex = -1;
        }

        
        private void IlacListesiniGuncelle()
        {
            cmbOrderMedicine.DataSource = null;

            cmbOrderMedicine.DataSource = VeriDeposu.Ilaclar
                .Where(x => x.AktifMi)
                .ToList();

            cmbOrderMedicine.DisplayMember = "IlacAdi";
            cmbOrderMedicine.ValueMember = "IlacID";

            cmbOrderMedicine.SelectedIndex = -1;
        }

        
        private void SiparisListesiniGuncelle()
        {
            dgvPurchasingOrders.Rows.Clear();

            foreach (SatinalmaSiparisi siparis in VeriDeposu.SatinalmaSiparisleri)
            {
                dgvPurchasingOrders.Rows.Add(
                    siparis.SiparisID,
                    siparis.TedarikciAdi,
                    siparis.IlacAdi,
                    siparis.SiparisMiktari,
                    siparis.SiparisTarihi.ToShortDateString(),
                    siparis.BeklenenTeslimTarihi.ToShortDateString(),
                    siparis.SiparisDurumu
                );
            }
        }

        
        private void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text) ||
                string.IsNullOrWhiteSpace(txtSupplierPhone.Text) ||
                string.IsNullOrWhiteSpace(txtSupplierAddress.Text))
            {
                MessageBox.Show("Lütfen tüm tedarikçi bilgilerini doldurunuz.");
                return;
            }

            Tedarikci yeniTedarikci = new Tedarikci();

            yeniTedarikci.TedarikciID = VeriDeposu.Tedarikciler.Count + 1;
            yeniTedarikci.TedarikciAdi = txtSupplierName.Text.Trim();
            yeniTedarikci.Telefon = txtSupplierPhone.Text.Trim();
            yeniTedarikci.Adres = txtSupplierAddress.Text.Trim();

            VeriDeposu.Tedarikciler.Add(yeniTedarikci);

            TedarikciListesiniGuncelle();

            MessageBox.Show(
                "Tedarikçi başarıyla kaydedildi.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            txtSupplierName.Clear();
            txtSupplierPhone.Clear();
            txtSupplierAddress.Clear();
        }

        
        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbOrderSupplier.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir tedarikçi seçiniz.");
                return;
            }

            if (cmbOrderMedicine.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen sipariş edilecek ilacı seçiniz.");
                return;
            }

            Tedarikci tedarikci = cmbOrderSupplier.SelectedItem as Tedarikci;

            Ilac ilac = cmbOrderMedicine.SelectedItem as Ilac;

            if (tedarikci == null || ilac == null)
            {
                MessageBox.Show("Tedarikçi veya ilaç seçimi geçersiz.");
                return;
            }

            SatinalmaSiparisi yeniSiparis = new SatinalmaSiparisi();

            yeniSiparis.SiparisID = VeriDeposu.SatinalmaSiparisleri.Count + 1;
            yeniSiparis.TedarikciID = tedarikci.TedarikciID;
            yeniSiparis.TedarikciAdi = tedarikci.TedarikciAdi;
            yeniSiparis.IlacID = ilac.IlacID;
            yeniSiparis.IlacAdi = ilac.IlacAdi;
            yeniSiparis.SiparisMiktari = (int)nudOrderQuantity.Value;
            yeniSiparis.SiparisTarihi = DateTime.Now;
            yeniSiparis.BeklenenTeslimTarihi = dtpExpectedDelivery.Value;
            yeniSiparis.SiparisDurumu = "Beklemede";

            VeriDeposu.SatinalmaSiparisleri.Add(yeniSiparis);

            SiparisListesiniGuncelle();

            MessageBox.Show(
                "Satın alma siparişi başarıyla oluşturuldu.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        
        private void btnReceiveOrder_Click(object sender, EventArgs e)
        {
            if (dgvPurchasingOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen teslim alınacak siparişi seçiniz.");
                return;
            }

            int siparisID = Convert.ToInt32(
                dgvPurchasingOrders.SelectedRows[0].Cells["colOrderID"].Value
            );

            SatinalmaSiparisi siparis = VeriDeposu.SatinalmaSiparisleri
                .FirstOrDefault(x => x.SiparisID == siparisID);

            if (siparis == null)
            {
                MessageBox.Show("Sipariş bulunamadı.");
                return;
            }

            if (siparis.SiparisDurumu == "Teslim Alındı")
            {
                MessageBox.Show("Bu sipariş daha önce teslim alınmış.");
                return;
            }

            Ilac ilac = VeriDeposu.Ilaclar
                .FirstOrDefault(x => x.IlacID == siparis.IlacID);

            if (ilac == null)
            {
                MessageBox.Show("Sipariş edilen ilaç stok kayıtlarında bulunamadı.");
                return;
            }

            
            ilac.StokMiktari += siparis.SiparisMiktari;

            
            siparis.SiparisDurumu = "Teslim Alındı";

            
            dgvPurchasingOrders.SelectedRows[0]
                .Cells["colOrderStatus"].Value = "Teslim Alındı";

            MessageBox.Show(
                siparis.IlacAdi + " için " +
                siparis.SiparisMiktari +
                " adet stok girişi yapıldı.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}