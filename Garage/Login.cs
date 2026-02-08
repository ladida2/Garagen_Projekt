using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garage
{
    public class Login
    {
        private int admin_id;
        private string admin_name;
        private string admin_password;

        public int Admin_id { get => admin_id; set => admin_id = value; }
        public string Admin_name { get => admin_name; set => admin_name = value; }
        public string Admin_password { get => admin_password; set => admin_password = value; }

        public Login() { }
        public Login(int a_id, string a_name, string a_passwort)
        { 
            admin_id = a_id;
            admin_name = a_name;
            admin_password = a_passwort;
        }
    }
}
