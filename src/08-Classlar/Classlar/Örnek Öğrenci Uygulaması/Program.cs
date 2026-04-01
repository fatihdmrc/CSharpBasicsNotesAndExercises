using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Örnek_Öğrenci_Uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ogrenci ogrenci1 = new Ogrenci(0001, "Ogrenci Adi", "Ogrenci Soyadi", 80, 85, 100, "Örnek Üniversite");
            while (true)
            {
                Console.WriteLine("1- Öğrenci Bilgilerini göster");
                Console.WriteLine("2- Öğrenci ortalamasını göster");
                Console.WriteLine("3- Öğrencinin okulunu öğren");
                Console.WriteLine("4- Çıkış yap");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Lütfen bir seçim yapınız:");
                Console.WriteLine("--------------------------------------");
                byte secim = Convert.ToByte(Console.ReadLine());
                if (secim == 1)
                {
                    ogrenci1.BilgileriYazdır();
                    Console.ReadKey();
                }
                else if (secim == 2)
                {
                    double ortalama = ogrenci1.OrtalamaBul();
                    Console.WriteLine("Öğrencinin ortalaması: " + ortalama);
                    Console.WriteLine("--------------------------------------");
                    Console.ReadKey();
                }
                else if (secim == 3)
                {
                    ogrenci1.OkulİsmiYazdır();
                    Console.ReadKey();
                }
                else if (secim == 4)
                {
                    Console.WriteLine("Sistemden çıkış yapılıyor");
                    break;
                }
            }
        }
    }
}
