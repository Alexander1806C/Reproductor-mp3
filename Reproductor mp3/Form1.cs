using TagLib;

using NAudio.Wave;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
namespace Reproductor_mp3
{
    public partial class Form1 : Form
    {
        WaveOutEvent salida;
        AudioFileReader audio;
        System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();
        }



        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos MP3 (*.mp3)|*.mp3";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string ruta in ofd.FileNames)
                {
                    lstCanciones.Items.Add(ruta);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos MP3 (*.mp3)|*.mp3";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string ruta in ofd.FileNames)
                {
                    lstCanciones.Items.Add(ruta);
                }
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
{
    if (audio != null)
    {
        trkProgreso.Value = (int)audio.CurrentTime.TotalSeconds;
        lblTiempo.Text =
            audio.CurrentTime.ToString(@"mm\:ss") + " / " +
            audio.TotalTime.ToString(@"mm\:ss");
    }
}
        private void Form1_Load(object sender, EventArgs e)
        {
            // Configurar DataGridView
            dgvPropiedades.Columns.Add("Propiedad", "Propiedad");
            dgvPropiedades.Columns.Add("Valor", "Valor");
            dgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar Timer
            timer = new System.Windows.Forms.Timer();

            timer.Interval = 1000;
            timer.Tick += Timer_Tick;

            trkVolumen.Minimum = 0;
            trkVolumen.Maximum = 100;
            trkVolumen.Value = 50;

            trkProgreso.Minimum = 0;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una canción");
                return;
            }

            DetenerAudio();

            string ruta = lstCanciones.SelectedItem.ToString();

            audio = new AudioFileReader(ruta);
            salida = new WaveOutEvent();
            salida.Init(audio);
            salida.Play();

            audio.Volume = trkVolumen.Value / 100f;

            trkProgreso.Maximum = (int)audio.TotalTime.TotalSeconds;
            timer.Start();

            MostrarPropiedades(ruta);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            salida?.Pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {

            DetenerAudio();
        }
        private void DetenerAudio()
        {
            timer.Stop();

            salida?.Stop();
            salida?.Dispose();
            audio?.Dispose();

            salida = null;
            audio = null;

            trkProgreso.Value = 0;
            lblTiempo.Text = "00:00 / 00:00";
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            if (audio != null)
                audio.Volume = trkVolumen.Value / 100f;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (audio != null)
            {
                trkProgreso.Value = (int)audio.CurrentTime.TotalSeconds;
                lblTiempo.Text =
                    audio.CurrentTime.ToString(@"mm\:ss") + " / " +
                    audio.TotalTime.ToString(@"mm\:ss");
            }
        }
        private void MostrarPropiedades(string ruta)
        {
            dgvPropiedades.Rows.Clear();

            FileInfo info = new FileInfo(ruta);
            dgvPropiedades.Rows.Add("Nombre", info.Name);
            dgvPropiedades.Rows.Add("Tamaño", info.Length + " bytes");
            dgvPropiedades.Rows.Add("Extensión", info.Extension);
            dgvPropiedades.Rows.Add("Ruta", info.FullName);

            MostrarID3(ruta);

            dgvPropiedades.Rows.Add("Duración", audio.TotalTime.ToString(@"mm\:ss"));
        }

        private void MostrarID3(string ruta)
        {
            var archivo = TagLib.File.Create(ruta);

            dgvPropiedades.Rows.Add("Título", archivo.Tag.Title);
            dgvPropiedades.Rows.Add("Artista", archivo.Tag.FirstPerformer);
            dgvPropiedades.Rows.Add("Álbum", archivo.Tag.Album);
            dgvPropiedades.Rows.Add("Año", archivo.Tag.Year);
            dgvPropiedades.Rows.Add("Género", archivo.Tag.FirstGenre);
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
             if (lstCanciones.SelectedItem == null) return;

            string ruta = lstCanciones.SelectedItem.ToString();

            DialogResult r = MessageBox.Show(
                "¿Desea eliminar el archivo?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                DetenerAudio();
                System.IO.File.Delete(ruta);

                lstCanciones.Items.Remove(ruta);
              }
        }
             
    }
}
