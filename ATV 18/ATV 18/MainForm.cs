
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_18
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPrepararCafe_Click(object sender, EventArgs e)
        {
            string acucar, leite;

            // pega respostas e normaliza (evita erro de maiúsculas/minúsculas)
            acucar = txtAcucar.Text.ToLower();
            leite = txtLeite.Text.ToLower();

            // verifica se pelo menos UM adicional foi escolhido
            if (acucar == "sim" || leite == "sim")
            {
                lblResultado.Text = "Café com adicional preparado!";
            }
            else
            {
                lblResultado.Text = "Café sem adicionais preparado.";
            }
        }
    }
}