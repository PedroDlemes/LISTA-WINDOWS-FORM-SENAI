/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_23
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblMembroAtivo;
		private System.Windows.Forms.TextBox txtMembroAtivo;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarClube;
		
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
			this.lblMembroAtivo = new System.Windows.Forms.Label();
			this.txtMembroAtivo = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarClube = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblMembroAtivo
			// 
			this.lblMembroAtivo.BackColor = System.Drawing.Color.Transparent;
			this.lblMembroAtivo.ForeColor = System.Drawing.SystemColors.Control;
			this.lblMembroAtivo.Location = new System.Drawing.Point(3, 44);
			this.lblMembroAtivo.Name = "lblMembroAtivo";
			this.lblMembroAtivo.Size = new System.Drawing.Size(217, 23);
			this.lblMembroAtivo.TabIndex = 0;
			this.lblMembroAtivo.Text = "Você não é um membro inativo? (sim/não):";
			// 
			// txtMembroAtivo
			// 
			this.txtMembroAtivo.Location = new System.Drawing.Point(216, 41);
			this.txtMembroAtivo.Name = "txtMembroAtivo";
			this.txtMembroAtivo.Size = new System.Drawing.Size(100, 20);
			this.txtMembroAtivo.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(3, 98);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(313, 37);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarClube
			// 
			this.btnVerificarClube.Location = new System.Drawing.Point(120, 177);
			this.btnVerificarClube.Name = "btnVerificarClube";
			this.btnVerificarClube.Size = new System.Drawing.Size(100, 23);
			this.btnVerificarClube.TabIndex = 3;
			this.btnVerificarClube.Text = "Verificar inscrição";
			this.btnVerificarClube.UseVisualStyleBackColor = true;
			this.btnVerificarClube.Click += new System.EventHandler(this.btnVerificarClube_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(390, 306);
			this.Controls.Add(this.btnVerificarClube);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtMembroAtivo);
			this.Controls.Add(this.lblMembroAtivo);
			this.Name = "MainForm";
			this.Text = "ATV 23";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
