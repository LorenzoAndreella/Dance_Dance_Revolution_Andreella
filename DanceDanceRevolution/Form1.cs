using System.Xml.Serialization;
using System.Windows.Forms;
using System.Drawing;
using System;
using System.Media;

namespace DanceDanceRevolution
{
    public partial class Form1 : Form
    {
        public System.Windows.Forms.Timer timer;
        public int i = 0;
        public int j = 0;
        public int punti = 0;
        public Button[] bottoni;
        public Random rnd = new Random();
        SoundPlayer musica = new SoundPlayer("musica.wav");
        public Form1()
        {
            InitializeComponent();
            bottoni = new Button[5] { btnGiallo, btnRosso, btnArancione, btnBlu, btnCentro };
            Gioco();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            timer.Start();
            j = BottoneCasuale();
            musica.Play();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            Gioco();
            timer.Stop();
            timer.Start();
            return;
        }

        private int BottoneCasuale()
        {
            int bott = rnd.Next(0, 5);
            return bott;
        }

        private void Gioco()
        {
            bottoni[i].BackColor = Color.White;

            i = j;
            j = BottoneCasuale();
            Anteprima(j);

            Button bott = bottoni[i];
            switch (i)
            {
                case 0:
                    bott.BackColor = Color.Yellow;
                    break;
                case 1:
                    bott.BackColor = Color.Red;
                    break;
                case 2:
                    bott.BackColor = Color.Orange;
                    break;
                case 3:
                    bott.BackColor = Color.Blue;
                    break;
                case 4:
                    bott.BackColor = Color.Aquamarine;
                    break;
                default:
                    break;
            }

        }

        private void btnGiallo_Click(object sender, EventArgs e)
        {
            if (i == 0)
            {
                timer.Stop();
                timer.Start();
                Gioco();
                punti += 1;
                lblPunti.Text = punti.ToString();

            }
            else
            {
                timer.Stop();
                timer.Start();
                punti -= 1;
                lblPunti.Text = punti.ToString();
            }

        }
        private void btnRosso_Click(object sender, EventArgs e)
        {
            if (i == 1)
            {
                timer.Stop();
                timer.Start();
                Gioco();
                punti += 1;
                lblPunti.Text = punti.ToString();
            }
            else
            {
                timer.Stop();
                timer.Start();
                punti -= 1;
                lblPunti.Text = punti.ToString();
            }

        }

        private void btnArancione_Click(object sender, EventArgs e)
        {
            if (i == 2)
            {
                timer.Stop();
                timer.Start();
                Gioco();
                punti += 1;
                lblPunti.Text = punti.ToString();
            }
            else
            {
                timer.Stop();
                timer.Start();
                punti -= 1;
                lblPunti.Text = punti.ToString();
            }
        }

        private void btnBlu_Click(object sender, EventArgs e)
        {
            if (i == 3)
            {
                timer.Stop();
                timer.Start();
                Gioco();
                punti += 1;
                lblPunti.Text = punti.ToString();
            }
            else
            {
                timer.Stop();
                timer.Start();
                punti -= 1;
                lblPunti.Text = punti.ToString();
            }
        }

        private void btnCentro_Click(object sender, EventArgs e)
        {
            if (i == 4)
            {
                timer.Stop();
                timer.Start();
                Gioco();
                punti += 1;
                lblPunti.Text = punti.ToString();
            }
            else
            {
                timer.Stop();
                timer.Start();
                punti -= 1;
                lblPunti.Text = punti.ToString();
            }
        }

        private void Anteprima(int n)
        {
            switch (n)
            {
                case 0:
                    lblBottone.Text = "Giallo";
                    break;
                case 1:
                    lblBottone.Text = "Rosso";
                    break;
                case 2:
                    lblBottone.Text = "Arancione";
                    break;
                case 3:
                    lblBottone.Text = "Blu";
                    break;
                case 4:
                    lblBottone.Text = "Verde acqua";
                    break;
                default:
                    MessageBox.Show("Errore");
                    break;
            }
        }
    }
}
