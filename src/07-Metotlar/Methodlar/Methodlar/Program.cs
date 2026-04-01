using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methodlar
{
    internal class Program
    {
        //Metot buraya yazılır
        //return den sonra yazılan kodlar çalışmaz.Return metodu bitiren anahtar kelimedir.

        static int ToplamaYap(int sayi1, int sayi2)
        {
            int toplamasonuc=sayi1+ sayi2;
            return toplamasonuc;
        }
        

        static void Main(string[] args)
        {
            int donendeger= ToplamaYap(200,25);
            if(donendeger>200)
            {
                Console.WriteLine(donendeger+" 200 den büyüktür");
            }
            Console.ReadLine();
            


            /* 
            aynı kodu tekrar yazmamak için kullandığımız kod parçaları.
            Method gerektiği yerde çağrılır ve kullanılır.
            Metotlar , Main metodunun dışına yazılır. 
            Parametresiz geriye değer döndürmeyen Metot tanımlama:
            
            static void SelamVer()
            {
                Console.WriteLine("Selamlar");
                Console.ReadLine();
            }

            static?

            void: geriye değer döndürmeyen demek 
            int yazarsam int tipinde değer döndürür, string yazarsam string tipinde değer döndürür.

            SelamVer = Metodun ismi

            Metot Çağırmak:
            Metot çağırırken Main metodu içinde çağıracağız.
            SelamVer();


            Parametreli geriye değer döndürmeyen metot tanımlamak:
            static void toplamaYap(int sayi1, int sayi2)
            {
                Console.WriteLine("Bu sayıların toplamı: "+(sayi1+sayi2));
            
            }

            Bu methodu çağırmak:
            toplamaYap(10,15);

            Parametreli Geriye Değer Döndüren Metot tanımlama:
            int tipinde değer döndürür. Aldığı parametreler sayi1 ve sayi2 
            static int ToplamaYap(int sayi1,int sayi2) 
            {
                int sonuc = sayi1 +sayi;
                return sonuc;
            
            }

            return demek o değeri yani değişkeni al ve Metodun çağırıldığı yere götür , koy demek.
            Parametreli ve geriye değer döndüren metodu çağırmak:
            
            int donendeger= ToplamaYap(15,17); // 32 değerini buraya return getirdi ve donendeger değişkenine attık.
            Console.WriteLine(donendeger);

             */


        }
    }
}
