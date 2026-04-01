using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace While_Döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
                for döngüsünün alternatifidir. Yapısı şu şekildedir:

            while (şart)
            {
            şart sağlandığı sürece kodları çalıştırır.
            
            }
             
             */
            int i = 1;
            Console.WriteLine("1 den 10 a kadar sayılar: ");
            while (i <= 10)
            {
                Console.WriteLine(i);
                i = i + 1;


            }

            Console.WriteLine("100 den geriye doğru çift sayılar:");
            int a = 100;
            while (a>=0)
            {
                Console.WriteLine(a);
                a = a - 2;
            }



            Console.ReadLine();

        }
    }
}
