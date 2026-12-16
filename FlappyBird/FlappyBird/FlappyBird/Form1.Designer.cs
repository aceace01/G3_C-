namespace FlappyBird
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            duck = new PictureBox();
            pipe_top = new PictureBox();
            pipe_down = new PictureBox();
            background = new PictureBox();
            scoreText = new Label();
            game_timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)duck).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipe_top).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipe_down).BeginInit();
            ((System.ComponentModel.ISupportInitialize)background).BeginInit();
            SuspendLayout();
            // 
            // duck
            // 
            duck.BackColor = Color.Transparent;
            duck.Image = (Image)resources.GetObject("duck.Image");
            duck.Location = new Point(79, 365);
            duck.Margin = new Padding(3, 4, 3, 4);
            duck.Name = "duck";
            duck.Size = new Size(120, 115);
            duck.SizeMode = PictureBoxSizeMode.StretchImage;
            duck.TabIndex = 1;
            duck.TabStop = false;
            // 
            // pipe_top
            // 
            pipe_top.BackColor = Color.Transparent;
            pipe_top.Image = Properties.Resources.green_pipe;
            pipe_top.Location = new Point(359, 3);
            pipe_top.Margin = new Padding(3, 4, 3, 4);
            pipe_top.Name = "pipe_top";
            pipe_top.Size = new Size(96, 291);
            pipe_top.SizeMode = PictureBoxSizeMode.StretchImage;
            pipe_top.TabIndex = 2;
            pipe_top.TabStop = false;
            pipe_top.Click += pipe_top_Click;
            // 
            // pipe_down
            // 
            pipe_down.BackColor = Color.Transparent;
            pipe_down.Image = Properties.Resources.green_pipe;
            pipe_down.Location = new Point(352, 426);
            pipe_down.Margin = new Padding(3, 4, 3, 4);
            pipe_down.Name = "pipe_down";
            pipe_down.Size = new Size(103, 455);
            pipe_down.SizeMode = PictureBoxSizeMode.StretchImage;
            pipe_down.TabIndex = 3;
            pipe_down.TabStop = false;
            pipe_down.Click += pipe_down_Click;
            // 
            // background
            // 
            background.Image = Properties.Resources.Art_Sparkling_GIF_by_Pi_Slices;
            background.Location = new Point(0, 765);
            background.Margin = new Padding(3, 4, 3, 4);
            background.Name = "background";
            background.Size = new Size(549, 116);
            background.SizeMode = PictureBoxSizeMode.StretchImage;
            background.TabIndex = 4;
            background.TabStop = false;
            // 
            // scoreText
            // 
            scoreText.AutoSize = true;
            scoreText.BackColor = Color.Transparent;
            scoreText.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            scoreText.ForeColor = Color.Black;
            scoreText.Location = new Point(0, 765);
            scoreText.Name = "scoreText";
            scoreText.Size = new Size(105, 32);
            scoreText.TabIndex = 0;
            scoreText.Text = "Score: 0";
            // 
            // game_timer
            // 
            game_timer.Enabled = true;
            game_timer.Interval = 20;
            game_timer.Tick += Game_timer;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(152, 178, 207);
            ClientSize = new Size(549, 880);
            Controls.Add(scoreText);
            Controls.Add(duck);
            Controls.Add(pipe_top);
            Controls.Add(pipe_down);
            Controls.Add(background);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\\";
            KeyDown += Key_down;
            KeyUp += Key_up;
            ((System.ComponentModel.ISupportInitialize)duck).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipe_top).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipe_down).EndInit();
            ((System.ComponentModel.ISupportInitialize)background).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox duck;
        private System.Windows.Forms.PictureBox pipe_top;
        private System.Windows.Forms.PictureBox pipe_down;
        private System.Windows.Forms.PictureBox background;
        private System.Windows.Forms.Label scoreText;
        private System.Windows.Forms.Timer game_timer;
    }
}