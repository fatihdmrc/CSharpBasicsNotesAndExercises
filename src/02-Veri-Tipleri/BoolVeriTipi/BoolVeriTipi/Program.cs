using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoolVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // bool veri tipi true yada false değerini tutar.

            bool kontrol = true; // Doğru
            bool kontrol2 = false; // Yanlış
            bool sonuc = 10 > 5; // 10>5 doğru olduğu için sonuc degiskeninin değeri true yani 1 olacak.
            Console.WriteLine(sonuc);
            bool sonuc2 = 5 > 10; // false değerini alır
            Console.WriteLine(sonuc2);
            Console.ReadLine();


        }
    }
}
