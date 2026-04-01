using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Erişim_Belirleyicileri
{
    public class Musteri
    {
        /* 
         Erişim belirleyicisi private olanlara sadece bu class üzerinden erişebilirsin.
         private dış dünyaya kapalı demek.
         public ise halka açık yani her yerden erişilebilir.

         */
        public Musteri() // yapıcı metot
        {
            Console.WriteLine("Müşteri sınıfının yapıcı metodu çalıştı.");
        }
        public string isim;
        public string soyisim;
        public int maasDegeri;
        public string cinsiyet;
        private int yas;

        public void MusteriBilgileriGoster()
        {
            Console.WriteLine("İSMİ: " +isim);
            Console.WriteLine("SOYİSMİ: " + soyisim);
            Console.WriteLine("CİNSİYET: " + cinsiyet);
            Console.WriteLine("MAAŞ: " + maasDegeri);
            Console.WriteLine("YAŞ: " + yas);
        }
        private void İsimSoyisimYazdır(string _musteriisim, string _musterisoyisim) // private olduğu için sadece sınıf içerisinden erişilebilir.
        {
            Console.WriteLine("Müşterinin İsmi ve Soyismi : "+ _musteriisim+" "+_musterisoyisim  );
        }

    }
}
