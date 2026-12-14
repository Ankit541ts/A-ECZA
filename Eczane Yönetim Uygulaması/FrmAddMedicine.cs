using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmAddMedicine : Form
    {
        public ReceteIlac EklenenIlac { get; private set; }
        public FrmAddMedicine()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelMedicine_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineCode.Text) ||
        string.IsNullOrWhiteSpace(txtMedicineName.Text) ||
        string.IsNullOrWhiteSpace(txtMedicineUsage.Text) ||
        string.IsNullOrWhiteSpace(txtMedicineDuration.Text))
            {
                MessageBox.Show("Lütfen tüm ilaç bilgilerini doldurunuz.");
                return;
            }

            int miktar;

            if (!int.TryParse(txtMedicineQuantity.Text, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Miktar pozitif bir tam sayı olmalıdır.");
                return;
            }

            EklenenIlac = new ReceteIlac
            {
                IlacKodu = txtMedicineCode.Text.Trim(),
                IlacAdi = txtMedicineName.Text.Trim(),
                Miktar = miktar,
                KullanimTalimatı = txtMedicineUsage.Text.Trim(),
                KullanimSuresi = txtMedicineDuration.Text.Trim(),
                TeslimDurumu = "Bekliyor"
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
