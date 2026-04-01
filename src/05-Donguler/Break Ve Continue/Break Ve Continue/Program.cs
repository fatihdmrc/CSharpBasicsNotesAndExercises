using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Break_Ve_Continue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             Break Ve Continue nedir?

            break direk döngüyü kırar ve döngüden çıkar
            ama continue döngüyü bir sefer kırar 
             
             */
            Console.WriteLine("1 den 10 kadar olan sayıları ekrana yazdır ama 7 de break işlemi olsun: ");
            for (int i = 1; i <= 10; i++)
            {
                if (i == 7)
                {
                    break;
                }
                Console.WriteLine(i);
            }
            
            /* 
             i değeri 7 ye eşit olunca break işlemi gerçekleşir. Ve döngüden tamamen çıkar.
            Sonraki sayıları bu yüzden yazdırmaz
             */

            Console.WriteLine("1 den 10 a kadar olan sayılardan 7 hariç ekranda yazdır: ");
            for (int a = 1; a <= 10; a++)
            {
                if (a==7)
                {
                    continue;
                }
                Console.WriteLine(a);
            }
            // a 7 ye eşit olunca continue işlemi yapılır ve döngüyü bir seferlik kırar bu yüzden 7 hariç 1 den 10 a kadar olan sayılar ekranda yazdırılır.
            Console.ReadLine();
        }
    }
}
