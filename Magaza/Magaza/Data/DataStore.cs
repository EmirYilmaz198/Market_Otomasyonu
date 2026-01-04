using Magaza.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Data
{
    public static class DataStore
    {
        public static List<Urun> Urunler { get; } = new List<Urun>();
        public static List<Satis> Satislar { get; } = new List<Satis>();
        public static List<Kullanici> Kullanicilar { get; } = new List<Kullanici>();

        static DataStore()
        {
            // Kullanıcılar
            Kullanicilar.Add(new Admin("Emir", "admin", "1234"));
            Kullanicilar.Add(new Kasiyer("Kasiyer1", "kasa", "1234"));

            // Ürünler
            Urunler.Add(new Urun { Id = 1, Ad = "Su", Fiyat = 10, Stok = 50 });
            Urunler.Add(new Urun { Id = 2, Ad = "Çikolata", Fiyat = 25, Stok = 30 });
            Urunler.Add(new Urun { Id = 3, Ad = "Ekmek", Fiyat = 8, Stok = 100 });
        }
    }
}
