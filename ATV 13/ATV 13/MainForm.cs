
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_13
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarDirecao_Click(object sender, EventArgs e)
        {
            int idade;
            string carteira;

            // valida idade
            if (int.TryParse(txtIdade.Text, out idade))
            {
                // pega resposta da carteira
                carteira = txtCarteira.Text.ToLower();

                // verifica condição (idade + carteira)
                if (idade >= 18 && carteira == "sim")
                {
                    lblResultado.Text = "Você pode dirigir.";
                }
                else
                {
                    lblResultado.Text = "Você NÃO pode dirigir.";
                }
            }
            else
            {
                lblResultado.Text = "Digite uma idade válida.";
            }
   
	
		}
    }
}
