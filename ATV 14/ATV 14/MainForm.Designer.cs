/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 20:13
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_14
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblDesejoCarro;
		private System.Windows.Forms.TextBox txtDesejoCarro;
		private System.Windows.Forms.Label lblDinheiro;
		private System.Windows.Forms.TextBox txtDinheiro;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarCompra;
		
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
			this.lblDesejoCarro = new System.Windows.Forms.Label();
			this.txtDesejoCarro = new System.Windows.Forms.TextBox();
			this.lblDinheiro = new System.Windows.Forms.Label();
			this.txtDinheiro = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarCompra = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblDesejoCarro
			// 
			this.lblDesejoCarro.Location = new System.Drawing.Point(57, 81);
			this.lblDesejoCarro.Name = "lblDesejoCarro";
			this.lblDesejoCarro.Size = new System.Drawing.Size(209, 23);
			this.lblDesejoCarro.TabIndex = 0;
			this.lblDesejoCarro.Text = "Deseja comprar um carro novo? (sim/não):";
			// 
			// txtDesejoCarro
			// 
			this.txtDesejoCarro.Location = new System.Drawing.Point(281, 81);
			this.txtDesejoCarro.Name = "txtDesejoCarro";
			this.txtDesejoCarro.Size = new System.Drawing.Size(100, 20);
			this.txtDesejoCarro.TabIndex = 1;
			// 
			// lblDinheiro
			// 
			this.lblDinheiro.Location = new System.Drawing.Point(57, 138);
			this.lblDinheiro.Name = "lblDinheiro";
			this.lblDinheiro.Size = new System.Drawing.Size(209, 23);
			this.lblDinheiro.TabIndex = 2;
			this.lblDinheiro.Text = "Tem dinheiro suficiente? (sim/não):";
			// 
			// txtDinheiro
			// 
			this.txtDinheiro.Location = new System.Drawing.Point(281, 138);
			this.txtDinheiro.Name = "txtDinheiro";
			this.txtDinheiro.Size = new System.Drawing.Size(100, 20);
			this.txtDinheiro.TabIndex = 3;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(57, 216);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(209, 64);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarCompra
			// 
			this.btnVerificarCompra.Location = new System.Drawing.Point(306, 294);
			this.btnVerificarCompra.Name = "btnVerificarCompra";
			this.btnVerificarCompra.Size = new System.Drawing.Size(75, 23);
			this.btnVerificarCompra.TabIndex = 5;
			this.btnVerificarCompra.Text = "Verificar";
			this.btnVerificarCompra.UseVisualStyleBackColor = true;
			this.btnVerificarCompra.Click += new System.EventHandler(this.btnVerificarCompra_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(690, 391);
			this.Controls.Add(this.btnVerificarCompra);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtDinheiro);
			this.Controls.Add(this.lblDinheiro);
			this.Controls.Add(this.txtDesejoCarro);
			this.Controls.Add(this.lblDesejoCarro);
			this.Name = "MainForm";
			this.Text = "ATV 14";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
