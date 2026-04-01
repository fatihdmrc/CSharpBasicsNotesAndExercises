using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Oluşturmak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             Class da Obje Oluşturmak:
            Class_ismi referans_ismi = new Class_ismi();
            Bu şekilde obje oluşturulur.
            Objeler oluşturarak o classın içindeki özelliklerimize metotlarımıza erişiriz. 
             */
            Araba araba1 = new Araba(); // araba sınıfından bir obje oluşturduk ve obje araba1
            araba1.kapiSayisi = 4; // objemize özelliklerini tanımlıyoruz
            araba1.arabaRengi = "Kırmızı";
            araba1.arabaModel = "Mercedes";
           
            Console.WriteLine("Arabanın kapı sayısı: " + araba1.kapiSayisi); // araba1 'imizin özelliklerini ekranda yazdırdık
            Console.WriteLine("Arabanın rengi: " + araba1.arabaRengi);
            Console.WriteLine("Arabanın modeli: "+ araba1.arabaModel);

            araba1.MotorCalistir(); // sınıfımızdaki metotları çağırıyoruz
            araba1.KapilariKilitle();

            Console.ReadLine();
        }
    }
}
