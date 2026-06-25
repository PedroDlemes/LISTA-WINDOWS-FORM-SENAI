/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 20:03
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_13
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.Label lblCarteira;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.TextBox txtCarteira;
		private System.Windows.Forms.Button btnVerificarDirecao;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblIdade = new System.Windows.Forms.Label();
			this.lblCarteira = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.txtCarteira = new System.Windows.Forms.TextBox();
			this.btnVerificarDirecao = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(12, 54);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 0;
			this.lblIdade.Text = "Idade:";
			// 
			// lblCarteira
			// 
			this.lblCarteira.Location = new System.Drawing.Point(12, 91);
			this.lblCarteira.Name = "lblCarteira";
			this.lblCarteira.Size = new System.Drawing.Size(197, 26);
			this.lblCarteira.TabIndex = 1;
			this.lblCarteira.Text = "Possui carteira de motorista? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(22, 178);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(293, 37);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(68, 51);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 3;
			// 
			// txtCarteira
			// 
			this.txtCarteira.Location = new System.Drawing.Point(215, 88);
			this.txtCarteira.Name = "txtCarteira";
			this.txtCarteira.Size = new System.Drawing.Size(100, 20);
			this.txtCarteira.TabIndex = 4;
			// 
			// btnVerificarDirecao
			// 
			this.btnVerificarDirecao.Location = new System.Drawing.Point(203, 251);
			this.btnVerificarDirecao.Name = "btnVerificarDirecao";
			this.btnVerificarDirecao.Size = new System.Drawing.Size(112, 23);
			this.btnVerificarDirecao.TabIndex = 5;
			this.btnVerificarDirecao.Text = "Verificar direção";
			this.btnVerificarDirecao.UseVisualStyleBackColor = true;
			this.btnVerificarDirecao.Click += new System.EventHandler(this.btnVerificarDirecao_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(519, 344);
			this.Controls.Add(this.btnVerificarDirecao);
			this.Controls.Add(this.txtCarteira);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblCarteira);
			this.Controls.Add(this.lblIdade);
			this.Name = "MainForm";
			this.Text = "ATV 13";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
