
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_23
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarClube_Click(object sender, EventArgs e)
        {
            string resposta;

            // pega a resposta digitada e transforma em minúscula
            resposta = txtMembroAtivo.Text.ToLower();

            // se a resposta for negativa
            if (resposta == "não" || resposta == "nao")
            {
                lblResultado.Text = "Por favor, atualize sua inscrição para continuar usufruindo dos benefícios do clube.";
            }
            else
            {
                lblResultado.Text = "Inscrição ativa. Você pode continuar usando os benefícios do clube.";
            }
        }
    }
}
