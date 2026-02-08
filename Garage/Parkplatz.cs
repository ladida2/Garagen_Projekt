using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage
{
    public class Parkplatz
    {
        private int parkplatz_id;
        private int parkplatz_nr;
        private int etagen_id;
    

        public int Parkplatz_id { get => parkplatz_id; set => parkplatz_id = value; }
        public int Parkplatz_nr { get => parkplatz_nr; set => parkplatz_nr = value; }
        public int Etagen_id { get => etagen_id; set => etagen_id = value; }
     

        public Parkplatz() { }
        public Parkplatz(int p_id, int p_nr, int e_id)
        { 
            parkplatz_id= p_id;
            parkplatz_nr= p_nr;
            etagen_id= e_id;
            
        }
    }
}
