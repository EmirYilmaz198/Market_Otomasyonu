using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Models
{
    public class Admin : Kullanici
    {
        public Admin(string ad, string kadi, string sifre) : base(ad, kadi, sifre) { }

        public override string YetkiDuzeyiGetir() => "ADMIN";

        public override decimal IndirimOraniGetir() => 0.05m; // %5
    }
}
