using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmSettings : Form
    {
        
        private static string EczaneAdi = "";
        private static string EczaciAdi = "";
        private static string Telefon = "";
        private static string Eposta = "";
        private static string Adres = "";
        private static string KullaniciAdi = "";
        private static string KullaniciGorevi = "";
        private static string LogoYolu = "";

        public FrmSettings()
        {
            InitializeComponent();

            AyarlariYukle();
        }

       
        private void AyarlariYukle()
        {
            txtPharmacyName.Text = EczaneAdi;
            txtPharmacistName.Text = EczaciAdi;
            txtPharmacyPhone.Text = Telefon;
            txtPharmacyEmail.Text = Eposta;
            txtPharmacyAddress.Text = Adres;
            txtUserName.Text = KullaniciAdi;
            txtUserRole.Text = KullaniciGorevi;

            if (!string.IsNullOrEmpty(LogoYolu) && File.Exists(LogoYolu))
            {
                picPharmacyLogo.Image = Image.FromFile(LogoYolu);
            }
        }

       
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            EczaneAdi = txtPharmacyName.Text.Trim();
            EczaciAdi = txtPharmacistName.Text.Trim();
            Telefon = txtPharmacyPhone.Text.Trim();
            Eposta = txtPharmacyEmail.Text.Trim();
            Adres = txtPharmacyAddress.Text.Trim();
            KullaniciAdi = txtUserName.Text.Trim();
            KullaniciGorevi = txtUserRole.Text.Trim();

            MessageBox.Show(
                "Eczane ve kullanıcı bilgileri başarıyla kaydedildi.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

      
        private void btnSelectLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();

            dosyaSec.Title = "Eczane Logosu Seç";
            dosyaSec.Filter =
                "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                LogoYolu = dosyaSec.FileName;

                if (picPharmacyLogo.Image != null)
                {
                    picPharmacyLogo.Image.Dispose();
                }

                picPharmacyLogo.Image = Image.FromFile(LogoYolu);
            }
        }
    }
}