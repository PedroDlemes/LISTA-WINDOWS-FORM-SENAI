/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:07
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_24
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblPalavra;
		private System.Windows.Forms.TextBox txtPalavra;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarPalavra;
		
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
			this.lblPalavra = new System.Windows.Forms.Label();
			this.txtPalavra = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarPalavra = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblPalavra
			// 
			this.lblPalavra.BackColor = System.Drawing.Color.Transparent;
			this.lblPalavra.ForeColor = System.Drawing.SystemColors.Control;
			this.lblPalavra.Location = new System.Drawing.Point(13, 43);
			this.lblPalavra.Name = "lblPalavra";
			this.lblPalavra.Size = new System.Drawing.Size(100, 23);
			this.lblPalavra.TabIndex = 0;
			this.lblPalavra.Text = "Digite uma palavra:";
			// 
			// txtPalavra
			// 
			this.txtPalavra.Location = new System.Drawing.Point(120, 43);
			this.txtPalavra.Name = "txtPalavra";
			this.txtPalavra.Size = new System.Drawing.Size(100, 20);
			this.txtPalavra.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(13, 97);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(207, 77);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarPalavra
			// 
			this.btnVerificarPalavra.Location = new System.Drawing.Point(120, 177);
			this.btnVerificarPalavra.Name = "btnVerificarPalavra";
			this.btnVerificarPalavra.Size = new System.Drawing.Size(100, 23);
			this.btnVerificarPalavra.TabIndex = 3;
			this.btnVerificarPalavra.Text = "Verificar palavra";
			this.btnVerificarPalavra.UseVisualStyleBackColor = true;
			this.btnVerificarPalavra.Click += new System.EventHandler(this.btnVerificarPalavra_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(425, 385);
			this.Controls.Add(this.btnVerificarPalavra);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtPalavra);
			this.Controls.Add(this.lblPalavra);
			this.Name = "MainForm";
			this.Text = "ATV 24";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
