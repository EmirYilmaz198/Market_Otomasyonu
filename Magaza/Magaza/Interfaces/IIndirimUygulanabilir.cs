using Magaza.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magaza.Interfaces
{
    public interface IIndirimUygulanabilir
    {
        decimal IndirimliTutar(decimal toplam, Kullanici kullanici);
    }
}
