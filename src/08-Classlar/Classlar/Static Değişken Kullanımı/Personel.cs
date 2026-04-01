using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Static_Değişken_Kullanımı
{
    public class Personel
    {
        /* 
         Gene aynı mantık aslında static bir değişken yani field kullanırken
         direk sınıf ismini yazarak kullanabiliriz. Yani bir obje türetmemize gerek yok.
         */
        public string isim;
        public string soyisim;
        public int id;
        public static int maas;

    }
}
