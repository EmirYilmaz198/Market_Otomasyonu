using Magaza.Interfaces;
using Magaza.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Services
{
    public class IndirimServisi : IIndirimUygulanabilir
    {
        public decimal IndirimliTutar(decimal toplam, Kullanici kullanici)
        {
            var oran = kullanici.IndirimOraniGetir(); // virtual -> override
            return toplam - (toplam * oran);
        }
    }
}
