
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_9
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnOrdenarDecrescente_Click(object sender, EventArgs e)
        {
            int n1, n2, n3;

            // valida os 3 números
            if (int.TryParse(txtNumero1.Text, out n1) &&
                int.TryParse(txtNumero2.Text, out n2) &&
                int.TryParse(txtNumero3.Text, out n3))
            {
                string resultado;

                // lógica de ordenação decrescente
                if (n1 >= n2 && n1 >= n3)
                {
                    if (n2 >= n3)
                        resultado = n1 + " > " + n2 + " > " + n3;
                    else
                        resultado = n1 + " > " + n3 + " > " + n2;
                }
                else if (n2 >= n1 && n2 >= n3)
                {
                    if (n1 >= n3)
                        resultado = n2 + " > " + n1 + " > " + n3;
                    else
                        resultado = n2 + " > " + n3 + " > " + n1;
                }
                else
                {
                    if (n1 >= n2)
                        resultado = n3 + " > " + n1 + " > " + n2;
                    else
                        resultado = n3 + " > " + n2 + " > " + n1;
                }

                lblResultado.Text = "Ordem decrescente: " + resultado;
            }
            else
            {
                lblResultado.Text = "Digite valores válidos nos três campos.";
            }
        }
    }
}