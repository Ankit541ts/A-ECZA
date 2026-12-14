using System;

namespace Eczane_Yönetim_Uygulaması
{
    public class SatinalmaSiparisi
    {
        public int SiparisID { get; set; }

        public int TedarikciID { get; set; }

        public string TedarikciAdi { get; set; }

        public int IlacID { get; set; }

        public string IlacAdi { get; set; }

        public int SiparisMiktari { get; set; }

        public DateTime SiparisTarihi { get; set; }

        public DateTime BeklenenTeslimTarihi { get; set; }

        public string SiparisDurumu { get; set; }
    }
}