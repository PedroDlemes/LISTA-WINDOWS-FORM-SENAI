
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_21
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarUsuario_Click(object sender, EventArgs e)
        {
            string nome;

            // pega o nome digitado e remove espaços extras
            nome = txtNome.Text.Trim();

            // verifica se o nome é Wilson ou Gloria
            if (nome == "Pedro" || nome == "Paulinho")
            {
                lblResultado.Text = "Olá, bem-vindo(a) de volta!";
            }
            else
            {
                lblResultado.Text = "Usuário não reconhecido.";
            }
        }
    }
}
