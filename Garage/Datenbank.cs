using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Garage
{
    public class Datenbank
    {
        private MySqlConnection con = null;
        public Datenbank()
        {
            con = new MySqlConnection("SERVER = localhost;UID = root; PASSWORD = '';DATABASE = garage");
        }

        // Datenbank Funktionen
        private void oeffnen()
        {

            con.Open();
        }
        private void schliessen()
        {
            if (con != null)
                con.Close();
        }

        // Listen  
            
        public List<Parkplatz> getParkplatz()
        {
            List<Parkplatz> liparkplatz = new List<Parkplatz>();
            oeffnen();
            MySqlCommand com = con.CreateCommand();
            com.CommandText = "Select * from parkplatz;";
            MySqlDataReader reader = com.ExecuteReader();
            while (reader.Read())
            {
                liparkplatz.Add(
                    new Parkplatz(reader.IsDBNull(0) ? -1 : reader.GetInt32(0)
                                , reader.IsDBNull(1) ? -1 : reader.GetInt32(1)
                                , reader.IsDBNull(2) ? -1 : reader.GetInt32(2)
                              )
                            );
            }
            schliessen();
            return liparkplatz;
        }
        public List<Fahrzeuge> getFahrzeuge()
        {
            List<Fahrzeuge> lifahrzeuge = new List<Fahrzeuge>();
            oeffnen();
            MySqlCommand com = con.CreateCommand();
            com.CommandText = "Select * from fahrzeuge;";
            MySqlDataReader reader = com.ExecuteReader();
            while (reader.Read())
            {
                lifahrzeuge.Add(
                    new Fahrzeuge(reader.IsDBNull(0) ? -1 : reader.GetInt32(0)
                                , reader.IsDBNull(1) ? "" : reader.GetString(1)
                                , reader.GetBoolean(2)
                                , reader.IsDBNull(3) ? -1 : reader.GetInt32(3)
                              )
                            );
            }
            schliessen();
            return lifahrzeuge;
        }
        public List<Login> getLogin()
        {
            List<Login> lilogin = new List<Login>();
            oeffnen();
            MySqlCommand com = con.CreateCommand();
            com.CommandText = "Select * from login;";
            MySqlDataReader reader = com.ExecuteReader();
            while (reader.Read())
            {
                lilogin.Add(
                    new Login(reader.IsDBNull(0) ? -1 : reader.GetInt32(0)
                                , reader.IsDBNull(1) ? "" : reader.GetString(1)
                                , reader.IsDBNull(2) ? "" : reader.GetString(2)
                              )
                            );
            }
            schliessen();
            return lilogin;

        }
        public List<Etage> getEtage()
        {
            List<Etage> lietage = new List<Etage>();
            oeffnen();
            MySqlCommand com = con.CreateCommand();
            com.CommandText = "Select * from etage;";
            MySqlDataReader reader = com.ExecuteReader();
            while (reader.Read())
            {
                lietage.Add(
                    new Etage(reader.IsDBNull(0) ? -1 : reader.GetInt32(0)
                            , reader.IsDBNull(1) ? -1 : reader.GetInt32(1)
                                
                              )
                            );
            }
            schliessen();
            return lietage;

        }
        public List<Suchen> getSuche(string suche)
        {
            List<Suchen> lisu = new List<Suchen>();
            oeffnen();

            MySqlCommand com = con.CreateCommand();
            string s = string.Format("select * from suche where fahrzeug_id = '{0}';", suche);
            com.CommandText = s;
            MySqlDataReader reader = com.ExecuteReader();


            while (reader.Read())
            {
                lisu.Add(
                    new Suchen(
                        reader.IsDBNull(1) ? "" : reader.GetString(0),
                        reader.IsDBNull(1) ? -1 : reader.GetInt32(1),
                        reader.IsDBNull(1) ? -1 : reader.GetInt32(2)

                        )
                    );

            }

            schliessen();

            return lisu;

        }


        // Benutzer und Passwort prüfen 
        public bool checkNutzer(string nutzer, string passwort)
        {
            string s = string.Format("select COUNT(*) from login where admin_name = '{0}' and admin_passwort ='{1}'", nutzer, passwort);
            int anzahl = 0;

            oeffnen();


            MySqlCommand com = con.CreateCommand();
            com.CommandText = s;
            MySqlDataReader reader = com.ExecuteReader();
            try
            {

                if (reader.Read())
                {
                    anzahl = reader.GetInt32(0);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler in check_passwort: " + ex.Message);
            }
            finally
            {
                reader.Close();
                schliessen();

            }
            return anzahl == 1;


        }

        // Speichern Funktionen
        public void saveEtage(Etage e)
        {
            oeffnen();
            string s = String.Format("Insert into etage Values(null,'{0}');",
                                       e.Etagen_nr);
            MySqlCommand com = con.CreateCommand();
            com.CommandText = s;
            com.ExecuteNonQuery();

            schliessen();
        }
        public void saveParkplatz(Parkplatz p)
        {
            oeffnen();
            string s = String.Format("Insert into parkplatz Values(null,'{0}','{1}');",
                                       p.Parkplatz_nr,p.Etagen_id);
            MySqlCommand com = con.CreateCommand();
            com.CommandText = s;
            com.ExecuteNonQuery();

            schliessen();
        }
        public void saveFahrzeuge(Fahrzeuge f)
        {
            oeffnen();
            string s = String.Format("Insert into fahrzeuge Values(null,'{0}',{1},{2});",
                                       f.Fahrzeug_id,f.Motorrad,f.Parkplatz_id);
            MySqlCommand com = con.CreateCommand();
            com.CommandText = s;
            com.ExecuteNonQuery();

            schliessen();
        }

        // Löschen Funktionen
        public void delEtage(int e_id)
        {
            oeffnen();

            MySqlCommand com = con.CreateCommand();

            com.CommandText = "Delete From parkplatz where etagen_id = " + e_id.ToString() + ";";
            com.ExecuteNonQuery();

            com.CommandText = "Delete From etage where etagen_id = " + e_id.ToString() + ";";
            com.ExecuteNonQuery();

            schliessen();
        }
        public void delParkplatz(int p_id)
        {
            oeffnen();

            MySqlCommand com = con.CreateCommand();
            com.CommandText = "Delete From parkplatz where parkplatz_nr = " + p_id.ToString() + ";";
            com.ExecuteNonQuery();

            schliessen();
        }
        public void delFahrzeuge(string f_id)
        {
            oeffnen();

            MySqlCommand com = con.CreateCommand();

            com.CommandText = "Delete From fahrzeuge where fahrzeug_id = "+"'" + f_id+"'"+ ";";
            com.ExecuteNonQuery();

            schliessen();
        }
    }


}