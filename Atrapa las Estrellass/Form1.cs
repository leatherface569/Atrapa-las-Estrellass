using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atrapa_las_Estrellass
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int puntos = 0;
        int velocidad = 10;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            lblPuntos.Text = "Puntos: 0";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int movimiento = 15;

            if (e.KeyCode == Keys.Left && pictureBoxJugador.Left > 0)
                pictureBoxJugador.Left -= movimiento;
            else if (e.KeyCode == Keys.Right && pictureBoxJugador.Right < panelJuego.Width)
                pictureBoxJugador.Left += movimiento;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            {
                pictureBoxEstrella.Top += velocidad;
                if (pictureBoxEstrella.Top > panelJuego.Height)
                {
                    pictureBoxEstrella.Top = 0;
                    pictureBoxEstrella.Left = rnd.Next(0, panelJuego.Width - pictureBoxEstrella.Width);
                }

                if (pictureBoxJugador.Bounds.IntersectsWith(pictureBoxEstrella.Bounds))
                {
                    puntos++;
                    lblPuntos.Text = "Puntos: " + puntos;

                    pictureBoxEstrella.Top = 0;
                    pictureBoxEstrella.Left = rnd.Next(0, panelJuego.Width - pictureBoxEstrella.Width);
                }

            }
        }

        private void pictureBoxEstrella_Click(object sender, EventArgs e)
        {

        }
    }
}
