using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LongVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /* 
             9,223,372,036,854,775,808 to 9,223,372,036,854,775,807 arasında değer tutabilir.
             Yani 18-19 basamağa kadar olan sayıları tutabilir.
             Ram bellekte 8 byte yer kaplar.
             */

            long birinci = 188795;
            Console.WriteLine(birinci);
            long mindeger = long.MinValue;
            long maksdeger = long.MaxValue;
            Console.WriteLine(mindeger);
            Console.WriteLine(maksdeger);
        }
    }
}
