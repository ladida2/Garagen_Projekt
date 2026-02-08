using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage
{
    public class Etage
    {
        private int etagen_id;
        private int etagen_nr;

        public int Etagen_id { get => etagen_id; set => etagen_id = value; }
        public int Etagen_nr { get => etagen_nr; set => etagen_nr = value; }

        public Etage() { }

        public Etage(int e_id, int e_nr) 
        {
            etagen_id = e_id;
            etagen_nr = e_nr;
        }  
    }
}
