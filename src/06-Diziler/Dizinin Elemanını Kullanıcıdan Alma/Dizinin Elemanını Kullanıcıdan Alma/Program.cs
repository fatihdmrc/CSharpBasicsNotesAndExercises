using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dizinin_Elemanını_Kullanıcıdan_Alma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sayilar = new int[4];
            
            for (int i=0; i<sayilar.Length;i++)
            {
                Console.WriteLine("Kaydedilecek "+(i+1)+" inci sayıyı yazınız"   );
                sayilar[i]=Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("----------------------------------------");
            for (int i = 0; i < sayilar.Length; i++)
            {
                Console.WriteLine(sayilar[i]);
            }
            Console.ReadLine();


        }
    }
}
