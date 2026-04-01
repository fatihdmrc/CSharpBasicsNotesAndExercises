using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yapıcı_Metotlar_Constructor
{
    public class Araba
    {
       
        public int kapiSayisi;
        public string arabaRengi;
        public string arabaModeli;
        // Yapıcı metot class ile aynı isimde olmalıdır.
        public Araba(int _kapisayisi, string _arabarengi, string _arabamodeli) // Burası yapıcı metoddur. Normalde metotlarda geriye döndüreceği değer tipi yazılır ancak yapıcı metotta geriye dönüş tipi yoktur.
        {
            /* 
             Yapıcı metoda parametre aldırarak nesne özelliklerini tanımlayabiliriz.
             */
            Console.WriteLine("Araba sınıfının yapıcı metodu çalıştı.");
            kapiSayisi = _kapisayisi;
            arabaRengi = _arabarengi;
            arabaModeli = _arabamodeli;
        }
        public void MotoruCalistir()
        {
            Console.WriteLine("Motor Çalıştı");
        }
        public void KapilariKilitle()
        {
            Console.WriteLine("Kapılar kilitlendi");
        }
    }
}
