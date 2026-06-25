
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCalcularMedia_Click(object sender, EventArgs e)
        {
            string nome; // guarda o nome do aluno
            double nota1, nota2, nota3, media;

            // pega o nome digitado
            nome = txtNome.Text;

            // tenta converter as notas para número
            if (double.TryParse(txtNota1.Text, out nota1) &&
                double.TryParse(txtNota2.Text, out nota2) &&
                double.TryParse(txtNota3.Text, out nota3))
            {
                // calcula a média das 3 notas
                media = (nota1 + nota2 + nota3) / 3;

                // verifica se foi aprovado ou reprovado
                if (media >= 7)
                {
                    lblResultado.Text = "Aluno: " + nome +
                                        " | Média: " + media.ToString("F2") +
                                        " | Situação: APROVADO";
                }
                else
                {
                    lblResultado.Text = "Aluno: " + nome +
                                        " | Média: " + media.ToString("F2") +
                                        " | Situação: REPROVADO";
                }
            }
            else
            {
                // caso alguma nota esteja inválida
                lblResultado.Text = "Digite notas válidas em todos os campos.";
            }
        
	
		}
    }
}