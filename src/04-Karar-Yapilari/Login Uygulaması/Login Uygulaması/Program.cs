using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_Uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dkullanici = "fatih";
            string dsifre = "644255683";
            byte ygs = 0;
            while (true)
            {
                Console.WriteLine("Kullanıcı Adınızı Giriniz:");
                string kullaniciadi = Console.ReadLine();
                Console.WriteLine("Şifrenizi Giriniz: ");
                string sifre = Console.ReadLine();
                if (kullaniciadi == dkullanici && sifre == dsifre)
                {
                    Console.WriteLine("Kullanıcı girişi başarılı");
                    break;
                }
                else
                {
                    ygs++;
                    Console.WriteLine("Kullanıcı Adı veya Şifre Yanlış");
                    if (ygs == 3)
                    {
                        Console.WriteLine("Fazla giriş yaptınız bu yüzden sisteme girişiniz engellendi");
                        break;
                    }

                }

            }
            Console.ReadLine();

        }
    }
}
