
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_8
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnEncontrarMaior_Click(object sender, EventArgs e)
        {
            int n1, n2, n3;

            // valida os 3 números
            if (int.TryParse(txtNumero1.Text, out n1) &&
                int.TryParse(txtNumero2.Text, out n2) &&
                int.TryParse(txtNumero3.Text, out n3))
            {
                int maior;

                // compara os três números
                if (n1 > n2 && n1 > n3)
                {
                    maior = n1;
                }
                else if (n2 > n1 && n2 > n3)
                {
                    maior = n2;
                }
                else
                {
                    maior = n3;
                }

                lblResultado.Text = "Maior número: " + maior;
            }
            else
            {
                lblResultado.Text = "Digite valores válidos nos três campos.";
            }
        }
    }
}