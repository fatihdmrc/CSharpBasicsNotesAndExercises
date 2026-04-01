using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ek_Operatörler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // +=
            // -=
            // *=
            // /=

            int a = 5;
            // a=a+4 ile a+=4 bu ifadeler birbiri ile aynı yani değişkene 4 ekleyecek
            a += 4;
            Console.WriteLine("a nın son değeri: " + a);
            int b = 16;
            b -= 10;
            Console.WriteLine("b nin değeri: "+b);
            int c = 12;
            c *= 2;
            Console.WriteLine("c nin değeri: " + c);
            int d = 32;
            d /= 4;
            Console.WriteLine("d nin değeri:" + d);


             
        }
    }
}
