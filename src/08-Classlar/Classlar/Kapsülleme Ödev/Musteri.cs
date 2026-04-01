using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsülleme_Ödeb
{
    public class Musteri
    {
        private string tc;

        public string TC
        {
            get
            {
                if (tc == null)
                {
                    return "Hatalı TC Kimlik Numarası";
                }
                else
                {
                    return "TC Kimlik Numarası: " + tc.Remove(5) + "******";
                }


            }
            set
            {

                bool sayisalkontrol = false;
                if (value.Length == 11)
                {
                    for (int i = 0; i < value.Length; i++)
                    {
                        sayisalkontrol = char.IsNumber(value[i]);
                        if (sayisalkontrol == false)
                        {
                            break;
                        }
                    }
                    if (sayisalkontrol == true)
                    {
                        tc = value;
                    }


                }


            }


        }


    }
}
