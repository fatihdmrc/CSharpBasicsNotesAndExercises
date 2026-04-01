using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sayı_Dizinin_İçinde_Var_Mı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)

            {
                int[] sayilar = { 10, 10, 20, 30, 20, 30, 40, 50, 40, 50, 70, 55, 65, 70, 55, 65, 5, 20, 35, 65, 5, 20, 35, 65, 80 };
                Console.WriteLine("Lütfen bir sayı giriniz:");
                int sayi = Convert.ToInt32(Console.ReadLine());
                int adet = 0;
                for (int i = 0; i < sayilar.Length; i++)
                {
                    if (sayilar[i] == sayi)
                    {
                        adet++;

                    }
                }
                if (adet == 0)
                {
                    Console.WriteLine("Girdiğiniz sayıdan dizide hiç yok");
                    
                }
                else
                {
                    Console.WriteLine(sayi + " sayısından dizide " + adet + " adet var");
                    
                }
                
            }
        }
    }
}
