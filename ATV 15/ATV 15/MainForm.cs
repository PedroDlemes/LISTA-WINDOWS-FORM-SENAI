
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_15
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarVaga_Click(object sender, EventArgs e)
        {
            string diploma;
            int idade;

            // pega e normaliza resposta do diploma
            diploma = txtDiploma.Text.ToLower();

            // valida idade
            if (int.TryParse(txtIdade.Text, out idade))
            {
                // verifica se atende os dois requisitos
                if (diploma == "sim" && idade > 21)
                {
                    lblResultado.Text = "Parabéns, você está qualificado para a vaga!";
                }
                else
                {
                    lblResultado.Text = "Você não atende aos requisitos da vaga.";
                }
            }
            else
            {
                lblResultado.Text = "Digite uma idade válida.";
            }
        }
    }
}
