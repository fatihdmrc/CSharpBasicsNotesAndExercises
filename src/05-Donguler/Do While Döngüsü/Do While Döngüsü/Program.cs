using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Do_While_Döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             do while döngüsünün yapısı şu şekildedir:

            do 
            {
            
            
            }while (şart)

            İlk başta do nun süslü parantezindeki kodlar çalışır. Sonra şarta bakar eğer şart sağlıyorsa
            tekrar do nun süslü parantezin içindeki kodları çalıştırır. Şart sağladığı durumda hep bu şekilde devam eder.
            Şart sağlamadığı zaman döngüden çıkar.

            While döngüsünden farkı do while döngüsü her halükarda şart sağlamasa dahi 1 sefer çalışır.
             
             */

            Console.WriteLine("1 den 10'a kadar olan sayıları ekrana yazdırınız: ");
            int i = 1;
            do
            {
                Console.WriteLine(i);
                i++;

            } while (i <= 10);
            Console.WriteLine("1 den 100 dahil sayıların toplamını ekrana yazdırınız:");
            int sayi = 1;
            int toplam = 0;
            do
            {
                toplam = toplam + sayi;
                sayi++;

            } while (sayi <= 100);
            Console.WriteLine("Toplam: " + toplam);


            Console.ReadLine();




        }
    }
}
