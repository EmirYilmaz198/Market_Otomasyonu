using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Models
{
    public class Satis
    {
        public DateTime Tarih { get; set; } = DateTime.Now;
        public List<SepetKalemi> Kalemler { get; set; } = new List<SepetKalemi>();

        public decimal Toplam => Kalemler.Sum(k => k.AraToplam);
    }
}
