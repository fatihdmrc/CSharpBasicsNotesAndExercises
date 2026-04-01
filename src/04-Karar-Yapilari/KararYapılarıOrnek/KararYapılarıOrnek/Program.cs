using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KararYapılarıOrnek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("3 adet not giriniz:");
            int not1 = Convert.ToInt32(Console.ReadLine());
            int not2 = Convert.ToInt32(Console.ReadLine());
            int not3 = Convert.ToInt32(Console.ReadLine());
            int ortalama = (not1 + not2 + not3) / 3;
            Console.WriteLine("Ortalamanız: "+ortalama);
            if (ortalama >= 80 && ortalama <= 100)
            {
                Console.WriteLine("Harf notunuz A+");
            }
            else if (ortalama >= 60 && ortalama <= 80) 
            {
                Console.WriteLine("Harf notunuz A");

            }
            else if (ortalama>=40 && ortalama<=60)
            {
                Console.WriteLine("Harf notunuz B");
            
            }
            else
            {
                Console.WriteLine("Harf notunuz F");
            }
            Console.ReadLine();

        }
    }
}
