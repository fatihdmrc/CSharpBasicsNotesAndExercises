using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miras_Alma
{
    public class Hayvan // Hayvan adında herkesin erişebileceği bir class oluşturduk
    {
        public string hayvanisim;
        public string hayvancinsiyet;
        public string hayvanrengi;
        private string hayvanyasi; // private olduğu için kalıtım işlemez

        public void HayvanBilgisiGoster()
        {
            Console.WriteLine("Hayvanın ismi: " + hayvanisim);
            Console.WriteLine("Hayvanın cinsiyeti: " + hayvancinsiyet);
            Console.WriteLine("Hayvanın rengi: " + hayvanrengi);

        }
       
    }
}
