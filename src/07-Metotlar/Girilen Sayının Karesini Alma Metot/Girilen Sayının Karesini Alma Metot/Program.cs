using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Girilen_Sayının_Karesini_Alma_Metot
{
    internal class Program
    {
        static int KareAl()
        {
            Console.Write("Sayıyı Giriniz: ");
            int sayi = Convert.ToInt32(Console.ReadLine());
            return (sayi * sayi);
        }
        static void Main(string[] args)
        {
            int donendeger= KareAl();
            
            if(donendeger>25)
            {
                Console.WriteLine("Sayının Karesi 25 den büyüktür");
            }
            else
            {
                Console.WriteLine("Sayının karesi 25 den küçük veya eşit");
            }
            Console.ReadLine();
        }
    }
}
