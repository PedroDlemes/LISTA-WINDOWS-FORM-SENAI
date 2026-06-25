
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace ATV_25
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarCancelamento_Click(object sender, EventArgs e)
        {
            string resposta;

            // pega a resposta digitada e transforma em minúscula
            resposta = txtCancelar.Text.ToLower();

            // se a resposta for negativa
            if (resposta == "não" || resposta == "nao")
            {
                lblResultado.Text = "Por favor, confirme o cancelamento da operação.";
            }
            else
            {
                lblResultado.Text = "Operação mantida.";
            }
        }
    }
}