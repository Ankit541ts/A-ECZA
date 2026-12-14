using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmPatientHistory : Form
    {
        private Hasta gecmisHastasi;
        

        public FrmPatientHistory()
        {
            InitializeComponent();
        }
        public FrmPatientHistory(Hasta hasta) : this()

        {
            gecmisHastasi = hasta;

            lblHistoryPatientName.Text = "Hasta Adı Soyadı: " + hasta.Ad + " " + hasta.Soyad;

            lblHistoryPatientTC.Text = "T.C. Kimlik No: " + hasta.TCKimlikNo;
        }


        private void pnlMedicineDeliveryHistory_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmPatientHistory_Load(object sender, EventArgs e)
        {
            dgvPrescriptionHistory.Rows.Clear();
            dvgMedicineDeliveryHistory.Rows.Clear();

            if (gecmisHastasi == null)
            {
                return;
            }

            foreach (Recete recete in VeriDeposu.Receteler)
            {
                if (recete.HastaID == gecmisHastasi.HastaID)
                {
                    // Reçete geçmişini doldur
                    dgvPrescriptionHistory.Rows.Add(
                        recete.ReceteID,
                        recete.DoktorAdi,
                        recete.ReceteTarihi.ToShortDateString(),
                        recete.ReceteTuru,
                        recete.ReceteDurumu,
                        ""
                    );

                    // İlaç teslimat geçmişini doldur
                    foreach (ReceteIlac ilac in recete.Ilaclar)
                    {
                        dvgMedicineDeliveryHistory.Rows.Add(
                            ilac.IlacKodu,
                            ilac.IlacAdi,
                            ilac.Miktar,
                            recete.ReceteTarihi.ToShortDateString(),
                            ilac.KullanimSuresi,
                            ilac.TeslimDurumu
                        );

                    }
                }
            }
        }
                    

        private void dvgMedicineDeliveryHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
