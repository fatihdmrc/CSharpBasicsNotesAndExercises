using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Property__Kavramı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Property, bir alani kontrollu sekilde okumayi ve yazmayi saglayan yapidir.
            Musteri musteri1= new Musteri();
            musteri1.Kilo = 80; // Property'ye değer gönderirsek set blogu çalışır.
            // Property'yi normal şekilde okursak get blogu çalışır.
            Console.WriteLine(musteri1.Kilo);
            Console.ReadKey();
        }
    }
}
