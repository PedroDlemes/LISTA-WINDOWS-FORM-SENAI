/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 19:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_9
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero1;
		private System.Windows.Forms.TextBox txtNumero1;
		private System.Windows.Forms.Label lblNumero2;
		private System.Windows.Forms.TextBox txtNumero2;
		private System.Windows.Forms.TextBox txtNumero3;
		private System.Windows.Forms.Label lblNumero3;
		private System.Windows.Forms.Button btnOrdenarDecrescente;
		private System.Windows.Forms.Label lblResultado;
		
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
			this.lblNumero1 = new System.Windows.Forms.Label();
			this.txtNumero1 = new System.Windows.Forms.TextBox();
			this.lblNumero2 = new System.Windows.Forms.Label();
			this.txtNumero2 = new System.Windows.Forms.TextBox();
			this.txtNumero3 = new System.Windows.Forms.TextBox();
			this.lblNumero3 = new System.Windows.Forms.Label();
			this.btnOrdenarDecrescente = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero1
			// 
			this.lblNumero1.Location = new System.Drawing.Point(31, 75);
			this.lblNumero1.Name = "lblNumero1";
			this.lblNumero1.Size = new System.Drawing.Size(100, 23);
			this.lblNumero1.TabIndex = 0;
			this.lblNumero1.Text = "Numero 1:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(160, 75);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(100, 20);
			this.txtNumero1.TabIndex = 1;
			// 
			// lblNumero2
			// 
			this.lblNumero2.Location = new System.Drawing.Point(31, 115);
			this.lblNumero2.Name = "lblNumero2";
			this.lblNumero2.Size = new System.Drawing.Size(100, 23);
			this.lblNumero2.TabIndex = 2;
			this.lblNumero2.Text = "Numero 2:";
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(160, 117);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(100, 20);
			this.txtNumero2.TabIndex = 3;
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(160, 161);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(100, 20);
			this.txtNumero3.TabIndex = 4;
			// 
			// lblNumero3
			// 
			this.lblNumero3.Location = new System.Drawing.Point(31, 157);
			this.lblNumero3.Name = "lblNumero3";
			this.lblNumero3.Size = new System.Drawing.Size(100, 23);
			this.lblNumero3.TabIndex = 5;
			this.lblNumero3.Text = "Numero 3:";
			// 
			// btnOrdenarDecrescente
			// 
			this.btnOrdenarDecrescente.Location = new System.Drawing.Point(370, 353);
			this.btnOrdenarDecrescente.Name = "btnOrdenarDecrescente";
			this.btnOrdenarDecrescente.Size = new System.Drawing.Size(75, 23);
			this.btnOrdenarDecrescente.TabIndex = 6;
			this.btnOrdenarDecrescente.Text = "Ordenar";
			this.btnOrdenarDecrescente.UseVisualStyleBackColor = true;
			this.btnOrdenarDecrescente.Click += new System.EventHandler(this.btnOrdenarDecrescente_Click);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(31, 247);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(229, 52);
			this.lblResultado.TabIndex = 7;
			this.lblResultado.Text = "Resultado:";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(827, 515);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnOrdenarDecrescente);
			this.Controls.Add(this.lblNumero3);
			this.Controls.Add(this.txtNumero3);
			this.Controls.Add(this.txtNumero2);
			this.Controls.Add(this.lblNumero2);
			this.Controls.Add(this.txtNumero1);
			this.Controls.Add(this.lblNumero1);
			this.Name = "MainForm";
			this.Text = "ATV 9";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
