using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İntVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int veri tipi -2.147.483.648 ile 2.147.483.647 dahil ve arasındaki değerleri tutabilir. 9 basamak rahat tutar diyebiliriz.
            // 4 byte yer kaplar ram bellekte
            int sayi1 = 255544589;
            Console.WriteLine(sayi1);
            int mindeger = int.MinValue;
            int maxdeger = int.MaxValue;
            Console.WriteLine(mindeger);
            Console.WriteLine(maxdeger);
        }
    }
}
