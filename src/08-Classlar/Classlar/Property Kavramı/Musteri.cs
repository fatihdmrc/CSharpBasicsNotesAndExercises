using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Property__Kavramı
{
    public class Musteri
    {
        // get: değeri okumayı, set: değere atama yapmayı temsil eder.
        private int kilo; // bu bir field dır. (bazı yerlerde değişken olarak da geçebilir.)
                          // Visual Studio'da "prop" kisayolu ile property'nin temel kalibi otomatik olusturulabilir.

        // public int kilo2 { get; set; } ifadesi bir property örneğidir.

     

        public int Kilo // Bu bir property
        {
            get
            {

                return kilo;

            }
            set
            {
                kilo = value; // Kullanıcının property üzerinden gönderdiği değeri value ile yakalayıp kilo field'ına atadık.
                // Kapsülleme ile private bir field'a değerimizi gönderdik ve aldık.
            }
        }

    }
}

