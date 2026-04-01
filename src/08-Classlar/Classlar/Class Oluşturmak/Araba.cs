using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Oluşturmak
{
    public class Araba
    {
        public int kapiSayisi;
        public string arabaModel;
        public string arabaRengi;

        public void MotorCalistir()
        {
            Console.WriteLine("Motor çalıştı");
        }
        public void KapilariKilitle()
        {
            Console.WriteLine("Kapılar kilitlendi");
        }


    }
}
