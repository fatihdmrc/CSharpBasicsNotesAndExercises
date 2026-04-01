using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Yapıcı_Metot_Kullanımı
{
    public class BilisimPersoneli
    {
        private string isim { get; set; }
        private string soyisim { get; set; }
        private int id { get; set; }

        private static int maas { get; set; }

        public BilisimPersoneli(string _isim , string _soyisim, int _id) // Bu normal yapıcı metodum burda fieldları atadım
        {
            isim= _isim;
            soyisim= _soyisim;
            id= _id;
        }
        static BilisimPersoneli() // Bu static yapıcı metod. Sadece bir sefer çalışır
            // static yapıcı metod erişim belirleyicisi almaz public private gibi
            // static yapıcı metod sınıfa ait tüm yapıcılardan önce çalışır yani normal yapıcı metoddan da önce çalışır
            // Bir sınıf sadece bir static yapıcı metod içerebilir
           
        {
            maas = 25000;      
        }
        public void BilgileriGoster()
        {
            Console.WriteLine("Personelin İsmi: " + isim);
            Console.WriteLine("Personelin Soyismi: " + soyisim);
            Console.WriteLine("Personel id: " + id);
            Console.WriteLine("Personelin maaşı: "+ maas);

        }

    }
}
