
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_6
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

            // tenta converter o número digitado
            if (int.TryParse(txtNumero.Text, out numero))
            {
                // verifica se é divisível por 3 E por 7 ao mesmo tempo
                if (numero % 3 == 0 && numero % 7 == 0)
                {
                    lblResultado.Text = "Resultado: O número é divisível por 3 e por 7.";
                }
                else
                {
                    lblResultado.Text = "Resultado: O número NÃO é divisível por 3 e por 7 ao mesmo tempo.";
                }
            }
            else
            {
                lblResultado.Text = "Resultado: Digite um número inteiro válido.";
            }
        }
    }
}
