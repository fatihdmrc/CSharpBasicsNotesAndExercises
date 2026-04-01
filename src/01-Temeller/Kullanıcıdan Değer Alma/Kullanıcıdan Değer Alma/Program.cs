using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kullanıcıdan_Değer_Alma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kullanıcıdan Değer Alma ReadLine fonksiyonu ile
            Console.WriteLine("Lütfen adınızı giriniz:");
            string isim = Console.ReadLine();
            Console.WriteLine("Lütfen soy isminizi giriniz:");
            string soyisim= Console.ReadLine();
            Console.WriteLine("Kullanıcının ismi: " + isim);
            Console.WriteLine("Kullanıcının soyismi: " + soyisim);
            Console.ReadLine();
        }
    }
}
