namespace Contador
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
            this.labelContador = new System.Windows.Forms.Label();
            this.botonIncrementar = new System.Windows.Forms.Button();
            this.botonContador = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelContador
            // 
            this.labelContador.AutoSize = true;
            this.labelContador.Location = new System.Drawing.Point(406, 42);
            this.labelContador.Name = "labelContador";
            this.labelContador.Size = new System.Drawing.Size(13, 13);
            this.labelContador.TabIndex = 0;
            this.labelContador.Text = "0";
            this.labelContador.Click += new System.EventHandler(this.label1_Click);
            // 
            // botonIncrementar
            // 
            this.botonIncrementar.Location = new System.Drawing.Point(319, 103);
            this.botonIncrementar.Name = "botonIncrementar";
            this.botonIncrementar.Size = new System.Drawing.Size(75, 23);
            this.botonIncrementar.TabIndex = 1;
            this.botonIncrementar.Text = "Incrementar";
            this.botonIncrementar.UseVisualStyleBackColor = true;
            this.botonIncrementar.Click += new System.EventHandler(this.botonIncrementar_Click);
            // 
            // botonContador
            // 
            this.botonContador.Location = new System.Drawing.Point(450, 102);
            this.botonContador.Name = "botonContador";
            this.botonContador.Size = new System.Drawing.Size(75, 23);
            this.botonContador.TabIndex = 2;
            this.botonContador.Text = "Decrementar";
            this.botonContador.UseVisualStyleBackColor = true;
            this.botonContador.Click += new System.EventHandler(this.botonContador_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.botonContador);
            this.Controls.Add(this.botonIncrementar);
            this.Controls.Add(this.labelContador);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelContador;
        private System.Windows.Forms.Button botonIncrementar;
        private System.Windows.Forms.Button botonContador;
    }
}

