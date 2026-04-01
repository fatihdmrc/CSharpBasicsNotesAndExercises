using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TürDönüşümleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // eşitliğin her iki tarafı da aynı veri tipinde olmalı
            /* Önemli bir nokta
             
            eğer biz a değişkenine 500 deseydik ve byte a dönüştürseydik
            değer 255 e dönüşecekti çünkü byte veri tipi en fazla 255 tutabilir.

             */
            int a = 5;
            byte b = (byte)a; // a değişkenini byte'a çevirdim ve b diye yeni bir değişkene atadım
            Console.WriteLine(b); // b yi ekranda yazdırdım ekranda 5 yazmalı
            Console.WriteLine(b.GetType()); // b.GetType() diyerek b nin veri tipini ekranda yazdıracağım

            string sayi1 = "1";
            string sayi2 = "2";
            Console.WriteLine(sayi1 + sayi2); // ekranda 12 değerini gösterecek çünkü string değerler toplanmaz + operatörü ile yan yana yazılır
            // bu değerleri toplamak için int veri tipine dönüştürebiliriz
            // bunun için Convert.ToInt32() kullanacağız veya int.Parse()
            int dsayi1 =Convert.ToInt32(sayi1);
            int dsayi2 = Convert.ToInt32(sayi2);
            Console.WriteLine(dsayi2+ dsayi1); // şimdi int veri tipine dönüştürdüğüm için toplama işlemini yapacak ve ekranda 3 yazacak

            /* 
             int veri tipinden stringe dönüşüm
             degiskenadi.ToString()
             */
            int sayi3 = 10; 
            int sayi4 = 20;
            //Console.WriteLine(sayi3.ToString() + sayi4.ToString());
            string dsayi3 = sayi3.ToString();
            string dsayi4 = sayi4.ToString();
            Console.WriteLine(dsayi3+dsayi4); // string değerler olduğu için ekranda 1020 yazacak

            double sayi5 = 6.45;
            int dsayi5 = Convert.ToInt32(sayi5);
            Console.WriteLine(dsayi5); // ekranda 6 yazar çünkü int tam sayıları tutar virgüllü kısmı tutmaz bu yüzden o kısmı atıyor
            Console.WriteLine(dsayi5.GetType()); 


            //Console.ReadLine() ile alınan değerler string veri tipindedir


            Console.ReadLine();


        }
    }
}
