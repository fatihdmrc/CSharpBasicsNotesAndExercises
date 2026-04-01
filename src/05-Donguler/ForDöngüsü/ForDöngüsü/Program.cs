using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForDöngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
               döngüler tekrar eden işlemleri çalıştırmak için kullanılır.
                for döngüsünün yapısı şu şekildedir

                for(döngüdegiskeni; döngüşartı; döngü_değişkeninin_kaç_artacağı ) {
                        Buraya döngüdeyken çalışacak kodlar yazılır
                        }

            Örneğin:
                for (int i=1; i<10; i=i+1) {
                
            Console.WriteLine("Merhaba");
                
                }
            Bu kodun çalışma yapısını anlayalım;
            1-Öncelikle döngü değişkeni başlangıç değerini alır. Ve döngü şartını kontrol eder.
            2-Eğer döngü şartını sağlıyorsa süslü parantezlerin içerisindeki kod çalışır.
            3- Süslü parantezlerin içindeki kod çalıştıktan sonra döngü değişkeni yazılan kurala göre artırılır..
            4- Döngü değişkenin değeri şarta göre kontrol edilir eğer şart sağlıyor ise tekrar süslü parantezler içerisindeki
            kod çalışır ve döngü değişkeni yazılan kurala göre artırılır.

            Ve döngü bu şekilde devam eder.
           
                       
             */
            Console.WriteLine("1 den 10'a kadar olan  sayılar :");


            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);

            }


            Console.ReadLine();
        }
    }
}
