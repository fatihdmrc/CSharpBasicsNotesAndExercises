using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShortVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //short veri tipi -32768 ile 32767 dahil ve arasındaki değerleri tutabilir.
            short mindeger = short.MinValue;
            short maxdeger = short.MaxValue;
            Console.WriteLine(mindeger);
            Console.WriteLine(maxdeger);
        }
    }
}
