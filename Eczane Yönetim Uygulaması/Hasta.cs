using System;

namespace Eczane_Yönetim_Uygulaması
{
    
    public class Hasta
    {
        // Hastaya ait özellikler
        public int HastaID { get; set; }

        private string _tcKimlikNo;

        public string TCKimlikNo
        {
            get { return _tcKimlikNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) ||
                    value.Length != 11 ||
                    !long.TryParse(value, out _))
                {
                    throw new ArgumentException("T.C. Kimlik numarası 11 rakamdan oluşmalıdır.");
                }

                _tcKimlikNo = value;
            }
        }

        private string _ad;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Hasta adı boş bırakılamaz.");
                }

                _ad = value;
            }
        }

        private string _soyad;

        public string Soyad
        {
            get { return _soyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Hasta soyadı boş bırakılamaz.");
                }

                _soyad = value;
            }
        }

        private DateTime _dogumTarihi;

        public DateTime DogumTarihi
        {
            get { return _dogumTarihi; }
            set
            {
                if (value > DateTime.Today)
                {
                    throw new ArgumentException("Doğum tarihi gelecekte bir tarih olamaz.");
                }

                _dogumTarihi = value;
            }
        }

        private string _telefon;

        public string Telefon
        {
            get { return _telefon; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length > 15)
                {
                    throw new ArgumentException("Telefon numarası en fazla 15 karakter olabilir.");
                }

                _telefon = value;
            }
        }

        private string _cinsiyet;

        public string Cinsiyet
        {
            get { return _cinsiyet; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Cinsiyet seçimi yapılmalıdır.");
                }

                _cinsiyet = value;
            }
        }

        private string _adres;

        public string Adres
        {
            get { return _adres; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Hasta adresi boş bırakılamaz.");
                }

                _adres = value;
            }
        }

        private DateTime _kayitTarihi;

        public DateTime KayitTarihi
        {
            get { return _kayitTarihi; }
            set
            {
                if (value > DateTime.Today)
                {
                    throw new ArgumentException("Kayıt tarihi gelecekte bir tarih olamaz.");
                }

                _kayitTarihi = value;
            }
        }
    }
}