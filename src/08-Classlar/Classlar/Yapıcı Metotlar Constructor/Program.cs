using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yapıcı_Metotlar_Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             Classlardan obje oluşturduğum sırada oluşan , geriye dönüş tipi olmayan metottur.
             
             */
            Araba araba0 = new Araba(4,"Mavi","Mercedes"); // Bunu yazdığım anda aslında yapıcı metot çalışıyor. Parametrelerini de gönderiyorum.
            
            Console.WriteLine("Arabanın rengi: " +araba0.arabaRengi);
            Console.WriteLine("Arabanın modeli: "+ araba0.arabaModeli);
            Console.WriteLine("Arabanın kapı sayısı: "+ araba0.kapiSayisi);
            araba0.MotoruCalistir();
            araba0.KapilariKilitle();
            Console.ReadLine();
            /* 
             Bir class'tan nesne oluşturulduğunda önce yapıcı metot çalışır,
             ardından nesne kullanılabilir hale gelir.
             */
        }
    }
}
