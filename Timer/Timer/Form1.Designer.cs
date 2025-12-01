namespace Timer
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
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.botonIniciar = new System.Windows.Forms.Button();
            this.botonDetener = new System.Windows.Forms.Button();
            this.labelTiempo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // botonIniciar
            // 
            this.botonIniciar.Location = new System.Drawing.Point(286, 151);
            this.botonIniciar.Name = "botonIniciar";
            this.botonIniciar.Size = new System.Drawing.Size(75, 23);
            this.botonIniciar.TabIndex = 0;
            this.botonIniciar.Text = "Iniciar";
            this.botonIniciar.UseVisualStyleBackColor = true;
            this.botonIniciar.Click += new System.EventHandler(this.botonIniciar_Click);
            // 
            // botonDetener
            // 
            this.botonDetener.Location = new System.Drawing.Point(453, 150);
            this.botonDetener.Name = "botonDetener";
            this.botonDetener.Size = new System.Drawing.Size(75, 23);
            this.botonDetener.TabIndex = 1;
            this.botonDetener.Text = "Detener";
            this.botonDetener.UseVisualStyleBackColor = true;
            this.botonDetener.Click += new System.EventHandler(this.botonDetener_Click);
            // 
            // labelTiempo
            // 
            this.labelTiempo.AutoSize = true;
            this.labelTiempo.Location = new System.Drawing.Point(397, 55);
            this.labelTiempo.Name = "labelTiempo";
            this.labelTiempo.Size = new System.Drawing.Size(33, 13);
            this.labelTiempo.TabIndex = 2;
            this.labelTiempo.Text = "0 seg";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelTiempo);
            this.Controls.Add(this.botonDetener);
            this.Controls.Add(this.botonIniciar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button botonIniciar;
        private System.Windows.Forms.Button botonDetener;
        private System.Windows.Forms.Label labelTiempo;
    }
}

