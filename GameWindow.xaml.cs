using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace FlappyBirdExtension
{
    public partial class GameWindow : Window
    {
        DispatcherTimer gameTimer = new DispatcherTimer();

        double score;
        bool gameOver;
        Rect flappyBirdHitBox;

        double gravity = 0;
        double gravityAcceleration = 1;
        double jumpStrength = -10;
        double maxFallSpeed = 20;
        double rotationAngle = 0;

        public GameWindow()
        {
            InitializeComponent();

            gameTimer.Tick += MainEventTimer;
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            StartGame();
        }

        private void MainEventTimer(object sender, EventArgs e)
        {
            txtScore.Content = "Score: " + score;

            flappyBirdHitBox = new Rect(Canvas.GetLeft(flappyBird), Canvas.GetTop(flappyBird), flappyBird.Width - 12, flappyBird.Height);

            gravity += gravityAcceleration;

            if (gravity > maxFallSpeed)
                gravity = maxFallSpeed;

            Canvas.SetTop(flappyBird, Canvas.GetTop(flappyBird) + gravity);

            if (gravity < 0)
            {
                rotationAngle = -25;
            }
            else
            {
                rotationAngle += 2;
                if (rotationAngle > 90)
                    rotationAngle = 90;
            }

            flappyBird.RenderTransform = new RotateTransform(rotationAngle, flappyBird.Width / 2, flappyBird.Height / 2);

            if (Canvas.GetTop(flappyBird) < -30 || Canvas.GetTop(flappyBird) + flappyBird.Height > 460)
            {
                EndGame();
            }

            foreach (var x in Canvas.Children.OfType<Image>())
            {
                if ((string)x.Tag == "pipeset1" || (string)x.Tag == "pipeset2" || (string)x.Tag == "pipeset3")
                {
                    Canvas.SetLeft(x, Canvas.GetLeft(x) - 5);

                    if (Canvas.GetLeft(x) < -100)
                    {
                        Canvas.SetLeft(x, 800);

                        score += .5;
                    }

                    Rect PillarHitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height);

                    if (flappyBirdHitBox.IntersectsWith(PillarHitBox))
                    {
                        EndGame();
                    }
                }

                if ((string)x.Tag == "clouds")
                {
                    Canvas.SetLeft(x, Canvas.GetLeft(x) - 1);

                    if (Canvas.GetLeft(x) < -250)
                    {
                        Canvas.SetLeft(x, 550);

                        score += .5;
                    }
                }
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                gravity = jumpStrength;
            }

            if (e.Key == Key.R && gameOver == true)
            {
                StartGame();
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
        }

        private void StartGame()
        {
            Canvas.Focus();

            int temp = 300;

            score = 0;
            gameOver = false;

            gravity = 0;
            rotationAngle = 0;

            Canvas.SetTop(flappyBird, 190);
            flappyBird.RenderTransform = new RotateTransform(0, flappyBird.Width / 2, flappyBird.Height / 2);

            foreach (var x in Canvas.Children.OfType<Image>())
            {
                if ((string)x.Tag == "pipeset1")
                {
                    Canvas.SetLeft(x, 500);
                }
                if ((string)x.Tag == "pipeset2")
                {
                    Canvas.SetLeft(x, 800);
                }
                if ((string)x.Tag == "pipeset3")
                {
                    Canvas.SetLeft(x, 1100);
                }

                if ((string)x.Tag == "clouds")
                {
                    Canvas.SetLeft(x, 300 + temp);
                    temp = 800;
                }
            }

            gameTimer.Start();
        }

        private void EndGame()
        {
            gameTimer.Stop();
            gameOver = true;
            txtScore.Content += " Game Over!!! Press R to restart.";
        }
    }
}
