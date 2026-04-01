using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class Ogrenci
    {
        private string isim;

        public void setİsim(string _isim )
        {
            isim = _isim;
        }
        public string getİsim()
        {
            return isim;
        }
    }
}
