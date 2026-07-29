namespace MusicPlayer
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
            components = new System.ComponentModel.Container();
            lblTrackName = new Label();
            lbPlaylist = new ListBox();
            btnOpen = new Button();
            btnPrev = new Button();
            btnPlay = new Button();
            btnStop = new Button();
            btnNext = new Button();
            tbProgress = new TrackBar();
            lblTime = new Label();
            tbVolume = new TrackBar();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)tbProgress).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbVolume).BeginInit();
            SuspendLayout();
            // 
            // lblTrackName
            // 
            lblTrackName.AutoSize = true;
            lblTrackName.Location = new Point(352, 67);
            lblTrackName.Name = "lblTrackName";
            lblTrackName.Size = new Size(76, 20);
            lblTrackName.TabIndex = 0;
            lblTrackName.Text = "Нет трека";
            // 
            // lbPlaylist
            // 
            lbPlaylist.FormattingEnabled = true;
            lbPlaylist.Location = new Point(12, 191);
            lbPlaylist.Name = "lbPlaylist";
            lbPlaylist.Size = new Size(150, 104);
            lbPlaylist.TabIndex = 1;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(722, 12);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(148, 58);
            btnOpen.TabIndex = 2;
            btnOpen.Text = "📂 Добавить";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(12, 323);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(94, 29);
            btnPrev.TabIndex = 3;
            btnPrev.Text = "⏮";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(352, 323);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(94, 29);
            btnPlay.TabIndex = 4;
            btnPlay.Text = "▶ Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(466, 323);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(94, 29);
            btnStop.TabIndex = 5;
            btnStop.Text = "⏹ Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(776, 323);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 6;
            btnNext.Text = "⏭";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // tbProgress
            // 
            tbProgress.Location = new Point(371, 191);
            tbProgress.Maximum = 100;
            tbProgress.Name = "tbProgress";
            tbProgress.Size = new Size(130, 56);
            tbProgress.TabIndex = 7;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(507, 204);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(93, 20);
            lblTime.TabIndex = 8;
            lblTime.Text = "00:00 / 00:00";
            // 
            // tbVolume
            // 
            tbVolume.Location = new Point(740, 191);
            tbVolume.Maximum = 100;
            tbVolume.Name = "tbVolume";
            tbVolume.Size = new Size(130, 56);
            tbVolume.TabIndex = 9;
            tbVolume.Value = 50;
            tbVolume.Scroll += tbVolume_Scroll;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(tbVolume);
            Controls.Add(lblTime);
            Controls.Add(tbProgress);
            Controls.Add(btnNext);
            Controls.Add(btnStop);
            Controls.Add(btnPlay);
            Controls.Add(btnPrev);
            Controls.Add(btnOpen);
            Controls.Add(lbPlaylist);
            Controls.Add(lblTrackName);
            Name = "Form1";
            Text = "Музыкальный плеер";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)tbProgress).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbVolume).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTrackName;
        private ListBox lbPlaylist;
        private Button btnOpen;
        private Button btnPrev;
        private Button btnPlay;
        private Button btnStop;
        private Button btnNext;
        private TrackBar tbProgress;
        private Label lblTime;
        private TrackBar tbVolume;
        private System.Windows.Forms.Timer timer1;
    }
}
