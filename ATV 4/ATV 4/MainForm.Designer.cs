/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 18:08
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_4
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnVerificarMetade;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnVerificarMetade = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.BackColor = System.Drawing.Color.Transparent;
			this.lblNumero.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNumero.Location = new System.Drawing.Point(12, 103);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(100, 23);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite o Numero:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(118, 106);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(100, 20);
			this.txtNumero.TabIndex = 1;
			// 
			// btnVerificarMetade
			// 
			this.btnVerificarMetade.Location = new System.Drawing.Point(197, 297);
			this.btnVerificarMetade.Name = "btnVerificarMetade";
			this.btnVerificarMetade.Size = new System.Drawing.Size(75, 23);
			this.btnVerificarMetade.TabIndex = 2;
			this.btnVerificarMetade.Text = "Verificar";
			this.btnVerificarMetade.UseVisualStyleBackColor = true;
			this.btnVerificarMetade.Click += new System.EventHandler(this.btnVerificarMetade_Click);
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(23, 188);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(386, 45);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(501, 389);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarMetade);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Name = "MainForm";
			this.Text = "ATV 4";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
