using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    public class Epitmeny
    {
        public int Adoszam { get; }
        public string Utca { get; }
        public string Hazszam { get; }
        public char Sav { get; }
        public int Alapterulet { get; }
        public bool SetSav(string ujSav)
        {
            if (Environment.UserName=="Rubovszki Balazs")
            {
                Sav = ujSav;
                return true;
            }
        }

        public Epitmeny(int adoszam, string utca, string hazszam, char sav, int alapterulet)
        {
            Adoszam = adoszam;
            Utca = utca;
            Hazszam = hazszam;
            Sav = sav;
            Alapterulet = alapterulet;
        }
    }
}
