/*
 * Created by SharpDevelop.
 * User: palgu
 * Date: 24/06/2026
 * Time: 20:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_15
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblDiploma;
		private System.Windows.Forms.TextBox txtDiploma;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarVaga;
		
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
			this.lblDiploma = new System.Windows.Forms.Label();
			this.txtDiploma = new System.Windows.Forms.TextBox();
			this.lblIdade = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarVaga = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblDiploma
			// 
			this.lblDiploma.Location = new System.Drawing.Point(36, 93);
			this.lblDiploma.Name = "lblDiploma";
			this.lblDiploma.Size = new System.Drawing.Size(225, 23);
			this.lblDiploma.TabIndex = 0;
			this.lblDiploma.Text = "Possui diploma de ensino superior? (sim/não):";
			// 
			// txtDiploma
			// 
			this.txtDiploma.Location = new System.Drawing.Point(267, 90);
			this.txtDiploma.Name = "txtDiploma";
			this.txtDiploma.Size = new System.Drawing.Size(100, 20);
			this.txtDiploma.TabIndex = 1;
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(36, 150);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 2;
			this.lblIdade.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(79, 147);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 3;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(36, 230);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(184, 77);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.Text = "Resultado";
			// 
			// btnVerificarVaga
			// 
			this.btnVerificarVaga.Location = new System.Drawing.Point(292, 284);
			this.btnVerificarVaga.Name = "btnVerificarVaga";
			this.btnVerificarVaga.Size = new System.Drawing.Size(130, 23);
			this.btnVerificarVaga.TabIndex = 5;
			this.btnVerificarVaga.Text = "Verificar qualificação";
			this.btnVerificarVaga.UseVisualStyleBackColor = true;
			this.btnVerificarVaga.Click += new System.EventHandler(this.btnVerificarVaga_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(711, 485);
			this.Controls.Add(this.btnVerificarVaga);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.txtDiploma);
			this.Controls.Add(this.lblDiploma);
			this.Name = "MainForm";
			this.Text = "ATV 15";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
