
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_19
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarDivisibilidade_Click(object sender, EventArgs e)
        {
            int numero;

            // valida entrada
            if (int.TryParse(txtNumero.Text, out numero))
            {
                // verifica divisibilidade por 3 OU por 5
                if (numero % 3 == 0 || numero % 5 == 0)
                {
                    lblResultado.Text = "O número é divisível por 3 ou por 5!";
                }
                else
                {
                    lblResultado.Text = "O número não é divisível por 3 nem por 5.";
                }
            }
            else
            {
                lblResultado.Text = "Digite um número inteiro válido.";
            }
        }
    }
}
