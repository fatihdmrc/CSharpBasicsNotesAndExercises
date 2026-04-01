using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Yapıcı_Metot_Kullanımı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BilisimPersoneli personel1 = new BilisimPersoneli("Fatih","Demirci",01); // Yapıcı metot ile objeye değerlerini atadık
            personel1.BilgileriGoster(); // personel1 objesini kullanarak BilgileriGoster metodunu çağırdık
            Console.ReadLine();

        }
    }
}
