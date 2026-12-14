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
    public partial class FrmPatients : Form
    {
        private Hasta secilenHasta;
        private List<Hasta> hastalar => VeriDeposu.Hastalar;
        public FrmPatients()
        {
            InitializeComponent();
        }

        private void FrmPatients_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtPatientTC.Clear();
            txtPatientFirstName.Clear();
            txtPatientLastName.Clear();
            txtPatientPhone.Clear();
            txtPatientAddress.Clear();

            txtPatientSearch.Clear();

            cmbPatientGender.SelectedIndex = -1;

            dtpPatientBirthDate.Value = DateTime.Today;
            dtpPatientRegistrationDate.Value = DateTime.Today;

            dgvPatients.ClearSelection();
            dgvPatients.Rows.Clear();

            foreach (Hasta hasta in hastalar)
            {
                dgvPatients.Rows.Add(
                    hasta.HastaID,
                    hasta.TCKimlikNo,
                    hasta.Ad,
                    hasta.Soyad,
                    hasta.Telefon,
                    hasta.KayitTarihi.ToShortDateString(),
                    hasta.DogumTarihi.ToShortDateString(),
                    hasta.Cinsiyet,
                    hasta.Adres
                );
            }
        }

        private void btnSavePatient_Click(object sender, EventArgs e)
        {
            try
            {
                string tcKimlikNo = txtPatientTC.Text.Trim();

                if (hastalar.Any(h => h.TCKimlikNo == tcKimlikNo))
                {
                    MessageBox.Show("Bu T.C. kimlik numarasıyla kayıtlı bir hasta zaten var.",
                        "A ECZA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
                Hasta yeniHasta = new Hasta();

                yeniHasta.TCKimlikNo = txtPatientTC.Text.Trim();
                yeniHasta.Ad = txtPatientFirstName.Text.Trim();
                yeniHasta.Soyad = txtPatientLastName.Text.Trim();
                yeniHasta.DogumTarihi = dtpPatientBirthDate.Value.Date;
                yeniHasta.Telefon = txtPatientPhone.Text.Trim();
                yeniHasta.Cinsiyet = cmbPatientGender.Text;
                yeniHasta.Adres = txtPatientAddress.Text.Trim();
                yeniHasta.KayitTarihi = dtpPatientRegistrationDate.Value.Date;

                yeniHasta.HastaID = hastalar.Count + 1;

                hastalar.Add(yeniHasta);

                dgvPatients.Rows.Add(
     yeniHasta.HastaID,
     yeniHasta.TCKimlikNo,
     yeniHasta.Ad,
     yeniHasta.Soyad,
     yeniHasta.Telefon,
     yeniHasta.KayitTarihi.ToShortDateString(),
     yeniHasta.DogumTarihi.ToShortDateString(),
     yeniHasta.Cinsiyet,
     yeniHasta.Adres

                );

                lblPatientCount.Text = "Toplam Hasta: " + hastalar.Count;
                txtPatientTC.Clear();
                txtPatientFirstName.Clear();
                txtPatientLastName.Clear();
                txtPatientPhone.Clear();
                txtPatientAddress.Clear();

                cmbPatientGender.SelectedIndex = -1;

                dtpPatientBirthDate.Value = DateTime.Today;
                dtpPatientRegistrationDate.Value = DateTime.Today;

                MessageBox.Show("Hasta başarıyla listeye eklendi.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Hasta Bilgileri Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int hastaID = Convert.ToInt32(
                dgvPatients.Rows[e.RowIndex].Cells["HastaID"].Value
            );

            Hasta secilenHasta = hastalar.FirstOrDefault(h => h.HastaID == hastaID);

            if (secilenHasta == null)
                return;

            txtPatientTC.Text = secilenHasta.TCKimlikNo;
            txtPatientFirstName.Text = secilenHasta.Ad;
            txtPatientLastName.Text = secilenHasta.Soyad;
            dtpPatientBirthDate.Value = secilenHasta.DogumTarihi;
            txtPatientPhone.Text = secilenHasta.Telefon;
            cmbPatientGender.Text = secilenHasta.Cinsiyet;
            txtPatientAddress.Text = secilenHasta.Adres;
            dtpPatientRegistrationDate.Value = secilenHasta.KayitTarihi;

        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            try
            {
                string tcKimlikNo = txtPatientTC.Text.Trim();

                Hasta guncellenecekHasta = hastalar.FirstOrDefault(
                    h => h.TCKimlikNo == tcKimlikNo
                );

                if (guncellenecekHasta == null)
                {
                    MessageBox.Show("Güncellenecek hastayı önce listeden seçmelisiniz.",
                        "A ECZA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                guncellenecekHasta.Ad = txtPatientFirstName.Text.Trim();
                guncellenecekHasta.Soyad = txtPatientLastName.Text.Trim();
                guncellenecekHasta.DogumTarihi = dtpPatientBirthDate.Value.Date;
                guncellenecekHasta.Telefon = txtPatientPhone.Text.Trim();
                guncellenecekHasta.Cinsiyet = cmbPatientGender.Text;
                guncellenecekHasta.Adres = txtPatientAddress.Text.Trim();
                guncellenecekHasta.KayitTarihi = dtpPatientRegistrationDate.Value.Date;

                DataGridViewRow satir = dgvPatients.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r =>
                        Convert.ToInt32(r.Cells["HastaID"].Value) == guncellenecekHasta.HastaID
                    );

                if (satir != null)
                {
                    satir.Cells["TCKimlikNo"].Value = guncellenecekHasta.TCKimlikNo;
                    satir.Cells["Ad"].Value = guncellenecekHasta.Ad;
                    satir.Cells["Soyad"].Value = guncellenecekHasta.Soyad;
                    satir.Cells["Telefon"].Value = guncellenecekHasta.Telefon;
                    satir.Cells["KayitTarihi"].Value = guncellenecekHasta.KayitTarihi.ToShortDateString();
                    satir.Cells["DogumTarihi"].Value = guncellenecekHasta.DogumTarihi.ToShortDateString();
                    satir.Cells["Cinsiyet"].Value = guncellenecekHasta.Cinsiyet;
                    satir.Cells["Adres"].Value = guncellenecekHasta.Adres;
                }

                MessageBox.Show("Hasta bilgileri başarıyla güncellendi.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Güncelleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            string arananKelime = txtPatientSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(arananKelime))
            {
                MessageBox.Show("Lütfen aramak istediğiniz hastanın T.C. kimlik numarasını veya adını girin.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var bulunanHastalar = hastalar.Where(h =>
                h.TCKimlikNo.Contains(arananKelime) ||
                h.Ad.IndexOf(arananKelime, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                h.Soyad.IndexOf(arananKelime, StringComparison.CurrentCultureIgnoreCase) >= 0
            ).ToList();

            dgvPatients.Rows.Clear();

            foreach (Hasta hasta in bulunanHastalar)
            {
                dgvPatients.Rows.Add(
                    hasta.HastaID,
                    hasta.TCKimlikNo,
                    hasta.Ad,
                    hasta.Soyad,
                    hasta.Telefon,
                    hasta.KayitTarihi.ToShortDateString(),
                    hasta.DogumTarihi.ToShortDateString(),
                    hasta.Cinsiyet,
                    hasta.Adres
                );
            }

            if (bulunanHastalar.Count == 0)
            {
                MessageBox.Show("Aradığınız kriterlere uygun hasta bulunamadı.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnClearPatientSearch_Click(object sender, EventArgs e)
        {
            btnClearPatientSearch_Click(sender, e);
        }

        private void btnNewPatient_Click(object sender, EventArgs e)
        {

        }

        private void btnPatientHistory_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Lütfen geçmişini görüntülemek istediğiniz hastayı seçin.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int hastaID = Convert.ToInt32(
                dgvPatients.CurrentRow.Cells["HastaID"].Value
            );

            Hasta secilenHasta = hastalar.FirstOrDefault(h => h.HastaID == hastaID);

            if (secilenHasta == null)
            {
                MessageBox.Show("Hasta kaydı bulunamadı.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            FrmPatientHistory gecmisFormu = new FrmPatientHistory(secilenHasta);
            gecmisFormu.ShowDialog();
        }
    }
    }

