using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çarpım_Tablosu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int carpim = 0;
            for (int i=1; i<=10; i++)
            {

                for (int j=1; j<=10; j++)
                {
                    carpim = j* i;
                    Console.WriteLine(i + "*" + j + "=" + carpim);
                }

            }
            Console.ReadLine();

        }

    }
}

