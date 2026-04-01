using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Erişim_Belirleyicileri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // public -- private -- protected -- internal
            Musteri musteri1= new Musteri();
            musteri1.isim = "Fatih";
            musteri1.soyisim = "Demirci";
            musteri1.maasDegeri = 250000;
            musteri1.cinsiyet = "Erkek";
            // musteri1.yas = 21; Bu şekilde tanımlanamaz çünkü private erişim belirleyicisine sahip bir field veya metod sadece sınıf üzerinden erişilebilir.
        }
    }
}
