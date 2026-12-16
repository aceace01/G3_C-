using System;
using System.Drawing;
using System.Windows.Forms;

namespace act3
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8;
        int score = 0;
        Random rand = new Random(); // Initialize Random once

        // Duck movement settings (change these to adjust how the game feels)
        float velocity = 0;       // current up/down speed of the duck
        float gravityPull = 0.8f; // how fast the duck speeds up when falling (lower = floatier)
        float jumpPower = 10;     // how strong each jump is
        float maxFall = 10;       // fastest the duck can fall
        int hangFrames = 6;       // hangtime at the top of a jump (6 frames is about 0.12 seconds)
        int hang;                 // counts the hangtime frames
        bool spaceHeld = false;   // stops a held key from jumping again and again

        // Pipe settings
        int gap = 150;            // empty space between the top and bottom pipe (changes for every pair)
        int minGap = 130;         // smallest gap
        int maxGap = 200;         // biggest gap
        int maxShift = 60;        // how far the two pipes can be apart sideways (0 = always lined up)

        public Form1()
        {
            InitializeComponent();

            // Flip the bottom pipe so its cap faces up.
            // Remove this line if your pipe image already faces the right way.
            if (pipedown.Image != null)
            {
                pipedown.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
            }

            pipetop.Left = pipedown.Left;
            pipetop.Top = pipedown.Top - pipetop.Height - gap;

            hang = hangFrames; // no hangtime at the very start
        }

        private void Key_down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !spaceHeld)
            {
                spaceHeld = true;
                velocity = -jumpPower; // Applying upward force
                hang = 0;
            }

            if (e.KeyCode == Keys.Escape)
            {
                timer1.Stop(); // Stop the game timer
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
            // Duck movement with hangtime
            if (velocity >= -1.5f && velocity <= 1.5f && hang < hangFrames)
            {
                hang++;
                velocity = 0; // float for a moment at the top of the jump
            }
            else
            {
                velocity += gravityPull;
                if (velocity > maxFall) velocity = maxFall;
            }
            duck.Top += (int)Math.Round(velocity);

            // Pipe horizontal movement
            pipedown.Left -= pipeSpeed;
            pipetop.Left -= pipeSpeed;
            lblScore.Text = score.ToString();

            // When both pipes are off-screen, bring them back with new random positions
            if (pipedown.Left < -pipedown.Width && pipetop.Left < -pipetop.Width)
            {
                // One pipe starts at the right edge, the other can start a bit further right
                int shift = rand.Next(-maxShift, maxShift + 1);
                pipedown.Left = this.ClientSize.Width + Math.Max(0, shift);
                pipetop.Left = this.ClientSize.Width + Math.Max(0, -shift);

                // New height and new gap size
                pipedown.Top = rand.Next(300, water.Top - 100);
                gap = rand.Next(minGap, maxGap + 1);

                score++; // Score once per pair of pipes
            }

            // The top pipe is placed from its own height, so it always shows
            pipetop.Top = pipedown.Top - pipetop.Height - gap;

            // Collision: pipes, water, or top of the form
            if (duck.Bounds.IntersectsWith(pipedown.Bounds) ||
                duck.Bounds.IntersectsWith(pipetop.Bounds) ||
                duck.Bounds.IntersectsWith(water.Bounds) ||
                duck.Top < 0)
            {
                endGame();
            }
        }

        private void endGame()
        {
            timer1.Stop();
            lblScore.Text += " GAME OVER!!";
        }

        private void pipedown_Click(object sender, EventArgs e)
        {

        }
    }
}