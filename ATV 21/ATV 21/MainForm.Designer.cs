/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 21:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_21
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarUsuario;
		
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
			this.lblNome = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarUsuario = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.Location = new System.Drawing.Point(13, 78);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Digite seu nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(134, 78);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 20);
			this.txtNome.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(13, 147);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(160, 23);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarUsuario
			// 
			this.btnVerificarUsuario.Location = new System.Drawing.Point(148, 202);
			this.btnVerificarUsuario.Name = "btnVerificarUsuario";
			this.btnVerificarUsuario.Size = new System.Drawing.Size(108, 23);
			this.btnVerificarUsuario.TabIndex = 3;
			this.btnVerificarUsuario.Text = "Verificar Usuario";
			this.btnVerificarUsuario.UseVisualStyleBackColor = true;
			this.btnVerificarUsuario.Click += new System.EventHandler(this.btnVerificarUsuario_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(449, 379);
			this.Controls.Add(this.btnVerificarUsuario);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Name = "MainForm";
			this.Text = "ATV 21";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
