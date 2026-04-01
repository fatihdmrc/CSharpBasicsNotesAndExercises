using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asal_Sayı_Bulma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayac = 0;
            int sayi = 2;
            while (sayac < 50)
            {
                bool asalkontrol;
                asalkontrol = Asalmi(sayi);
                if (asalkontrol == true)
                {
                    Console.WriteLine(sayi);
                    
                    sayac++;
                }
                sayi++;

            }
            Console.ReadLine();
        }
        static bool Asalmi(int sayi1)
        {
            bool asalmi;
            int pbt = 0;
            for (int i = 1; i <= sayi1; i++)
            {
                if (sayi1 % i == 0)
                {
                    pbt = pbt + i;
                }
            }
            if (pbt == sayi1 + 1)
            {
                asalmi = true;
                return asalmi;
            }
            else
            {
                asalmi = false;
                return asalmi;
            }

        }
    }
}
