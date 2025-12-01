using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void botonSumar_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textoNum1.Text);
            double b = double.Parse(textoNum2.Text);
            labelResultado.Text = (a + b).ToString();
        }

        private void botonRestar_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textoNum1.Text);
            double b = double.Parse(textoNum2.Text);
            labelResultado.Text = (a - b).ToString();
        }

        private void botonMultiplicar_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textoNum1.Text);
            double b = double.Parse(textoNum2.Text);
            labelResultado.Text = (a * b).ToString();
        }

        private void botonDividir_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textoNum1.Text);
            double b = double.Parse(textoNum2.Text);
            if (b != 0)
                labelResultado.Text = (a / b).ToString();
            else
                labelResultado.Text = "Error";
        }

        private void labelResultado_Click(object sender, EventArgs e)
        {

        }

        private void textoNum2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
