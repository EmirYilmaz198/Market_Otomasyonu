using Magaza.Interfaces;
using Magaza.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Services
{
    public class GirisServisi : IGirisYapabilir
    {
        private readonly List<Kullanici> _kullanicilar;

        public GirisServisi(List<Kullanici> kullanicilar)
        {
            _kullanicilar = kullanicilar;
        }

        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            return _kullanicilar.FirstOrDefault(k =>
                k.KullaniciAdi == kullaniciAdi && k.SifreKontrol(sifre));
        }
    }
}
