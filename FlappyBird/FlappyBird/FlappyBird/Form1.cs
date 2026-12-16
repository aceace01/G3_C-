using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8;
        int score = 0;
        Random rand = new Random();

        int gap = 250;
        bool scored = false;

        float gravity = 0.6f;
        float jumpPower = -10f;
        float maxFall = 12f;
        float velocity = 0f;
        float duckY;
        bool spaceHeld = false;

        public Form1()
        {
            InitializeComponent();
            pipe_down.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

            scoreText.Parent = background;
            scoreText.Location = new Point(-8, -8);
            scoreText.BackColor = Color.Transparent;

            duckY = duck.Top;
            SetPipes();
        }

        private void Key_down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !spaceHeld && game_timer.Enabled)
            {
                velocity = jumpPower;
                spaceHeld = true;
            }

            if (e.KeyCode == Keys.R && !game_timer.Enabled)
            {
                RestartGame();
            }
        }

        private void Key_up(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                spaceHeld = false;
            }
        }

        private void Game_timer(object sender, EventArgs e)
        {
            velocity += gravity;
            if (velocity > maxFall) velocity = maxFall;

            duckY += velocity;
            duck.Top = (int)duckY;

            pipe_top.Left -= pipeSpeed;
            pipe_down.Left = pipe_top.Left;
            scoreText.Text = "Score: " + score;

            if (!scored && pipe_top.Right < duck.Left)
            {
                score++;
                scored = true;
            }

            if (pipe_top.Right < 0)
            {
                pipe_top.Left = ClientSize.Width;
                SetPipes();
                scored = false;
            }

            Rectangle duckBox = duck.Bounds;
            duckBox.Inflate(-20, -20);

            if (duckBox.IntersectsWith(pipe_top.Bounds) ||
                duckBox.IntersectsWith(pipe_down.Bounds) ||
                duckBox.IntersectsWith(background.Bounds) ||
                duck.Top < -25)
            {
                endgame();
            }
        }

        private void endgame()
        {
            game_timer.Stop();
            scoreText.Text = "Score: " + score + "   Game over! Press R";
        }

        private void RestartGame()
        {
            score = 0;
            velocity = 0;
            duckY = 300;
            duck.Top = 300;
            scored = false;
            pipe_top.Left = ClientSize.Width;
            SetPipes();
            game_timer.Start();
        }

        private void SetPipes()
        {
            int topHeight = rand.Next(100, 401);

            pipe_down.Width = pipe_top.Width;
            pipe_down.Left = pipe_top.Left;

            pipe_top.Height = topHeight;
            pipe_top.Top = 0;

            pipe_down.Top = topHeight + gap;
            pipe_down.Height = ClientSize.Height - pipe_down.Top;
        }

        private void pipe_top_Click(object sender, EventArgs e)
        {

        }

        private void pipe_down_Click(object sender, EventArgs e)
        {

        }
    }
}