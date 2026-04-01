using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object veri tipi tüm değerleri sayı, ondalıklı sayı, true, false vs hepsini tutabilir
            object selam = "Selam ben Fatih Demirci";
            Console.WriteLine(selam);
            object ondaliklisayi = 2.45;
            Console.WriteLine(ondaliklisayi);
            object sayi = 1569879;
            Console.WriteLine(sayi);
            object kontrol = 10 > 5; // 10>5 olduğu için değişkenin değeri True oldu
            Console.WriteLine(kontrol);
        }
    }
}
