using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Garage
{
    public partial class Form1 : Form
    {
        private Datenbank db = new Datenbank();
        public List<Etage> liet;
        public List<Parkplatz> lipa;
        public List<Suchen> lisu;
        public List<Fahrzeuge> lifa;
        public Form1()
        {
            InitializeComponent();
            etagenAnzeigen();
            ParkplaetzeAnzeigen();
        }

        private void adminLoginLabel_Click(object sender, EventArgs e)
        {
            adminBox.Visible = true;
            userBox.Visible = false;
        }

        private void zurueckLabel_Click(object sender, EventArgs e)
        {
            adminBox.Visible = false;
            userBox.Visible = true;
            etagenBBox.Enabled = false;
            suchBox.Enabled = false;
            parkplatzBBox.Enabled = false;
        }
        // Anzeigen 
        private void etagenAnzeigen()
        {
            liet = db.getEtage();
            etagenView.Rows.Clear();
           

            foreach (Etage et in liet)
            {
                etagenView.Rows.Add(et.Etagen_id, et.Etagen_nr);
            }
        }
        private void ParkplaetzeAnzeigen()
        {
            lipa = db.getParkplatz();
            parkplatzView.Rows.Clear();


            foreach (Parkplatz ppl in lipa)
            {
                int index = liet.FindIndex(x => x.Etagen_id == ppl.Etagen_id);
                parkplatzView.Rows.Add(ppl.Parkplatz_id,ppl.Parkplatz_nr, liet[index].Etagen_nr);
            }
        }
       

        // Speichern 
        private void einfahrtButton_Click_1(object sender, EventArgs e)
        {
            lifa = db.getFahrzeuge();
            Fahrzeuge fz = new Fahrzeuge();
            int index = lipa.FindIndex(x => x.Parkplatz_id == fz.Parkplatz_id);
            int index1 = lifa.FindIndex(x => x.Parkplatz_id == fz.Parkplatz_id);

            if (fz.Parkplatz_id == lifa[index1 + 1].Parkplatz_id)
            {
                fz.Fahrzeug_nr = -1;
                fz.Fahrzeug_id = kennzeichenEingabeBox.Text;
                fz.Motorrad = motorradRadioButton.Checked;
                fz.Parkplatz_id = (lipa[index + 1].Parkplatz_id);
            }
            else
            {
                fz.Fahrzeug_nr = -1;
                fz.Fahrzeug_id = kennzeichenEingabeBox.Text;
                fz.Motorrad = motorradRadioButton.Checked;
                fz.Parkplatz_id = lipa[index + 1].Parkplatz_id; 
            }
                db.saveFahrzeuge(fz);

            MessageBox.Show("Wilkommen bitte fahre zu Parkplatz " + lipa[index].Parkplatz_nr);
        }
        private void etagenSpeichernButton_Click(object sender, EventArgs e)
        {
            Etage et = new Etage();


            et.Etagen_id = -1;
            et.Etagen_nr = Convert.ToInt32(etagenBTB.Text);


            db.saveEtage(et);
            etagenAnzeigen();
        }
        private void parkplatzSpeichernButton_Click(object sender, EventArgs e)
        {
            Parkplatz ppl = new Parkplatz();


            ppl.Parkplatz_id = -1;
            ppl.Parkplatz_nr = Convert.ToInt32(parkplatzBox1.Text);
            ppl.Etagen_id = Convert.ToInt32(etagenPPBTB.Text);

            db.saveParkplatz(ppl);
            ParkplaetzeAnzeigen();
        }
        // Löschen
        private void ausfahrtButton_Click_1(object sender, EventArgs e)
        {
            if (kennzeichenAusfahrtBox.Text != "")
            {
                db.delFahrzeuge(kennzeichenAusfahrtBox.Text);
            }
            MessageBox.Show("Auf Wiedersehen");
        }
        private void etagenLoeschenButton_Click(object sender, EventArgs e)
        {
            if (etagenBTB.Text != "")
            {
                db.delEtage(Convert.ToInt32(etagenBTB.Text));
            }
            etagenAnzeigen();
        }

        private void parkplatzLoeschenButton_Click(object sender, EventArgs e)
        {
            if (parkplatzBox1.Text != "")
            {
                db.delParkplatz(Convert.ToInt32(parkplatzBox1.Text));
            }
            ParkplaetzeAnzeigen();
        }
        // Login mit überprüfung ob Nutzer existiert
        private void loginButton_Click(object sender, EventArgs e)
        {
           
           
                if (namenTB.Text != "" && passwortTB.Text != "")
                {
                    if (!db.checkNutzer(namenTB.Text, passwortTB.Text))
                    {
                        MessageBox.Show("Benutzername oder Passwort falsch", "Fehler!");
                        namenTB.Text = "";
                        passwortTB.Text = "";
                }
                    else
                    {
                        MessageBox.Show("Wilkommen " + namenTB.Text + " im Verwaltungsprogramm");
                        etagenBBox.Enabled = true;
                        suchBox.Enabled = true;
                        parkplatzBBox.Enabled = true;
                        namenTB.Text = "";
                        passwortTB.Text = "";

                    }
                }
                else
                {
                    MessageBox.Show("Bitte Bentuzername und Passwort eingeben !");
                 
            }
            }

        private void button12_Click(object sender, EventArgs e)
        {
            suchenView.Rows.Clear();

            lisu = db.getSuche(tBSuche.Text);

            foreach (Suchen s in lisu)
            {
                suchenView.Rows.Add(s.Fahrzeug_id, s.Parkplatz_nr,s.Etagen_nr);
            }
        }
    }
    }

