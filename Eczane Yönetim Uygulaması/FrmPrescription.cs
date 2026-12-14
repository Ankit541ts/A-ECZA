using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmPrescription : Form
    {
        private Hasta? secilenHasta;
        private Recete aktifRecete;

        public FrmPrescription()
        {
            InitializeComponent();
        }

        private void dgvPrescriptionMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPrescriptionSearch_Click(object sender, EventArgs e)
        {
            string aranan = txtPrescriptionSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                MessageBox.Show("Lütfen hasta T.C. kimlik numarası veya adını giriniz.");
                return;
            }

            secilenHasta = null;

            foreach (Hasta hasta in VeriDeposu.Hastalar)
            {
                if (hasta.TCKimlikNo == aranan ||
                    (hasta.Ad + " " + hasta.Soyad).IndexOf(
                        aranan,
                        StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    secilenHasta = hasta;
                    break;
                }
            }

            if (secilenHasta == null)
            {
                MessageBox.Show("Aradığınız hasta bulunamadı.");
                return;
            }

            lblPrescriptionPatientTC.Text =
                "T.C. Kimlik No: " + secilenHasta.TCKimlikNo;

            lblPrescriptionPatientName.Text =
                "Hasta Adı Soyadı: " + secilenHasta.Ad + " " + secilenHasta.Soyad;

            lblPrescriptionPatientPhone.Text =
                "Telefon: " + secilenHasta.Telefon;

            MessageBox.Show("Hasta başarıyla bulundu.");
        }

        private void btnSavePrescription_Click(object sender, EventArgs e)
        {
            if (secilenHasta == null)
            {
                MessageBox.Show("Önce bir hasta aramalısınız.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
            {
                MessageBox.Show("Doktor adı boş bırakılamaz.");
                return;
            }

            if (cmbPrescriptionType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen reçete türünü seçiniz.");
                return;
            }

            Recete yeniRecete = new Recete();

            yeniRecete.ReceteID = VeriDeposu.Receteler.Count + 1;
            yeniRecete.HastaID = secilenHasta.HastaID;
            yeniRecete.DoktorAdi = txtDoctorName.Text.Trim();
            yeniRecete.ReceteTarihi = dtpPrescriptionDate.Value;
            yeniRecete.ReceteTuru = cmbPrescriptionType.Text;
            yeniRecete.ReceteDurumu = "Hazırlanıyor";

            VeriDeposu.Receteler.Add(yeniRecete);
            aktifRecete = yeniRecete;

            MessageBox.Show(
                "Reçete başarıyla kaydedildi.\nReçete No: " + yeniRecete.ReceteID,
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            if (aktifRecete == null)
            {
                MessageBox.Show("Önce reçeteyi kaydetmelisiniz.");
                return;
            }

            FrmAddMedicine frm = new FrmAddMedicine();

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                ReceteIlac yeniIlac = frm.EklenenIlac;

                if (yeniIlac != null)
                {
                    aktifRecete.Ilaclar.Add(yeniIlac);

                    dgvPrescriptionMedicines.Rows.Add(
                        yeniIlac.IlacKodu,
                        yeniIlac.IlacAdi,
                        yeniIlac.Miktar,
                        yeniIlac.KullanimTalimatı,
                        yeniIlac.KullanimSuresi,
                        yeniIlac.TeslimDurumu
                    );

                    MessageBox.Show("İlaç reçeteye başarıyla eklendi.");
                }
            }
        }

        private void btnDeliverPrescription_Click(object sender, EventArgs e)
        {
            if (aktifRecete == null)
            {
                MessageBox.Show("Önce bir reçete oluşturmalısınız.");
                return;
            }

            if (dgvPrescriptionMedicines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen teslim edilecek ilacı seçiniz.");
                return;
            }

            int secilenSatir = dgvPrescriptionMedicines.SelectedRows[0].Index;

            ReceteIlac ilac = aktifRecete.Ilaclar[secilenSatir];

            if (ilac.TeslimDurumu == "Teslim Edildi")
            {
                MessageBox.Show("Bu ilaç zaten teslim edilmiş.");
                return;
            }

            ilac.TeslimDurumu = "Teslim Edildi";

            dgvPrescriptionMedicines.Rows[secilenSatir].Cells["colMedicineDeliveryStatus"].Value =
                "Teslim Edildi";

            bool tumIlaclarTeslimEdildi = true;

            foreach (ReceteIlac receteIlac in aktifRecete.Ilaclar)
            {
                if (receteIlac.TeslimDurumu != "Teslim Edildi")
                {
                    tumIlaclarTeslimEdildi = false;
                    break;
                }
            }

            aktifRecete.ReceteDurumu = tumIlaclarTeslimEdildi
                ? "Tamamlandı"
                : "Kısmi Teslim Edildi";

            MessageBox.Show("İlaç teslim işlemi başarıyla kaydedildi.");
        }
        private void btnPatientHistory_Click(object sender, EventArgs e)
        {
            if (secilenHasta == null)
            {
                MessageBox.Show("Önce bir hasta aramalısınız.");
                return;
            }

            FrmPatientHistory frm = new FrmPatientHistory(secilenHasta);

            frm.ShowDialog(this);
        }

        private void FrmPrescription_Load(object sender, EventArgs e)
        {

        }
    }
}

