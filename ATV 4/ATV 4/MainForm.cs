
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_4
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarMetade_Click(object sender, EventArgs e)
        {
            double numero, metade;

            // tenta converter o número digitado
            if (double.TryParse(txtNumero.Text, out numero))
            {
                // verifica se é maior que 20
                if (numero > 20)
                {
                    metade = numero / 2;

                    lblResultado.Text = "Resultado: A metade de " + numero +
                                        " é " + metade;
                }
                else
                {
                    lblResultado.Text = "Resultado: O número não é maior que 20.";
                }
            }
            else
            {
                lblResultado.Text = "Resultado: Digite um número válido.";
            }
	
		}
    }
}
