using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miras_Alma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kedi kedi1= new Kedi();
            kedi1.hayvanisim = "Duman";
            kedi1.hayvanrengi = "Gri";
            kedi1.hayvancinsiyet = "Erkek";
            kedi1.HayvanBilgisiGoster();
            Console.ReadKey();
        }
    }
}
