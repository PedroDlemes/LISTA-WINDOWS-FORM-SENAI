
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_16
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarTemporada_Click(object sender, EventArgs e)
        {
            string assinante, assistiu;

            // pega respostas e normaliza (evita erro com maiúsculas/minúsculas)
            assinante = txtAssinante.Text.ToLower();
            assistiu = txtAssistiu.Text.ToLower();

            // verifica as duas condições ao mesmo tempo
            if (assinante == "sim" && assistiu == "sim")
            {
                lblResultado.Text = "Ótimo, agora você pode assistir à nova temporada!";
            }
            else
            {
                lblResultado.Text = "Você não tem acesso à nova temporada.";
            }
        }
    }
}