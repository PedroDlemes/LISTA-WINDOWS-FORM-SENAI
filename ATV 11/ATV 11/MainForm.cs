
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_11
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCalcularEquacao_Click(object sender, EventArgs e)
        {
            double a, b, c, delta, x1, x2;

            // valida entrada
            if (double.TryParse(txtValorA.Text, out a) &&
                double.TryParse(txtValorB.Text, out b) &&
                double.TryParse(txtValorC.Text, out c))
            {
                // se a = 0 não é equação do 2º grau
                if (a == 0)
                {
                    lblResultado.Text = "Não é uma equação do 2º grau (a = 0).";
                }
                else
                {
                    // calcula delta
                    delta = (b * b) - (4 * a * c);

                    if (delta < 0)
                    {
                        lblResultado.Text = "Não há raízes reais (delta negativo).";
                    }
                    else if (delta == 0)
                    {
                        x1 = (-b) / (2 * a);

                        lblResultado.Text = "Uma raiz real: x = " + x1;
                    }
                    else
                    {
                        x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                        x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                        lblResultado.Text = "Raízes: x1 = " + x1 + " | x2 = " + x2;
                    }
                }
            }
            else
            {
                lblResultado.Text = "Digite valores válidos para A, B e C.";
            }
        }
    }
}