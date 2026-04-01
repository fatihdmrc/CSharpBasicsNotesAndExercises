using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diziler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 
             Diziler birden çok değeri tutmak için kullanılır.
             En basit dizi tanımlama işlemi şu şekilde yapılır.
             string[] dizininismi = {"ali","Veli","Kırkdokuz","Elli"};
             0. index dizinin 1. terimidir ali
             1. index dizinin 2. terimidir Veli
            ...

            int[] sayilar = new int[4];
            4 elemanlı bir dizi oluşturur.

            Diziye eleman atama şu şekilde yapılır:
            sayilar[0]=10; 
            Dizinin 1.terimi 10 oldu
            sayılar[1]=20
            sayılar[2]=30
            sayılar[3]=40

             */
            int[] sayilar = new int[4];
            sayilar[0] = 5;
            sayilar[1] = 10;
            sayilar[2] = 20;
            sayilar[3] = 30;
            for(int i=0; i<sayilar.Length;i++) //sayilar.Length demek sayılar dizisinin terim sayısı 
            {
                Console.WriteLine(sayilar[i]);

            }
            Console.ReadLine();
        }
    }
}
