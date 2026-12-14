using System;

namespace Eczane_Yönetim_Uygulaması
{
    public class Ilac
    {
        public int IlacID { get; set; }

        public string IlacKodu { get; set; }

        public string IlacAdi { get; set; }

        public string Barkod { get; set; }

        public string Kategori { get; set; }

        public decimal SatisFiyati { get; set; }

        public int StokMiktari { get; set; }

        public DateTime SonKullanmaTarihi { get; set; }

        public int MinimumStokSeviyesi { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}