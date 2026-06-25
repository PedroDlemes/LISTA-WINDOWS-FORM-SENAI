/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 19:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_10
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Button btnClassificarCategoria;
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
			this.lblIdade = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.btnClassificarCategoria = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(37, 54);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 0;
			this.lblIdade.Text = "Idade do Narrador:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(143, 51);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 1;
			// 
			// btnClassificarCategoria
			// 
			this.btnClassificarCategoria.Location = new System.Drawing.Point(143, 206);
			this.btnClassificarCategoria.Name = "btnClassificarCategoria";
			this.btnClassificarCategoria.Size = new System.Drawing.Size(118, 23);
			this.btnClassificarCategoria.TabIndex = 2;
			this.btnClassificarCategoria.Text = "Classificar categoria";
			this.btnClassificarCategoria.UseVisualStyleBackColor = true;
			this.btnClassificarCategoria.Click += new System.EventHandler(this.btnClassificarCategoria_Click);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(37, 108);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(207, 71);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(463, 338);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnClassificarCategoria);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Name = "MainForm";
			this.Text = "ATV 10";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
