using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreach_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             Foreach döngüsü dizilerde kullanılır.Kullanımı şu şekildedir:
            foreach(veri_tipi bu_degiskene_atar in dizininismi)
            {
                

            
            }
             dizinin ilk terimini alır ve belirttiğimiz değişkene atar.
             Sonra kod bloklarının içindeki işlemi yapar.
             Sonra dizinin ikinci terimini alır ve belirttiğimiz değişkene atar.
             kod bloklarının içindeki işlemi yapar
            ... ve bu şekilde devam eder


             */
            int[] sayilar = new int[3];
            for(int i=0; i<sayilar.Length; i++) 
            {
                Console.WriteLine((i+1)+" inci sayıyı giriniz:" );
                sayilar[i] = Convert.ToInt32(Console.ReadLine());
            }

            foreach (int a in sayilar)
            {
                Console.WriteLine(a);

            }
            Console.ReadLine();
        }
    }
}
