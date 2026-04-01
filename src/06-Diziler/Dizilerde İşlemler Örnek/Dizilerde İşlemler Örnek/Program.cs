using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dizilerde_İşlemler_Örnek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int[] sayilar = new int[10];
                int teksayilar = 0;
                int ciftsayilar = 0;
                int tektoplam = 0;
                int cifttoplam = 0;
                for (int i = 0; i < sayilar.Length; i++)
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine((i + 1) + " . sayıyı giriniz:");
                    int sayi = Convert.ToInt32(Console.ReadLine());
                    sayilar[i] = sayi;

                }
                for (int i = 0; i < sayilar.Length; i++)
                {
                    if (sayilar[i] % 2 == 0)
                    {
                        ciftsayilar++;
                        cifttoplam = sayilar[i] + cifttoplam;
                    }
                    else if (sayilar[i] % 2 == 1)
                    {
                        teksayilar++;
                        tektoplam = sayilar[i] + tektoplam;
                    }

                }
                Console.WriteLine("Tek sayılar " + teksayilar + " adet");
                Console.WriteLine("Çift sayılar " + ciftsayilar + " adet");
                Console.WriteLine("Tek sayıların toplamı: " + tektoplam);
                Console.WriteLine("Çift sayıların toplamı: " + cifttoplam);
                if (cifttoplam > tektoplam)
                {
                    Console.WriteLine("Çift sayıların toplamı daha büyüktür");
                }
                else if (tektoplam > cifttoplam)
                {
                    Console.WriteLine("Tek sayıların toplamı daha büyüktür");
                }
                else
                {
                    Console.WriteLine("Tek sayıların toplamı ile çift sayıların toplamı eşittir");
                }

            }
        }
    }
}
