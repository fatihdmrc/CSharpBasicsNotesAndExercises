using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koleksiyon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ArrayList koleksiyon_ismi = new ArrayList(); Şeklinde tanımlanır
            // ArrayList bir sınıftır
            ArrayList koleksiyon = new ArrayList();
            koleksiyon.Add("Kullanici1"); //Add metodu ile koleksiyona değer ekledik
            koleksiyon.Add("Kullanici2");
            koleksiyon.Add("Kullanici3");
            //koleksiyon.Remove("Kullanici3"); // "Kullanici3" değerini koleksiyondan kaldırdık yani çıkardık

            koleksiyon.Insert(1, "Kullanici4"); // Araya terim eklemek için kullanırız. Dizinin 1. indexli terimini Kullanici4 yapar, sonraki terimlerin sırası 1 artar.
            //koleksiyon dizisinin 1.indexine "Kullanici4" değerini ekledik.

            int dizielemansayisi= koleksiyon.Count;
            // koleksiyon.count diyerek koleksiyonumuzun eleman sayısını aldık ve bir değişkene attık
            //koleksiyon.Clear() bu method ile dizinin içindeki tüm elemanları sileriz


            bool kontrol = koleksiyon.Contains("Kullanici2"); // Contains metodu dizinin içinde o değer var mı diye bakar ve buna göre true veya false değer döndürür.

            int kullaniciIndex = koleksiyon.IndexOf("Kullanici2"); // "Kullanici2" değeri dizinin kaçıncı indexinde, bunu bulup bir değişkene atıyoruz.


            foreach (string a in koleksiyon) // koleksiyonun elemanlarını foreach döngüsü ile yazdırıyoruz
            {
                Console.WriteLine(a);
            }
            Console.WriteLine("Koleksiyonun eleman sayısı: " + dizielemansayisi );
            Console.WriteLine("Kullanici2 değeri var mı: " + kontrol);
            Console.WriteLine("Kullanici2 değeri kaçıncı sırada: " + (kullaniciIndex + 1) + ". sırada");
            Console.WriteLine("Kullanici2 değeri dizinin kaçıncı indexinde: " + kullaniciIndex);
            Console.WriteLine("---------------------------------------------");
            koleksiyon.Reverse();
            /* 
             Diziyi ters çevirdi. Yani sırası Kullanici1, Kullanici4, Kullanici2, Kullanici3 iken
             Kullanici3, Kullanici2, Kullanici4, Kullanici1 şeklinde oldu.
             */
            Console.WriteLine("Dizinin ters çevrilmiş hali: ");
            foreach (string b in koleksiyon) // Dizinin ters çevrilmiş halini yazdırdım
            {
                Console.WriteLine(b);
            }
            Console.WriteLine("------------------------------------");
            ArrayList sayilar = new ArrayList();
            sayilar.Add(5);
            sayilar.Add(2500);
            sayilar.Add(1100);
            sayilar.Add(1000);
            sayilar.Add(3);

            foreach (int b in sayilar)// Sayılar koleksiyonunu ekranda yazdırıyorum 
            {
                Console.WriteLine(b);
            }
            sayilar.Sort(); // sayilar koleksiyonunu sıraladım
            Console.WriteLine("---------------------------");
            Console.WriteLine("Sayılar dizisinin küçükten büyüğe sıralanmış hali");
            foreach (int b in sayilar)// Sayılar koleksiyonunu ekranda yazdırıyorum 
            {
                Console.WriteLine(b);
            }
            Console.ReadKey();
        }
    }
}
