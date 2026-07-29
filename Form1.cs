using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NAudio.Wave;

namespace MusicPlayer
{
    public partial class Form1 : Form
    {
        private WaveOutEvent waveOut;
        private AudioFileReader audioFile;
        private string[] playlist;
        private int currentIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Автоматически загружаем музыку из папки "Музыка" при старте
            string musicPath = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            if (Directory.Exists(musicPath))
            {
                LoadFromFolder(musicPath);
            }
        }

        private void LoadFromFolder(string folderPath)
        {
            try
            {
                // Ищем все MP3, WAV, WMA в папке
                string[] files = Directory.GetFiles(folderPath, "*.mp3")
                    .Union(Directory.GetFiles(folderPath, "*.wav"))
                    .Union(Directory.GetFiles(folderPath, "*.wma"))
                    .ToArray();

                if (files.Length > 0)
                {
                    playlist = files;
                    lbPlaylist.Items.Clear();
                    foreach (string file in playlist)
                    {
                        lbPlaylist.Items.Add(Path.GetFileName(file));
                    }
                    currentIndex = 0;
                    PlayTrack(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки папки: " + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && audioFile.TotalTime.TotalSeconds > 0)
            {
                int progress = (int)(audioFile.CurrentTime.TotalSeconds / audioFile.TotalTime.TotalSeconds * 100);
                if (progress >= 0 && progress <= 100)
                {
                    // ГЛАВНОЕ ИСПРАВЛЕНИЕ: отписываемся от Scroll, меняем Value, подписываемся обратно
                    tbProgress.Scroll -= tbProgress_Scroll;
                    tbProgress.Value = progress;
                    tbProgress.Scroll += tbProgress_Scroll;
                }

                lblTime.Text = $"{audioFile.CurrentTime:mm\\:ss} / {audioFile.TotalTime:mm\\:ss}";
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Audio Files|*.mp3;*.wav;*.wma|All Files|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                playlist = ofd.FileNames;
                lbPlaylist.Items.Clear();
                foreach (string file in playlist)
                {
                    lbPlaylist.Items.Add(Path.GetFileName(file));
                }
                currentIndex = 0;
                PlayTrack(0);
            }
        }

        private void PlayTrack(int index)
        {
            if (playlist == null || index < 0 || index >= playlist.Length) return;

            currentIndex = index;
            StopPlayback();

            try
            {
                audioFile = new AudioFileReader(playlist[index]);
                audioFile.Volume = tbVolume.Value / 100f;

                waveOut = new WaveOutEvent();
                waveOut.Init(audioFile);
                waveOut.Play();

                timer1.Start();

                lblTrackName.Text = Path.GetFileName(playlist[index]);
                lbPlaylist.SelectedIndex = index;
                btnPlay.Text = "⏸ Pause";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка воспроизведения: " + ex.Message);
            }
        }

        private void StopPlayback()
        {
            timer1.Stop();

            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }

            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (waveOut != null && waveOut.PlaybackState == PlaybackState.Playing)
            {
                waveOut.Pause();
                timer1.Stop();
                btnPlay.Text = "▶ Play";
            }
            else
            {
                if (audioFile == null && playlist != null && playlist.Length > 0)
                {
                    PlayTrack(currentIndex >= 0 ? currentIndex : 0);
                }
                else if (audioFile != null && waveOut != null)
                {
                    waveOut.Play();
                    timer1.Start();
                    btnPlay.Text = "⏸ Pause";
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopPlayback();
            btnPlay.Text = "▶ Play";
            tbProgress.Value = 0;
            lblTime.Text = "00:00 / 00:00";
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (playlist != null && currentIndex < playlist.Length - 1)
            {
                PlayTrack(currentIndex + 1);
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (playlist != null && currentIndex > 0)
            {
                PlayTrack(currentIndex - 1);
            }
        }

        private void lbPlaylist_DoubleClick(object sender, EventArgs e)
        {
            if (lbPlaylist.SelectedIndex >= 0)
            {
                PlayTrack(lbPlaylist.SelectedIndex);
            }
        }

        private void tbVolume_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.Volume = tbVolume.Value / 100f;
            }
        }

        private void tbProgress_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null && audioFile.TotalTime.TotalSeconds > 0)
            {
                double newTime = tbProgress.Value / 100.0 * audioFile.TotalTime.TotalSeconds;
                audioFile.CurrentTime = TimeSpan.FromSeconds(newTime);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopPlayback();
        }
    }
}