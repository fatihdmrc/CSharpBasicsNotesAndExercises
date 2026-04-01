using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatVeriTipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Float veri tipi ondalıklı sayı tanımlamak için kullanılır
            // 4 byte yer kaplar
            // 8-9 basamaklı ondalıklı sayılar için kullanılır

            float ondaliklisayi1 = 45.25f; // sonuna "f" eklememizin sebebi değişkeni double veri tipinde algılamaması için
            Console.WriteLine(ondaliklisayi1);
            float ondaliklisayi2 = 24.587f;
            Console.WriteLine(ondaliklisayi2);
        }
    }
}
