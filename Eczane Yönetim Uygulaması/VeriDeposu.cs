using System.Collections.Generic;

namespace Eczane_Yönetim_Uygulaması
{
    public static class VeriDeposu
    {
        public static List<Hasta> Hastalar { get; set; } = new List<Hasta>();

        public static List<Recete> Receteler { get; set; } = new List<Recete>();
        public static List<Ilac> Ilaclar { get; set; } = new List<Ilac>();

        public static List<Satis> Satislar { get; set; } = new List<Satis>();

        public static List<Tedarikci> Tedarikciler { get; set; } = new List<Tedarikci>();

        public static List<SatinalmaSiparisi> SatinalmaSiparisleri { get; set; } = new List<SatinalmaSiparisi>();
    }
}