using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Kapsülleme:
            Aslında private bir field'a yani özelliğe erişmek için kullanıyoruz diyebiliriz.
            Kapsülleme iki şekilde yapılabilir.
            Getter ve setter ile yapılabilir.
            property ile yapılabilir. 
            Biz şuan getter ve setter ile yapacağız.

            set: atamak demektir göndermek demektir
            get: değer almak için kullanılır
             */

            // Aslında temel mantık metotlar ile değişkene değer bas ve sonra değişkeni çek gibi bir işlem yapıyoruz.
            Ogrenci ogrenci1= new Ogrenci();
            ogrenci1.setİsim("Fatih");
            Console.WriteLine("Öğrencinin İsmi: "+ogrenci1.getİsim());
            Console.ReadKey();
        }
    }
}
