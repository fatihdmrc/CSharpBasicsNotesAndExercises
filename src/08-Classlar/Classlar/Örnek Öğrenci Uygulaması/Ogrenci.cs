using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Örnek_Öğrenci_Uygulaması
{
    public class Ogrenci
    {
        public Ogrenci(int _numara, string _isim, string _soyisim, int _vize1, int _vize2, int _final, string _okulismi) // Yapıcı Metot
        {
            numara = _numara;
            isim = _isim;
            soyisim = _soyisim;
            vize1 = _vize1;
            vize2 = _vize2;
            final = _final;
            okulismi = _okulismi;

        }

        private int numara;
        private string isim;
        private string soyisim;
        private int vize1;
        private int vize2;
        private int final;
        private string okulismi;

        public void BilgileriYazdır()
        {
            Console.WriteLine("Öğrencinin ismi: " + isim);
            Console.WriteLine("Öğrencinin soyismi: " + soyisim);
            Console.WriteLine("Öğrencinin numarası: " + numara);
            Console.WriteLine("Öğrencinin 1.vize notu: " + vize1);
            Console.WriteLine("Öğrencinin 2.vize notu: " + vize2);
            Console.WriteLine("Öğrencinin final notu: " + final);
            Console.WriteLine("--------------------------------------");


        }
        public double OrtalamaBul()
        {
            double ortalama = vize1 * 0.2 + vize2 * 0.2 + final * 0.4;
            return ortalama;
        }
        public void OkulİsmiYazdır()
        {
            Console.WriteLine("Öğrencinin okulu: " + okulismi);
            Console.WriteLine("--------------------------------------");
        }

    }
}
