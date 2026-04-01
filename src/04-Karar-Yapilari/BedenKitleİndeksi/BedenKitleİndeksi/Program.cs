using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BedenKitleİndeksi
{
    internal class Program
    {
        static void Main(string[] args)
        {
   
                Console.WriteLine("Boyunuzu giriniz (CM): ");
                double boy = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Kilonuzu Giriniz: ");
                double kilo = Convert.ToDouble(Console.ReadLine());
                double bki = kilo / ((boy / 100) * (boy / 100));
                Console.WriteLine("Beden Kitle İndeksiniz: " + bki);

                if (bki <= 18)
                {
                    Console.WriteLine("Zayıf");
                }
                else if (bki > 18 && bki < 25)
                {
                    Console.WriteLine("Normal");
                }
                else if (bki>25)
                {
                    Console.WriteLine("OBEZ");
                }

                Console.ReadLine();
            }
        }
    }

