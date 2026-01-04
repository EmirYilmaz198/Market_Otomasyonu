using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Models
{
    public class Urun
    {
        public int Id { get; set; }

        private string _ad = "";
        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Ürün adı boş olamaz!");
                _ad = value.Trim();
            }
        }

        private decimal _fiyat;
        public decimal Fiyat
        {
            get => _fiyat;
            set
            {
                if (value < 0) throw new ArgumentException("Fiyat negatif olamaz!");
                _fiyat = value;
            }
        }

        private int _stok;
        public int Stok
        {
            get => _stok;
            set
            {
                if (value < 0) throw new ArgumentException("Stok negatif olamaz!");
                _stok = value;
            }
        }

        public override string ToString() => $"{Ad} - {Fiyat:C} (Stok: {Stok})";
    }
}
