/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 19:36
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_11
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblValorA;
		private System.Windows.Forms.TextBox txtValorA;
		private System.Windows.Forms.Label lblValorB;
		private System.Windows.Forms.TextBox txtValorB;
		private System.Windows.Forms.Label lblValorC;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.TextBox txtValorC;
		private System.Windows.Forms.Button btnCalcularEquacao;
		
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
			this.lblValorA = new System.Windows.Forms.Label();
			this.txtValorA = new System.Windows.Forms.TextBox();
			this.lblValorB = new System.Windows.Forms.Label();
			this.txtValorB = new System.Windows.Forms.TextBox();
			this.lblValorC = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.txtValorC = new System.Windows.Forms.TextBox();
			this.btnCalcularEquacao = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblValorA
			// 
			this.lblValorA.Location = new System.Drawing.Point(28, 65);
			this.lblValorA.Name = "lblValorA";
			this.lblValorA.Size = new System.Drawing.Size(100, 23);
			this.lblValorA.TabIndex = 0;
			this.lblValorA.Text = "Valor de A:";
			// 
			// txtValorA
			// 
			this.txtValorA.Location = new System.Drawing.Point(170, 65);
			this.txtValorA.Name = "txtValorA";
			this.txtValorA.Size = new System.Drawing.Size(100, 20);
			this.txtValorA.TabIndex = 1;
			// 
			// lblValorB
			// 
			this.lblValorB.Location = new System.Drawing.Point(28, 115);
			this.lblValorB.Name = "lblValorB";
			this.lblValorB.Size = new System.Drawing.Size(100, 23);
			this.lblValorB.TabIndex = 2;
			this.lblValorB.Text = "Valor de B:";
			// 
			// txtValorB
			// 
			this.txtValorB.Location = new System.Drawing.Point(170, 115);
			this.txtValorB.Name = "txtValorB";
			this.txtValorB.Size = new System.Drawing.Size(100, 20);
			this.txtValorB.TabIndex = 3;
			// 
			// lblValorC
			// 
			this.lblValorC.Location = new System.Drawing.Point(28, 168);
			this.lblValorC.Name = "lblValorC";
			this.lblValorC.Size = new System.Drawing.Size(100, 23);
			this.lblValorC.TabIndex = 4;
			this.lblValorC.Text = "Valor de C:";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(28, 232);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(100, 23);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado:";
			// 
			// txtValorC
			// 
			this.txtValorC.Location = new System.Drawing.Point(170, 170);
			this.txtValorC.Name = "txtValorC";
			this.txtValorC.Size = new System.Drawing.Size(100, 20);
			this.txtValorC.TabIndex = 6;
			// 
			// btnCalcularEquacao
			// 
			this.btnCalcularEquacao.Location = new System.Drawing.Point(246, 309);
			this.btnCalcularEquacao.Name = "btnCalcularEquacao";
			this.btnCalcularEquacao.Size = new System.Drawing.Size(111, 23);
			this.btnCalcularEquacao.TabIndex = 7;
			this.btnCalcularEquacao.Text = "Calcular Raizes";
			this.btnCalcularEquacao.UseVisualStyleBackColor = true;
			this.btnCalcularEquacao.Click += new System.EventHandler(this.btnCalcularEquacao_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(622, 528);
			this.Controls.Add(this.btnCalcularEquacao);
			this.Controls.Add(this.txtValorC);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblValorC);
			this.Controls.Add(this.txtValorB);
			this.Controls.Add(this.lblValorB);
			this.Controls.Add(this.txtValorA);
			this.Controls.Add(this.lblValorA);
			this.Name = "MainForm";
			this.Text = "ATV 11";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
