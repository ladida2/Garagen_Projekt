using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage
{
    public class Fahrzeuge
    {
        private int fahrzeug_nr;
        private string fahrzeug_id;
        private bool motorrad;
        private int parkplatz_id;

        public int Fahrzeug_nr { get => fahrzeug_nr; set => fahrzeug_nr = value; }
        public string Fahrzeug_id { get => fahrzeug_id; set => fahrzeug_id = value; }
        public bool Motorrad { get => motorrad; set => motorrad = value; }
        public int Parkplatz_id { get => parkplatz_id; set => parkplatz_id = value; }

        public Fahrzeuge() { }

        public Fahrzeuge(int f_nr, string f_id, bool moto, int pplatz_id)
        {   
            fahrzeug_nr = f_nr;
            fahrzeug_id = f_id;
            motorrad = moto;
            parkplatz_id = pplatz_id;
            
        }

    }
}
