/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 18:53
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_8
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero1;
		private System.Windows.Forms.Label lblNumero2;
		private System.Windows.Forms.TextBox txtNumero2;
		private System.Windows.Forms.Label lblNumero3;
		private System.Windows.Forms.TextBox txtNumero3;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnEncontrarMaior;
		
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
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtNumero1 = new System.Windows.Forms.TextBox();
			this.lblNumero2 = new System.Windows.Forms.Label();
			this.txtNumero2 = new System.Windows.Forms.TextBox();
			this.lblNumero3 = new System.Windows.Forms.Label();
			this.txtNumero3 = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnEncontrarMaior = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.Location = new System.Drawing.Point(26, 31);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(100, 23);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Numero 1:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(142, 31);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(100, 20);
			this.txtNumero1.TabIndex = 1;
			// 
			// lblNumero2
			// 
			this.lblNumero2.Location = new System.Drawing.Point(26, 77);
			this.lblNumero2.Name = "lblNumero2";
			this.lblNumero2.Size = new System.Drawing.Size(100, 23);
			this.lblNumero2.TabIndex = 2;
			this.lblNumero2.Text = "Numero 2:";
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(142, 79);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(100, 20);
			this.txtNumero2.TabIndex = 3;
			// 
			// lblNumero3
			// 
			this.lblNumero3.Location = new System.Drawing.Point(26, 124);
			this.lblNumero3.Name = "lblNumero3";
			this.lblNumero3.Size = new System.Drawing.Size(100, 23);
			this.lblNumero3.TabIndex = 4;
			this.lblNumero3.Text = "Numero 3:";
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(142, 126);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(100, 20);
			this.txtNumero3.TabIndex = 5;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(26, 178);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(100, 23);
			this.lblResultado.TabIndex = 6;
			this.lblResultado.Text = "Encontrar Numero:";
			// 
			// btnEncontrarMaior
			// 
			this.btnEncontrarMaior.Location = new System.Drawing.Point(336, 234);
			this.btnEncontrarMaior.Name = "btnEncontrarMaior";
			this.btnEncontrarMaior.Size = new System.Drawing.Size(118, 23);
			this.btnEncontrarMaior.TabIndex = 7;
			this.btnEncontrarMaior.Text = "Encontrar Maior";
			this.btnEncontrarMaior.UseVisualStyleBackColor = true;
			this.btnEncontrarMaior.Click += new System.EventHandler(this.btnEncontrarMaior_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(761, 357);
			this.Controls.Add(this.btnEncontrarMaior);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtNumero3);
			this.Controls.Add(this.lblNumero3);
			this.Controls.Add(this.txtNumero2);
			this.Controls.Add(this.lblNumero2);
			this.Controls.Add(this.txtNumero1);
			this.Controls.Add(this.lblNumero);
			this.Name = "MainForm";
			this.Text = "ATV 8";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
