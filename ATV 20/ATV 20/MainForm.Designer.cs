/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 21:40
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_20
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblRespostaCompra;
		private System.Windows.Forms.TextBox txtRespostaCompra;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnConfirmarCompra;
		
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
			this.lblRespostaCompra = new System.Windows.Forms.Label();
			this.txtRespostaCompra = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnConfirmarCompra = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblRespostaCompra
			// 
			this.lblRespostaCompra.Location = new System.Drawing.Point(12, 41);
			this.lblRespostaCompra.Name = "lblRespostaCompra";
			this.lblRespostaCompra.Size = new System.Drawing.Size(209, 23);
			this.lblRespostaCompra.TabIndex = 0;
			this.lblRespostaCompra.Text = "Deseja comprar o produto? (sim/s/não):";
			// 
			// txtRespostaCompra
			// 
			this.txtRespostaCompra.Location = new System.Drawing.Point(227, 38);
			this.txtRespostaCompra.Name = "txtRespostaCompra";
			this.txtRespostaCompra.Size = new System.Drawing.Size(100, 20);
			this.txtRespostaCompra.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 113);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(209, 58);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnConfirmarCompra
			// 
			this.btnConfirmarCompra.Location = new System.Drawing.Point(198, 192);
			this.btnConfirmarCompra.Name = "btnConfirmarCompra";
			this.btnConfirmarCompra.Size = new System.Drawing.Size(119, 23);
			this.btnConfirmarCompra.TabIndex = 3;
			this.btnConfirmarCompra.Text = "Confirmar compra";
			this.btnConfirmarCompra.UseVisualStyleBackColor = true;
			this.btnConfirmarCompra.Click += new System.EventHandler(this.btnConfirmarCompra_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(492, 301);
			this.Controls.Add(this.btnConfirmarCompra);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtRespostaCompra);
			this.Controls.Add(this.lblRespostaCompra);
			this.Name = "MainForm";
			this.Text = "ATV 20";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
