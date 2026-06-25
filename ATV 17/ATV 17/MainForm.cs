
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_17
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnValidarAcesso_Click(object sender, EventArgs e)
        {
            string nome;
            int idade;

            // pega o nome e remove espaços extras
            nome = txtNome.Text.Trim();

            // valida idade
            if (int.TryParse(txtIdade.Text, out idade))
            {
                // verifica nome e idade ao mesmo tempo
                if (nome.Length > 3 && idade >= 18)
                {
                    lblResultado.Text = "Acesso permitido";
                }
                else
                {
                    lblResultado.Text = "Acesso negado";
                }
            }
            else
            {
                lblResultado.Text = "Digite uma idade válida.";
            }
        }
    }
}
