/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 21:11
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_17
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnValidarAcesso;
		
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
			this.lblIdade = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnValidarAcesso = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.Location = new System.Drawing.Point(12, 37);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(57, 34);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 20);
			this.txtNome.TabIndex = 1;
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(12, 91);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 2;
			this.lblIdade.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(57, 88);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 3;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 162);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(194, 57);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnValidarAcesso
			// 
			this.btnValidarAcesso.Location = new System.Drawing.Point(152, 236);
			this.btnValidarAcesso.Name = "btnValidarAcesso";
			this.btnValidarAcesso.Size = new System.Drawing.Size(110, 23);
			this.btnValidarAcesso.TabIndex = 5;
			this.btnValidarAcesso.Text = "Validar acesso";
			this.btnValidarAcesso.UseVisualStyleBackColor = true;
			this.btnValidarAcesso.Click += new System.EventHandler(this.btnValidarAcesso_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(414, 343);
			this.Controls.Add(this.btnValidarAcesso);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Name = "MainForm";
			this.Text = "ATV 17";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
