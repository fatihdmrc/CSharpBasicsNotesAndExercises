using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Metod_Kullanımı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Musteri.MusteriSelamla(); // Normalde sınıfta bir obje oluşturmam gerekiyordu ama metot static olduğu için direkt sınıf ismiyle çağırabilirim.
            Console.ReadLine();
        }
    }
}
