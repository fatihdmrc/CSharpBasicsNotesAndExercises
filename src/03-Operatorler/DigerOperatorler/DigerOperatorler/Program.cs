using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigerOperatorler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             "==" Eşit  operatörü
             "!=" Eşit değil operatörü
             */
            int sayi1 = 15;
            int sayi2 = 15;
            bool kontrolet1 = sayi1 == sayi2; //sayi1 sayi2 ile eşitse kontrolet1 değişkeninin değeri 1 olur yani True olur
            Console.WriteLine("Kontrol Et 1 "+kontrolet1);
            int sayi3 = 36;
            int sayi4 = 45;
            bool kontrolet2 = sayi3 == sayi4; // sayi3 sayi4 e eşit olmadığı için kontrolet2 değişkeninin değeri 0 olur
            Console.WriteLine("Kontrol et 2 " +kontrolet2);
            bool kontrolet3 = sayi1 != sayi2;
            /* 
             sayi1 sayi2 ye eşit değil dedim. Ancak sayı1 ile sayı2 birbirine eşit. 
             O yüzden kontrol et 3 değişkeninin değeri False olur
             */
            Console.WriteLine("Kontrol Et 3 " + kontrolet3);
            bool kontrolet4 = sayi3 != sayi4; // sayi3 ile sayi 4 birbirine eşit değil dedim bu doğru o yüzden True olacak kontrol et 4.
            Console.WriteLine("Kontrol et 4 "+kontrolet4);

            /* 
             Büyüktür operatörü ">"
             Büyük eşit operatörü ">="
             Küçüktür operatörü "<"
             Küçük eşit operatörü "<="
             */




        }
    }
}
