namespace Atrapa_las_Estrellass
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
            this.panelJuego = new System.Windows.Forms.Panel();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pictureBoxJugador = new System.Windows.Forms.PictureBox();
            this.pictureBoxEstrella = new System.Windows.Forms.PictureBox();
            this.panelJuego.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxJugador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstrella)).BeginInit();
            this.SuspendLayout();
            // 
            // panelJuego
            // 
            this.panelJuego.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panelJuego.Controls.Add(this.pictureBoxJugador);
            this.panelJuego.Controls.Add(this.pictureBoxEstrella);
            this.panelJuego.Location = new System.Drawing.Point(32, 116);
            this.panelJuego.Name = "panelJuego";
            this.panelJuego.Size = new System.Drawing.Size(996, 398);
            this.panelJuego.TabIndex = 0;
            // 
            // lblPuntos
            // 
            this.lblPuntos.AutoSize = true;
            this.lblPuntos.Location = new System.Drawing.Point(113, 83);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(52, 13);
            this.lblPuntos.TabIndex = 3;
            this.lblPuntos.Text = "Puntos: 0";
            // 
            // timer1
            // 
            this.timer1.Interval = 50;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pictureBoxJugador
            // 
            this.pictureBoxJugador.BackColor = System.Drawing.Color.Black;
            this.pictureBoxJugador.BackgroundImage = global::Atrapa_las_Estrellass.Properties.Resources.player;
            this.pictureBoxJugador.Image = global::Atrapa_las_Estrellass.Properties.Resources.player;
            this.pictureBoxJugador.Location = new System.Drawing.Point(450, 279);
            this.pictureBoxJugador.Name = "pictureBoxJugador";
            this.pictureBoxJugador.Size = new System.Drawing.Size(134, 91);
            this.pictureBoxJugador.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxJugador.TabIndex = 1;
            this.pictureBoxJugador.TabStop = false;
            // 
            // pictureBoxEstrella
            // 
            this.pictureBoxEstrella.BackColor = System.Drawing.Color.Black;
            this.pictureBoxEstrella.Image = global::Atrapa_las_Estrellass.Properties.Resources.estrella;
            this.pictureBoxEstrella.Location = new System.Drawing.Point(172, 43);
            this.pictureBoxEstrella.Name = "pictureBoxEstrella";
            this.pictureBoxEstrella.Size = new System.Drawing.Size(70, 68);
            this.pictureBoxEstrella.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxEstrella.TabIndex = 2;
            this.pictureBoxEstrella.TabStop = false;
            this.pictureBoxEstrella.Click += new System.EventHandler(this.pictureBoxEstrella_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 543);
            this.Controls.Add(this.lblPuntos);
            this.Controls.Add(this.panelJuego);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.panelJuego.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxJugador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstrella)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelJuego;
        private System.Windows.Forms.PictureBox pictureBoxJugador;
        private System.Windows.Forms.PictureBox pictureBoxEstrella;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.Timer timer1;
    }
}

