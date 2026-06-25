
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ATV_22
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		private void  btnValidarNumero_click(object sender, EventArgs e)
		{
			int numero;
			
			// valida se o valor digitado e um numero inteiro
			
			
			if(int.TryParse(txtNumero.Text, out numero))
			{
			
			{
				
				// verificar se o numero e maior que 10 ou menos que 0
				if (numero > 10 || numero < 0)
				{
					
					
					
					
					lblResultado.Text = "Numero invalido";
				}
				else
				{
					lblResultado.Text = "numero dentro da faixa permitida.";
				}
			}
			
			}
		}
	}
}
			