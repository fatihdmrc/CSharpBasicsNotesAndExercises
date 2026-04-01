using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mantıklsal_Operatörler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // "&&" ve operatörü
            // Tüm değerler true olduğu sürece sonucu true verir mantıktaki ve ile aynı.
            int sayi1 = 15;
            int sayi2 = 15;
            int sayi3 = 40;
            bool kontrolet = sayi1 == sayi2 && sayi3 > sayi1; 
            /* sayi1 sayi2 ye eşit o yüzden TRUE
               sayi3 sayi1 den büyük o yüzden TRUE
            True ve True nun sonucu True dur o yüzden kontrol et değişkeninin değeri True olacak
             */
            Console.WriteLine("Kontrol Et "+kontrolet);

            bool kontrolet2 = sayi1 == sayi2 && sayi1 > sayi3;
            /* 
             sayi1 sayi2 ye eşit o yüzden True
            sayi1 sayi3'ten büyük değil o yüzden False
            True ve False işleminin sonucu False dir o yüzden kontrolet2 değişkeninin değeri False olacak
             */
            Console.WriteLine("Kontrol Et 2 "+kontrolet2);

            // veya operatörü "||" AltGr + Z
            // veya operatöründe herhangi biri True ise sonuç True olur
            bool kontrolet3 = sayi1 == sayi2 || sayi1 > sayi3;
            Console.WriteLine("Kontrol et 3 "+kontrolet3);

            // değil operatörü "!"
            // varolan değeri zıttına çevirir
            bool kontroet4 = sayi1 != sayi2;
            Console.WriteLine("Kontrol et 4 "+!kontroet4);




        }
    }
}
