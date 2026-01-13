using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IgraSpajanja
{
    public partial class Form1 : Form
    {
        Label prvaOdabrana = null,
            drugaOdabrana = null;
        Random random = new Random();
        
        private void ProvjeriPobjedu()
        {
            foreach(Control kontrola 
                in tableLayoutPanel1.Controls)
            {
                if (kontrola is Label labela
                    && labela.ForeColor == labela.BackColor)
                    return;
            }
            if (MessageBox.Show("Želite li opet igrati?",
                "Sve ste pogodili!",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
                RaspodijeliIkone();
            else
                Close();
        }
        private void RaspodijeliIkone()
        {
            List<string> ikone
            = new List<string>()
            {
                "!", "!", "N", "N",
                ",", ",", "b", "b",
                "c", "c", "v", "v",
                "w", "w", "z", "z"
            };
            tableLayoutPanel1.SuspendLayout();
            foreach (Control kontrola in tableLayoutPanel1.Controls)
            {
                if(kontrola is Label labela)
                {
                    int randomBroj = random.Next(ikone.Count);
                    labela.Text = ikone[randomBroj];
                    labela.ForeColor = labela.BackColor;
                    ikone.RemoveAt(randomBroj);
                }
            }
            tableLayoutPanel1.ResumeLayout(false);
        }
        public Form1()
        {
            InitializeComponent();
            RaspodijeliIkone();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            prvaOdabrana.ForeColor = prvaOdabrana.BackColor;
            drugaOdabrana.ForeColor = drugaOdabrana.BackColor;
            prvaOdabrana = drugaOdabrana = null;
        }

        private void uputeZaIgruToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pronađite sve parove ikona!",
                "Cilj igre");
        }

        private void odabirBojeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // za doma: slajdovi 35 - 44
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if(sender is Label labela && timer1.Enabled == false)
            {
                if (labela.ForeColor != Color.Black)
                {
                    if (prvaOdabrana == null)
                    {
                        prvaOdabrana = labela;
                        labela.ForeColor = Color.Black;
                    } else
                    {
                        drugaOdabrana = labela;
                        drugaOdabrana.ForeColor = Color.Black;
                        ProvjeriPobjedu();
                        if (prvaOdabrana.Text == drugaOdabrana.Text)
                            prvaOdabrana = drugaOdabrana = null;
                        else
                            timer1.Start();
                    }
                }
            }
        }
    }
}
