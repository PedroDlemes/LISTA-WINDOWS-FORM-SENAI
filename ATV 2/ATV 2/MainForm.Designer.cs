/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 17:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_2
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label lblNota1;
		private System.Windows.Forms.TextBox txtNota1;
		private System.Windows.Forms.Label lblNota2;
		private System.Windows.Forms.TextBox txtNota2;
		private System.Windows.Forms.Label lblNota3;
		private System.Windows.Forms.TextBox txtNota3;
		private System.Windows.Forms.Button btnCalcularMedia;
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
			this.lblNome = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.lblNota1 = new System.Windows.Forms.Label();
			this.txtNota1 = new System.Windows.Forms.TextBox();
			this.lblNota2 = new System.Windows.Forms.Label();
			this.txtNota2 = new System.Windows.Forms.TextBox();
			this.lblNota3 = new System.Windows.Forms.Label();
			this.txtNota3 = new System.Windows.Forms.TextBox();
			this.btnCalcularMedia = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.BackColor = System.Drawing.Color.Transparent;
			this.lblNome.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNome.Location = new System.Drawing.Point(12, 29);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Nome do aluno:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(92, 26);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 20);
			this.txtNome.TabIndex = 1;
			// 
			// lblNota1
			// 
			this.lblNota1.BackColor = System.Drawing.Color.Transparent;
			this.lblNota1.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNota1.Location = new System.Drawing.Point(12, 85);
			this.lblNota1.Name = "lblNota1";
			this.lblNota1.Size = new System.Drawing.Size(100, 23);
			this.lblNota1.TabIndex = 2;
			this.lblNota1.Text = "Nota 1";
			// 
			// txtNota1
			// 
			this.txtNota1.Location = new System.Drawing.Point(71, 85);
			this.txtNota1.Name = "txtNota1";
			this.txtNota1.Size = new System.Drawing.Size(100, 20);
			this.txtNota1.TabIndex = 3;
			// 
			// lblNota2
			// 
			this.lblNota2.BackColor = System.Drawing.Color.Transparent;
			this.lblNota2.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNota2.Location = new System.Drawing.Point(12, 127);
			this.lblNota2.Name = "lblNota2";
			this.lblNota2.Size = new System.Drawing.Size(100, 23);
			this.lblNota2.TabIndex = 4;
			this.lblNota2.Text = "Nota 2";
			// 
			// txtNota2
			// 
			this.txtNota2.Location = new System.Drawing.Point(71, 127);
			this.txtNota2.Name = "txtNota2";
			this.txtNota2.Size = new System.Drawing.Size(100, 20);
			this.txtNota2.TabIndex = 5;
			// 
			// lblNota3
			// 
			this.lblNota3.BackColor = System.Drawing.Color.Transparent;
			this.lblNota3.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNota3.Location = new System.Drawing.Point(12, 161);
			this.lblNota3.Name = "lblNota3";
			this.lblNota3.Size = new System.Drawing.Size(100, 23);
			this.lblNota3.TabIndex = 6;
			this.lblNota3.Text = "Nota 3";
			// 
			// txtNota3
			// 
			this.txtNota3.Location = new System.Drawing.Point(71, 161);
			this.txtNota3.Name = "txtNota3";
			this.txtNota3.Size = new System.Drawing.Size(100, 20);
			this.txtNota3.TabIndex = 7;
			// 
			// btnCalcularMedia
			// 
			this.btnCalcularMedia.Location = new System.Drawing.Point(284, 293);
			this.btnCalcularMedia.Name = "btnCalcularMedia";
			this.btnCalcularMedia.Size = new System.Drawing.Size(75, 23);
			this.btnCalcularMedia.TabIndex = 8;
			this.btnCalcularMedia.Text = "Calcular Media";
			this.btnCalcularMedia.UseVisualStyleBackColor = true;
			this.btnCalcularMedia.Click += new System.EventHandler(this.btnCalcularMedia_Click);
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.Color.White;
			this.lblResultado.Location = new System.Drawing.Point(12, 210);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(212, 30);
			this.lblResultado.TabIndex = 9;
			this.lblResultado.Text = "Resultado:";
			this.lblResultado.Click += new System.EventHandler(this.btnCalcularMedia_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(633, 418);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnCalcularMedia);
			this.Controls.Add(this.txtNota3);
			this.Controls.Add(this.lblNota3);
			this.Controls.Add(this.txtNota2);
			this.Controls.Add(this.lblNota2);
			this.Controls.Add(this.txtNota1);
			this.Controls.Add(this.lblNota1);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Name = "MainForm";
			this.Text = "ATV 2";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
