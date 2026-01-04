using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Models
{
    public abstract class Kullanici
    {
        private string _ad;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad boş olamaz!");
                _ad = value.Trim();
            }
        }

        public string KullaniciAdi { get; protected set; }

        // Kapsülleme: dışarıdan okunmaz
        private string Sifre { get; set; }

        protected Kullanici(string ad, string kullaniciAdi, string sifre)
        {
            Ad = ad;
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
        }

        public bool SifreKontrol(string sifre) => Sifre == sifre;

        // Abstract fonksiyon
        public abstract string YetkiDuzeyiGetir();

        // Virtual fonksiyon
        public virtual decimal IndirimOraniGetir() => 0m;
    }
}
