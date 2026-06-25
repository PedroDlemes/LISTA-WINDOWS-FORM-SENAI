using System;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent(); // Inicializa os componentes do formulário
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            int numero; // Variável que vai guardar o número digitado

            // Tenta converter o texto do TextBox em número inteiro
            if (int.TryParse(txtNumero.Text, out numero))
            {
                // Verifica se o número é par
                if (numero % 2 == 0)
                {
                    lblResultado.Text = "Resultado: O número " + numero + " é PAR.";
                }
                else
                {
                    // Caso contrário, é ímpar
                    lblResultado.Text = "Resultado: O número " + numero + " é ÍMPAR.";
                }
            }
            else
            {
                // Caso o usuário não digite um número válido
                lblResultado.Text = "Resultado: Digite um número inteiro válido.";
            }
        }
    }
}