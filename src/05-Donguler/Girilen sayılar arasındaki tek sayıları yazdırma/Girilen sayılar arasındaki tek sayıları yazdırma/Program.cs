using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Girilen_sayılar_arasındaki_tek_sayıları_yazdırma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Başlangıç sayısını giriniz:");
            int baslangicsayi = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Bitiş sayısıını giriniz");
            int bitissayi = Convert.ToInt32(Console.ReadLine());
            if(baslangicsayi%2==0)
            {
                baslangicsayi++;
            }
            if(bitissayi%2==0) 
            {
                bitissayi--;
            }
            for(int i=baslangicsayi; i<=bitissayi; i=i+2)
            {
                Console.WriteLine(i);
            }
            









        }
    }
}
