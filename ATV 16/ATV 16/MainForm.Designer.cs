/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 21:05
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_16
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblAssinante;
		private System.Windows.Forms.TextBox txtAssinante;
		private System.Windows.Forms.Label lblAssistiu;
		private System.Windows.Forms.TextBox txtAssistiu;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarTemporada;
		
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
			this.lblAssinante = new System.Windows.Forms.Label();
			this.txtAssinante = new System.Windows.Forms.TextBox();
			this.lblAssistiu = new System.Windows.Forms.Label();
			this.txtAssistiu = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarTemporada = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblAssinante
			// 
			this.lblAssinante.Location = new System.Drawing.Point(12, 28);
			this.lblAssinante.Name = "lblAssinante";
			this.lblAssinante.Size = new System.Drawing.Size(199, 23);
			this.lblAssinante.TabIndex = 0;
			this.lblAssinante.Text = "É assinante do serviço? (sim/não):";
			// 
			// txtAssinante
			// 
			this.txtAssinante.Location = new System.Drawing.Point(204, 28);
			this.txtAssinante.Name = "txtAssinante";
			this.txtAssinante.Size = new System.Drawing.Size(100, 20);
			this.txtAssinante.TabIndex = 1;
			// 
			// lblAssistiu
			// 
			this.lblAssistiu.Location = new System.Drawing.Point(5, 89);
			this.lblAssistiu.Name = "lblAssistiu";
			this.lblAssistiu.Size = new System.Drawing.Size(188, 23);
			this.lblAssistiu.TabIndex = 2;
			this.lblAssistiu.Text = "Já assistiu à série anterior? (sim/não):";
			// 
			// txtAssistiu
			// 
			this.txtAssistiu.Location = new System.Drawing.Point(204, 86);
			this.txtAssistiu.Name = "txtAssistiu";
			this.txtAssistiu.Size = new System.Drawing.Size(100, 20);
			this.txtAssistiu.TabIndex = 3;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 157);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(171, 51);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarTemporada
			// 
			this.btnVerificarTemporada.Location = new System.Drawing.Point(168, 211);
			this.btnVerificarTemporada.Name = "btnVerificarTemporada";
			this.btnVerificarTemporada.Size = new System.Drawing.Size(100, 23);
			this.btnVerificarTemporada.TabIndex = 5;
			this.btnVerificarTemporada.Text = "Verificar acesso";
			this.btnVerificarTemporada.UseVisualStyleBackColor = true;
			this.btnVerificarTemporada.Click += new System.EventHandler(this.btnVerificarTemporada_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(452, 261);
			this.Controls.Add(this.btnVerificarTemporada);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtAssistiu);
			this.Controls.Add(this.lblAssistiu);
			this.Controls.Add(this.txtAssinante);
			this.Controls.Add(this.lblAssinante);
			this.Name = "MainForm";
			this.Text = "ATV 16";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
