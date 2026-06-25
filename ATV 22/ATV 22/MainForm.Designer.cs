/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 08:29
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ATV_22
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnValidarNumero;
		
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
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnValidarNumero = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.BackColor = System.Drawing.Color.Transparent;
			this.lblNumero.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNumero.Location = new System.Drawing.Point(27, 58);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(100, 23);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite o Numero:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(120, 55);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(100, 20);
			this.txtNumero.TabIndex = 1;
			// 
			// lblResultado
			// 
			this.lblResultado.BackColor = System.Drawing.Color.Transparent;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(27, 108);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(175, 45);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado:";
			// 
			// btnValidarNumero
			// 
			this.btnValidarNumero.Location = new System.Drawing.Point(120, 181);
			this.btnValidarNumero.Name = "btnValidarNumero";
			this.btnValidarNumero.Size = new System.Drawing.Size(100, 23);
			this.btnValidarNumero.TabIndex = 3;
			this.btnValidarNumero.Text = "Validar Numero";
			this.btnValidarNumero.UseVisualStyleBackColor = true;
			this.btnValidarNumero.Click += new System.EventHandler(this.btnValidarNumero_click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(370, 321);
			this.Controls.Add(this.btnValidarNumero);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Name = "MainForm";
			this.Text = "ATV 22";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
