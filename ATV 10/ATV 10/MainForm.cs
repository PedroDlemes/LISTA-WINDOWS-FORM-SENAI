
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_10
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClassificarCategoria_Click(object sender, EventArgs e)
        {
            int idade;

            // valida idade
            if (int.TryParse(txtIdade.Text, out idade))
            {
                string categoria;

                // verifica faixa etária
                if (idade >= 5 && idade <= 7)
                {
                    categoria = "Infantil A";
                }
                else if (idade >= 8 && idade <= 10)
                {
                    categoria = "Infantil B";
                }
                else if (idade >= 11 && idade <= 13)
                {
                    categoria = "Juvenil A";
                }
                else if (idade >= 14 && idade <= 17)
                {
                    categoria = "Juvenil B";
                }
                else if (idade >= 18)
                {
                    categoria = "Sênior";
                }
                else
                {
                    categoria = "Idade fora das categorias";
                }

                lblResultado.Text = "Categoria: " + categoria;
            }
            else
            {
                lblResultado.Text = "Digite uma idade válida.";
            }
        }
    }
}