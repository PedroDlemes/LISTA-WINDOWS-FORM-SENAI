
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_7
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarDivisores_Click(object sender, EventArgs e)
        {
            int numero;
            string resultado = "Resultado: ";

            // valida entrada
            if (int.TryParse(txtNumero.Text, out numero))
            {
                bool encontrou = false;

                // verifica divisibilidade por 10
                if (numero % 10 == 0)
                {
                    resultado += "Divisível por 10. ";
                    encontrou = true;
                }

                // verifica divisibilidade por 5
                if (numero % 5 == 0)
                {
                    resultado += "Divisível por 5. ";
                    encontrou = true;
                }

                // verifica divisibilidade por 2
                if (numero % 2 == 0)
                {
                    resultado += "Divisível por 2. ";
                    encontrou = true;
                }

                // se não for divisível por nenhum
                if (!encontrou)
                {
                    resultado = "Resultado: O número não é divisível por 10, 5 ou 2.";
                }

                lblResultado.Text = resultado;
            }
            else
            {
                lblResultado.Text = "Resultado: Digite um número inteiro válido.";
            }
        }
    }
}
