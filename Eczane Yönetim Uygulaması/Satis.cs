using System;
using System.Collections.Generic;

namespace Eczane_Yönetim_Uygulaması
{
    public class Satis
    {
        public int SatisID { get; set; }
        public DateTime SatisTarihi { get; set; }
        public string OdemeTuru { get; set; }
        public decimal ToplamTutar { get; set; }

        public List<SatisKalemi> Urunler { get; set; } = new List<SatisKalemi>();
    }

    public class SatisKalemi
    {
        public int IlacID { get; set; }
        public string IlacKodu { get; set; }
        public string IlacAdi { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Miktar { get; set; }
        public decimal Toplam { get; set; }
    }
}