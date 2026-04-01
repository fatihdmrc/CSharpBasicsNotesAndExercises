using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Değişken_Kullanımı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personel personel1= new Personel();
            personel1.id = 01;
            personel1.isim = "Fatih";
            personel1.soyisim = "Demirci";
            Personel.maas = 8500; // static bir değişken yani field veya property olduğu için sınıf ismini yazarak eriştik obje üzerinden değil.

            Console.WriteLine("Personel İd: "+personel1.id);
            Console.WriteLine("Personel isim: " + personel1.isim);
            Console.WriteLine("Personel Soyisim: " + personel1.soyisim);
            Console.WriteLine("Personel maaş: "+Personel.maas);
            Console.ReadKey();
        }
    }
}
