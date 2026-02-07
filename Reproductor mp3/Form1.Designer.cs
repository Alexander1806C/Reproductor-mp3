namespace Reproductor_mp3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnPlay = new Button();
            btnStop = new Button();
            btnCopiar = new Button();
            btnPause = new Button();
            btnMover = new Button();
            btnAbrir = new Button();
            trkProgreso = new TrackBar();
            trkVolumen = new TrackBar();
            trackBar3 = new TrackBar();
            lblcancionActual = new Label();
            lblTiempo = new Label();
            lblVolumen = new Label();
            lstCanciones = new ListBox();
            dgvPropiedades = new DataGridView();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)trkProgreso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(99, 295);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(75, 23);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(12, 295);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(138, 12);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(75, 23);
            btnCopiar.TabIndex = 2;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(191, 296);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 3;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(236, 12);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(75, 23);
            btnMover.TabIndex = 4;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(105, 23);
            btnAbrir.TabIndex = 5;
            btnAbrir.Text = "Cargar Cancion";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // trkProgreso
            // 
            trkProgreso.Location = new Point(85, 368);
            trkProgreso.Name = "trkProgreso";
            trkProgreso.Size = new Size(104, 45);
            trkProgreso.TabIndex = 6;
            trkProgreso.Scroll += trackBar1_Scroll;
            // 
            // trkVolumen
            // 
            trkVolumen.Location = new Point(583, 320);
            trkVolumen.Name = "trkVolumen";
            trkVolumen.Size = new Size(104, 45);
            trkVolumen.TabIndex = 7;
            trkVolumen.Scroll += trackBar2_Scroll;
            // 
            // trackBar3
            // 
            trackBar3.Location = new Point(669, 176);
            trackBar3.Name = "trackBar3";
            trackBar3.Size = new Size(104, 45);
            trackBar3.TabIndex = 8;
            // 
            // lblcancionActual
            // 
            lblcancionActual.AutoSize = true;
            lblcancionActual.Location = new Point(366, 386);
            lblcancionActual.Name = "lblcancionActual";
            lblcancionActual.Size = new Size(86, 15);
            lblcancionActual.TabIndex = 9;
            lblcancionActual.Text = "Cancion actual";
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.Location = new Point(23, 377);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(47, 15);
            lblTiempo.TabIndex = 10;
            lblTiempo.Text = "Tiempo";
            // 
            // lblVolumen
            // 
            lblVolumen.AutoSize = true;
            lblVolumen.Location = new Point(523, 331);
            lblVolumen.Name = "lblVolumen";
            lblVolumen.Size = new Size(54, 15);
            lblVolumen.TabIndex = 11;
            lblVolumen.Text = "Volumen";
            // 
            // lstCanciones
            // 
            lstCanciones.FormattingEnabled = true;
            lstCanciones.ItemHeight = 15;
            lstCanciones.Location = new Point(12, 57);
            lstCanciones.Name = "lstCanciones";
            lstCanciones.Size = new Size(162, 214);
            lstCanciones.TabIndex = 12;
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(236, 57);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.Size = new Size(360, 233);
            dgvPropiedades.TabIndex = 13;
            dgvPropiedades.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(331, 12);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(dgvPropiedades);
            Controls.Add(lstCanciones);
            Controls.Add(lblVolumen);
            Controls.Add(lblTiempo);
            Controls.Add(lblcancionActual);
            Controls.Add(trackBar3);
            Controls.Add(trkVolumen);
            Controls.Add(trkProgreso);
            Controls.Add(btnAbrir);
            Controls.Add(btnMover);
            Controls.Add(btnPause);
            Controls.Add(btnCopiar);
            Controls.Add(btnStop);
            Controls.Add(btnPlay);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trkProgreso).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPlay;
        private Button btnStop;
        private Button btnCopiar;
        private Button btnPause;
        private Button btnMover;
        private Button btnAbrir;
        private TrackBar trkProgreso;
        private TrackBar trkVolumen;
        private TrackBar trackBar3;
        private Label lblcancionActual;
        private Label lblTiempo;
        private Label lblVolumen;
        private ListBox lstCanciones;
        private DataGridView dgvPropiedades;
        private Button btnEliminar;
    }
}
