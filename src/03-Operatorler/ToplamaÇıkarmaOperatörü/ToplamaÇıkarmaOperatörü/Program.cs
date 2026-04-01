using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToplamaÇıkarmaOperatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Toplama operatörü "+"
            // Çıkarma operatörü "-"
            int sayi1 = 17;
            int sayi2 =19;
            int sayi3 = 35;
            int sonuc = (sayi1 + sayi2) - sayi3;
            Console.WriteLine(sonuc);
            Console.ReadLine();
        }
    }
}
