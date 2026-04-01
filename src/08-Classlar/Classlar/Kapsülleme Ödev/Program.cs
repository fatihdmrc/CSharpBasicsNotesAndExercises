using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsülleme_Ödeb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Musteri m1 = new Musteri();
                Console.WriteLine("Lütfen TC giriniz: ");
                string musteritc = Console.ReadLine();
                m1.TC = musteritc;
                Console.WriteLine(m1.TC);
                Console.WriteLine("---------------------------");
            }




        }
    }
}
