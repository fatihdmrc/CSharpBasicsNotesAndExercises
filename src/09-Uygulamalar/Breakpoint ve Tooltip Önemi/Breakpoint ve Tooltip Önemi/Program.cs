using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Breakpoint_ve_Tooltip_Önemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // yazmış olduğumuz kodlar nasıl derleniyor bunu izleten bir araç : breakpoint
            // tooltip kodu yazarken oluşan bilgi kutucuğu
            int a = 15;
            int b = 30;
            int c = 25;
            int sonuc = a + b + c;
            Console.WriteLine(sonuc);
            Console.ReadLine();

        }
    }
}
