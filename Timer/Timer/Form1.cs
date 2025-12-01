using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        int segundos = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            segundos++;
            labelTiempo.Text = segundos.ToString() + " seg";
        }

        private void botonIniciar_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void botonDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
