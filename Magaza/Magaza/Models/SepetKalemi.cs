using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Models
{
    public class SepetKalemi
    {
        public Urun Urun { get; set; } = null;
        public int Adet { get; set; }

        public decimal AraToplam => Urun.Fiyat * Adet;

        public override string ToString() => $"{Urun.Ad} x{Adet} = {AraToplam:C}";
    }
}
