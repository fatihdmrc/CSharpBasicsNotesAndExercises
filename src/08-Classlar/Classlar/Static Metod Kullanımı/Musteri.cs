using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Metod_Kullanımı
{
    public class Musteri
    {
        /* 
         Static olarak tanımlanmış bir metot sınıf içinde obje üretmeden de kullanılabilir.
         Ama normal method obje üretmeden kullanılamaz.
         */
        
        public static void MusteriSelamla()
        {
            Console.WriteLine("Eğitim platformuna hoş geldiniz");
        }

    }
}
