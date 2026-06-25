
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_24
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarPalavra_Click(object sender, EventArgs e)
        {
            string palavra;

            // pega o texto digitado e remove espaços extras
            palavra = txtPalavra.Text.Trim();

            // verifica se a palavra não está vazia
            if (palavra != "")
            {
                lblResultado.Text = "A palavra não está vazia";
            }
            else
            {
                lblResultado.Text = "Digite uma palavra.";
            }
        }
    }
}