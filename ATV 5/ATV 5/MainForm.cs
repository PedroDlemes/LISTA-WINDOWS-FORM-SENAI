
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_5
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClassificarNumero_Click(object sender, EventArgs e)
        {
            double numero;

            // tenta converter o número digitado
            if (double.TryParse(txtNumero.Text, out numero))
            {
                // verifica se é positivo, negativo ou nulo
                if (numero > 0)
                {
                    lblResultado.Text = "Resultado: Número POSITIVO";
                }
                else if (numero < 0)
                {
                    lblResultado.Text = "Resultado: Número NEGATIVO";
                }
                else
                {
                    lblResultado.Text = "Resultado: NÚMERO NULO (0)";
                }
            }
            else
            {
                lblResultado.Text = "Resultado: Digite um número válido.";
            }
        }
    }
}