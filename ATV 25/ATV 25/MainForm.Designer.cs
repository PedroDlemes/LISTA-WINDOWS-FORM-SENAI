/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_25
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblCancelar;
		private System.Windows.Forms.TextBox txtCancelar;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarCancelamento;
		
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
			this.lblCancelar = new System.Windows.Forms.Label();
			this.txtCancelar = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarCancelamento = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblCancelar
			// 
			this.lblCancelar.BackColor = System.Drawing.Color.Transparent;
			this.lblCancelar.ForeColor = System.Drawing.SystemColors.Control;
			this.lblCancelar.Location = new System.Drawing.Point(12, 28);
			this.lblCancelar.Name = "lblCancelar";
			this.lblCancelar.Size = new System.Drawing.Size(252, 23);
			this.lblCancelar.TabIndex = 0;
			this.lblCancelar.Text = "Você não deseja cancelar a operação? (sim/não):";
			// 
			// txtCancelar
			// 
			this.txtCancelar.Location = new System.Drawing.Point(267, 25);
			this.txtCancelar.Name = "txtCancelar";
			this.txtCancelar.Size = new System.Drawing.Size(100, 20);
			this.txtCancelar.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(12, 88);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(262, 51);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnVerificarCancelamento
			// 
			this.btnVerificarCancelamento.Location = new System.Drawing.Point(129, 179);
			this.btnVerificarCancelamento.Name = "btnVerificarCancelamento";
			this.btnVerificarCancelamento.Size = new System.Drawing.Size(135, 23);
			this.btnVerificarCancelamento.TabIndex = 3;
			this.btnVerificarCancelamento.Text = "Verificar cancelamento";
			this.btnVerificarCancelamento.UseVisualStyleBackColor = true;
			this.btnVerificarCancelamento.Click += new System.EventHandler(this.btnVerificarCancelamento_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.CadetBlue;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(379, 291);
			this.Controls.Add(this.btnVerificarCancelamento);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtCancelar);
			this.Controls.Add(this.lblCancelar);
			this.Name = "MainForm";
			this.Text = "ATV 25";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
