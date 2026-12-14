using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        // Step 3: Initialization / Declaration
        int pipeSpeed = 8;
        int score = 0;
        Random rand = new Random(); // Initialize Random once

        // Bird physics (change these to tune the feel)
        float gravity = 0.6f;      // how fast the bird speeds up downward
        float jumpPower = -10f;    // how strong one flap is (more negative = higher jump)
        float maxFall = 12f;       // the fastest the bird can fall
        float velocity = 0f;       // current up/down speed
        float duckY;               // exact bird position
        bool spaceHeld = false;    // so holding Space only flaps once

        public Form1()
        {
            InitializeComponent();
            pipe_down.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

            // Put the score label on top of the water picture
            // so its background becomes see-through
            scoreText.Parent = background;
            scoreText.Location = new Point(10, 10);
            scoreText.BackColor = Color.Transparent;

            duckY = duck.Top;
        }

        // Step 5 and 6: Key_down and Key_up
        // Each press of SPACE gives one flap
        private void Key_down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !spaceHeld && game_timer.Enabled)
            {
                velocity = jumpPower;
                spaceHeld = true;
            }

            // Press R to play again after game over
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

        // Step 7: Game_timer (runs every 20 ms)
        private void Game_timer(object sender, EventArgs e)
        {
            // Gravity pulls the bird down a little more every tick
            velocity += gravity;
            if (velocity > maxFall) velocity = maxFall;

            duckY += velocity;
            duck.Top = (int)duckY;

            pipe_top.Left -= pipeSpeed;
            pipe_down.Left -= pipeSpeed;
            scoreText.Text = "Score: " + score;

            // When a pipe leaves the screen, send it back to the right
            // with a new random height, and add 1 point
            if (pipe_top.Left < -pipe_top.Width)
            {
                pipe_top.Left = ClientSize.Width + rand.Next(0, 150);
                pipe_top.Top = rand.Next(-160, -40);
                score++;
            }

            if (pipe_down.Left < -pipe_down.Width)
            {
                pipe_down.Left = ClientSize.Width + rand.Next(0, 150);
                pipe_down.Top = rand.Next(380, 480);
                score++;
            }

            // Make the duck's hit box a little smaller so it feels fair
            Rectangle duckBox = duck.Bounds;
            duckBox.Inflate(-8, -8);

            // Check for hits: pipes, water, or top of the screen
            if (duckBox.IntersectsWith(pipe_top.Bounds) ||
                duckBox.IntersectsWith(pipe_down.Bounds) ||
                duckBox.IntersectsWith(background.Bounds) ||
                duck.Top < -25)
            {
                endgame();
            }
        }

        // Step 8: endgame
        private void endgame()
        {
            game_timer.Stop();
            scoreText.Text = "Score: " + score + "   Game over! Press R";
        }

        // Extra: start a new game
        private void RestartGame()
        {
            score = 0;
            velocity = 0;
            duckY = 300;
            duck.Top = 300;
            pipe_top.Left = ClientSize.Width;
            pipe_top.Top = -60;
            pipe_down.Left = ClientSize.Width + 240;
            pipe_down.Top = 400;
            game_timer.Start();
        }
    }
}