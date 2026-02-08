using Org.BouncyCastle.Asn1.Sec;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Garage
{
    public class Suchen
    {
        private string fahrzeug_id;
        private int parkplatz_nr;
        private int etagen_nr;

        public string Fahrzeug_id { get => fahrzeug_id; set => fahrzeug_id = value; }
        public int Parkplatz_nr { get => parkplatz_nr; set => parkplatz_nr = value; }
        public int Etagen_nr { get => etagen_nr; set => etagen_nr = value; }

        public Suchen(string fa_id, int ppl_nr, int et_nr)
        { 
            fahrzeug_id=fa_id;
            parkplatz_nr = ppl_nr;
            etagen_nr = et_nr;
        }

    }
}
