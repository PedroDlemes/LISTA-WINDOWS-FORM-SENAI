
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace ATV_14
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarCompra_Click(object sender, EventArgs e)
        {
            string desejo, dinheiro;

            // pega respostas e normaliza (evita erro com maiúscula/minúscula)
            desejo = txtDesejoCarro.Text.ToLower();
            dinheiro = txtDinheiro.Text.ToLower();

            // verifica as duas condições ao mesmo tempo
            if (desejo == "sim" && dinheiro == "sim")
            {
                lblResultado.Text = "Parabéns, você pode comprar um carro novo!";
            }
            else
            {
                lblResultado.Text = "Você não pode comprar um carro novo.";
            }
        }
    }
}