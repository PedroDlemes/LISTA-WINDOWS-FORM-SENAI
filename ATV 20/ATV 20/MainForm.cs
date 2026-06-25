
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_20
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnConfirmarCompra_Click(object sender, EventArgs e)
        {
            string resposta;

            // Pega a resposta digitada e transforma em minúscula
            resposta = txtRespostaCompra.Text.ToLower();

            // Verifica se a resposta foi "sim" ou "s"
            if (resposta == "sim" || resposta == "s")
            {
                lblResultado.Text = "Obrigado pela compra!";
            }
            else
            {
                lblResultado.Text = "Compra não confirmada.";
            }
        }
    }
}
