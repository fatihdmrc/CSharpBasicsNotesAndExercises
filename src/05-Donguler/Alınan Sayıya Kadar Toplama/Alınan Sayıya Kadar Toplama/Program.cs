using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alınan_Sayıya_Kadar_Toplama
{
    internal class Program
    {
        public static int sayi { get; private set; }

        static void Main(string[] args)
        {
            while (true)
            {
                int toplam = 0;
                Console.WriteLine("Bir sayı giriniz:");
                int sayi = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i <= sayi; i++)
                {
                    toplam = toplam + i;

                }
                Console.WriteLine("1 den " + sayi + " sayısına kadar sayıların toplamı " + toplam);
                
            }
        }
    }
}
