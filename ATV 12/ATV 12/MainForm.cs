
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_12
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            int numero;

            // valida entrada
            if (int.TryParse(txtNumero.Text, out numero))
            {
                // verifica par ou ímpar
                if (numero % 2 == 0)
                {
                    lblResultado.Text = "Resultado: O número é PAR.";
                }
                else
                {
                    lblResultado.Text = "Resultado: O número é ÍMPAR.";
                }
            }
            else
            {
                lblResultado.Text = "Digite um número inteiro válido.";
            }
        }
    }
}
