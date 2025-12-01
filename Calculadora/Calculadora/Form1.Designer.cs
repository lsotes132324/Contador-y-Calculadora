namespace Calculadora
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textoNum1 = new System.Windows.Forms.TextBox();
            this.textoNum2 = new System.Windows.Forms.TextBox();
            this.botonSumar = new System.Windows.Forms.Button();
            this.botonRestar = new System.Windows.Forms.Button();
            this.botonMultiplicar = new System.Windows.Forms.Button();
            this.botonDividir = new System.Windows.Forms.Button();
            this.labelResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textoNum1
            // 
            this.textoNum1.Location = new System.Drawing.Point(277, 56);
            this.textoNum1.Name = "textoNum1";
            this.textoNum1.Size = new System.Drawing.Size(100, 20);
            this.textoNum1.TabIndex = 0;
            this.textoNum1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textoNum2
            // 
            this.textoNum2.Location = new System.Drawing.Point(440, 55);
            this.textoNum2.Name = "textoNum2";
            this.textoNum2.Size = new System.Drawing.Size(100, 20);
            this.textoNum2.TabIndex = 1;
            this.textoNum2.TextChanged += new System.EventHandler(this.textoNum2_TextChanged);
            // 
            // botonSumar
            // 
            this.botonSumar.Location = new System.Drawing.Point(368, 101);
            this.botonSumar.Name = "botonSumar";
            this.botonSumar.Size = new System.Drawing.Size(75, 23);
            this.botonSumar.TabIndex = 2;
            this.botonSumar.Text = "+";
            this.botonSumar.UseVisualStyleBackColor = true;
            this.botonSumar.Click += new System.EventHandler(this.botonSumar_Click);
            // 
            // botonRestar
            // 
            this.botonRestar.Location = new System.Drawing.Point(368, 130);
            this.botonRestar.Name = "botonRestar";
            this.botonRestar.Size = new System.Drawing.Size(75, 23);
            this.botonRestar.TabIndex = 3;
            this.botonRestar.Text = "-";
            this.botonRestar.UseVisualStyleBackColor = true;
            this.botonRestar.Click += new System.EventHandler(this.botonRestar_Click);
            // 
            // botonMultiplicar
            // 
            this.botonMultiplicar.Location = new System.Drawing.Point(368, 159);
            this.botonMultiplicar.Name = "botonMultiplicar";
            this.botonMultiplicar.Size = new System.Drawing.Size(75, 23);
            this.botonMultiplicar.TabIndex = 4;
            this.botonMultiplicar.Text = "*";
            this.botonMultiplicar.UseVisualStyleBackColor = true;
            this.botonMultiplicar.Click += new System.EventHandler(this.botonMultiplicar_Click);
            // 
            // botonDividir
            // 
            this.botonDividir.Location = new System.Drawing.Point(368, 188);
            this.botonDividir.Name = "botonDividir";
            this.botonDividir.Size = new System.Drawing.Size(75, 23);
            this.botonDividir.TabIndex = 5;
            this.botonDividir.Text = "/";
            this.botonDividir.UseVisualStyleBackColor = true;
            this.botonDividir.Click += new System.EventHandler(this.botonDividir_Click);
            // 
            // labelResultado
            // 
            this.labelResultado.AutoSize = true;
            this.labelResultado.Location = new System.Drawing.Point(389, 232);
            this.labelResultado.Name = "labelResultado";
            this.labelResultado.Size = new System.Drawing.Size(25, 13);
            this.labelResultado.TabIndex = 6;
            this.labelResultado.Text = "===";
            this.labelResultado.Click += new System.EventHandler(this.labelResultado_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelResultado);
            this.Controls.Add(this.botonDividir);
            this.Controls.Add(this.botonMultiplicar);
            this.Controls.Add(this.botonRestar);
            this.Controls.Add(this.botonSumar);
            this.Controls.Add(this.textoNum2);
            this.Controls.Add(this.textoNum1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textoNum1;
        private System.Windows.Forms.TextBox textoNum2;
        private System.Windows.Forms.Button botonSumar;
        private System.Windows.Forms.Button botonRestar;
        private System.Windows.Forms.Button botonMultiplicar;
        private System.Windows.Forms.Button botonDividir;
        private System.Windows.Forms.Label labelResultado;
    }
}

