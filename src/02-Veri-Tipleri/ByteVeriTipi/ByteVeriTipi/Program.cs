using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByteVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Byte veri tipi 0 ile 255 değerleri ve arasındaki değerleri tutabilir.
            byte birinci = 5;
            byte ikinci = 15;
            byte mindeger = byte.MinValue; // byte veri tipinin minimum değerini mindeger değişkeninin içine attı.
            byte maxdeger = byte.MaxValue; // byte veri tipinin max değerini maxdeger değişkenin içine attı.
            Console.WriteLine(birinci);
            Console.WriteLine(ikinci);
            Console.WriteLine(mindeger);
            Console.WriteLine(maxdeger);
            Console.ReadLine();
        }
    }
}
