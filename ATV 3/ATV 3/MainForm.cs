using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_3
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVerificarSituacao_Click(object sender, EventArgs e)
        {
            string nome;
            double nota1, nota2, nota3, media;

            // pega o nome do aluno
            nome = txtNome.Text;

            // valida e converte as 3 notas
            if (double.TryParse(txtNota1.Text, out nota1) &&
                double.TryParse(txtNota2.Text, out nota2) &&
                double.TryParse(txtNota3.Text, out nota3))
            {
                // calcula média
                media = (nota1 + nota2 + nota3) / 3;

                // verifica situação do aluno
                if (media >= 7)
                {
                    lblResultado.Text = "Aluno: " + nome +
                                        " | Média: " + media.ToString("F2") +
                                        " | Situação: APROVADO";
                }
                else if (media <= 5)
                {
                    lblResultado.Text = "Aluno: " + nome +
                                        " | Média: " + media.ToString("F2") +
                                        " | Situação: REPROVADO";
                }
                else
                {
                    lblResultado.Text = "Aluno: " + nome +
                                        " | Média: " + media.ToString("F2") +
                                        " | Situação: RECUPERAÇÃO";
                }
            }
            else
            {
                // caso alguma nota esteja inválida
                lblResultado.Text = "Digite notas válidas em todos os campos.";
            }
        }
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void TxtNomeTextChanged(object sender, EventArgs e)
		{
	
		}
    }
}