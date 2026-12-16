namespace act3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            duck = new PictureBox();
            water = new PictureBox();
            pipetop = new PictureBox();
            pipedown = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)duck).BeginInit();
            ((System.ComponentModel.ISupportInitialize)water).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipetop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipedown).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += Game_timer;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(14, 12);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(40, 46);
            lblScore.TabIndex = 4;
            lblScore.Text = "0";
            // 
            // duck
            // 
            duck.BackColor = Color.SkyBlue;
            duck.Image = Properties.Resources.Pixel_Art_Smirking_Face_Bird_Sprite;
            duck.Location = new Point(89, 393);
            duck.Margin = new Padding(3, 4, 3, 4);
            duck.Name = "duck";
            duck.Size = new Size(106, 102);
            duck.SizeMode = PictureBoxSizeMode.StretchImage;
            duck.TabIndex = 0;
            duck.TabStop = false;
            // 
            // water
            // 
            water.BackColor = Color.RoyalBlue;
            water.Location = new Point(0, 1103);
            water.Margin = new Padding(3, 4, 3, 4);
            water.Name = "water";
            water.Size = new Size(648, 133);
            water.SizeMode = PictureBoxSizeMode.StretchImage;
            water.TabIndex = 1;
            water.TabStop = false;
            // 
            // pipetop
            // 
            pipetop.BackColor = Color.Green;
            pipetop.Location = new Point(703, -659);
            pipetop.Margin = new Padding(3, 4, 3, 4);
            pipetop.Name = "pipetop";
            pipetop.Size = new Size(91, 933);
            pipetop.SizeMode = PictureBoxSizeMode.StretchImage;
            pipetop.TabIndex = 2;
            pipetop.TabStop = false;
            // 
            // pipedown
            // 
            pipedown.BackColor = Color.Green;
            pipedown.Location = new Point(598, 662);
            pipedown.Margin = new Padding(3, 4, 3, 4);
            pipedown.Name = "pipedown";
            pipedown.Size = new Size(91, 933);
            pipedown.SizeMode = PictureBoxSizeMode.StretchImage;
            pipedown.TabIndex = 3;
            pipedown.TabStop = false;
            pipedown.Click += pipedown_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(874, 1055);
            Controls.Add(lblScore);
            Controls.Add(duck);
            Controls.Add(water);
            Controls.Add(pipetop);
            Controls.Add(pipedown);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Flappy Bird";
            KeyDown += Key_down;
            KeyUp += Key_up;
            ((System.ComponentModel.ISupportInitialize)duck).EndInit();
            ((System.ComponentModel.ISupportInitialize)water).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipetop).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipedown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.PictureBox duck;
        private System.Windows.Forms.PictureBox water;
        private System.Windows.Forms.PictureBox pipetop;
        private System.Windows.Forms.PictureBox pipedown;
    }
}