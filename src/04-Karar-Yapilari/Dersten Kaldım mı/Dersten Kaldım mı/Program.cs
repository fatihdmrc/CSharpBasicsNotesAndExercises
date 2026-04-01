using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dersten_Kaldım_mı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Vize notunu giriniz: ");
                int vize = Convert.ToInt32(Console.ReadLine());
                double final = (50 - (vize * 0.4)) * 5 / 3;
                Console.WriteLine("Geçmek için finalden almam gereken not: " + final);
                if ((70 - (vize * 0.4)) * 5 / 3 > 100)
                {
                    Console.WriteLine("Bu dersten ortalaman 70 olamaz");
                    Console.WriteLine("Finalden 100 alırsan " + (60 + (vize * 0.4)) + " ortalaman olur");
                }
                else
                {
                    Console.WriteLine("Ortalamamın 70 üstü olması için " + (70 - (vize * 0.4)) * 5 / 3 + " alman gerekiyor");
                }
                Console.WriteLine("--------------------------");
            }
        }
    }
}
