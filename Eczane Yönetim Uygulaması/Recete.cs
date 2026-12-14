using System;
using System.Collections.Generic;

namespace Eczane_Yönetim_Uygulaması
{
    public class Recete
    {
        public int ReceteID { get; set; }

        public int HastaID { get; set; }

        public string DoktorAdi { get; set; }

        public DateTime ReceteTarihi { get; set; }

        public string ReceteTuru { get; set; }

        public string ReceteDurumu { get; set; }

        public List<ReceteIlac> Ilaclar { get; set; }

        public Recete()
        {
            Ilaclar = new List<ReceteIlac>();
            ReceteDurumu = "Hazırlanıyor";
        }
    }
}