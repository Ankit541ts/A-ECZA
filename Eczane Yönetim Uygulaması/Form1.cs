namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtUsername.Text;
            string sifre = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurunuz.",
                                "Eksik Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                return;
            }

            if (kullaniciAdi == "admin" && sifre == "123456")
            {
                MessageBox.Show("A ECZA sistemine başarıyla giriş yaptınız.",
                                "Giriş Başarılı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                this.Hide();

                FrmMain anaForm = new FrmMain();
                anaForm.ShowDialog();

                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!",
                                "Giriş Başarısız",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
