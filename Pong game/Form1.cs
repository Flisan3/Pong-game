using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong_game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Game variables
        int ballX = 250;
        int ballY = 140;
        int ballSpeedX = 5;
        int ballSpeedY = 0;
        int player1Score = 0;
        int player2Score = 0;
        string p1Action = "";
        string p2Action = "";
        int p1PaddleY = 150;
        int p2PaddleY = 150;
        float speed = 8;
        float angle = 0;
        float converted = 0;
        float maxBounceAngle = (float)(Math.PI / 3);
        float bounceAngle = 0;
        int prevBallY;
        bool gameRunning = true;

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Enable double buffering to reduce flickering
            typeof(Panel).InvokeMember("DoubleBuffered", System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, borderPanel, new object[] { true });
            await timer();
            ballSpeedX = 5;
            ballSpeedY = 0;
        }

        private void borderPanel_Paint(object sender, PaintEventArgs e)
        {
            // Draw the ball and paddles
            e.Graphics.FillEllipse(Brushes.White, ballX, ballY, 10, 10);
            e.Graphics.FillRectangle(Brushes.White, 10, p1PaddleY, 10, 60);
            e.Graphics.FillRectangle(Brushes.White, 500, p2PaddleY, 10, 60);
        }

        public async Task timer()
        {
            // Main game loop/timer
            while (gameRunning)
            {
                await Task.Delay(1);

                prevBallY = ballY;

                // Move paddles based on player input
                if (p1Action == "up" && p1PaddleY > 0)
                {
                    p1PaddleY -= 5;
                }
                else if (p1Action == "down" && p1PaddleY < 220)
                {
                    p1PaddleY += 5;
                }
                if (p2Action == "up" && p2PaddleY > 0)
                {
                    p2PaddleY -= 5;
                }
                else if (p2Action == "down" && p2PaddleY < 220)
                {
                    p2PaddleY += 5;
                }
                borderPanel.Invalidate();

                // Check for ball collisions with top and bottom walls
                if (ballY <= 0 || ballY >= 280)
                {
                    ballSpeedY = -ballSpeedY;
                }

                //Rectangle hitbox system for ball and paddles
                Rectangle ballRect = new Rectangle(ballX, ballY, 10, 10);
                Rectangle p1Rect = new Rectangle(10, p1PaddleY, 10, 60);
                Rectangle p2Rect = new Rectangle(500, p2PaddleY, 10, 60);

                // Check for ball collisions with paddles and calculate bounce angles
                if (ballRect.IntersectsWith(p1Rect))
                {
                    if (prevBallY + 10 <= p1Rect.Top)
                    {
                        ballY = p1Rect.Top - 10;
                        ballSpeedY = -ballSpeedY;
                    }
                    else if (prevBallY >= p1Rect.Bottom)
                    {
                        ballY = p1Rect.Bottom;
                        ballSpeedY = -ballSpeedY;
                    }
                    else
                    {
                        ballX = p1Rect.Right;

                        angle = (ballY + 5) - (p1PaddleY + 30);
                        converted = angle / 30;
                        bounceAngle = converted * maxBounceAngle;

                        ballSpeedX = (int)(speed * Math.Cos(bounceAngle));
                        ballSpeedY = (int)(speed * Math.Sin(bounceAngle));
                    }
                }

                // Check for ball collisions with paddles and calculate bounce angles
                else if (ballRect.IntersectsWith(p2Rect))
                {
                    if (prevBallY + 10 <= p2Rect.Top)
                    {
                        ballY = p2Rect.Top - 10;
                        ballSpeedY = -ballSpeedY;
                    }
                    else if (prevBallY >= p2Rect.Bottom)
                    {
                        ballY = p2Rect.Bottom;
                        ballSpeedY = -ballSpeedY;
                    }
                    else
                    {
                        ballX = p2Rect.Left - 10;

                        angle = (ballY + 5) - (p2PaddleY + 30);
                        converted = angle / 30;
                        bounceAngle = converted * maxBounceAngle;

                        ballSpeedX = -(int)(speed * Math.Cos(bounceAngle));
                        ballSpeedY = (int)(speed * Math.Sin(bounceAngle));
                    }
                }

                // Check for scoring
                else if (ballX < 0)
                {
                    player2Score++;
                    p2ScoreLabel.Text = player2Score.ToString();

                    // Check for game over
                    if (player2Score >= 10)
                    {
                        gameRunning = false;
                        EndGame("Player 2 wins!");
                        return;
                    }
                    ResetBall(-1);
                }

                // Check for scoring
                else if (ballX > 580)
                {
                    player1Score++;
                    p1ScoreLabel.Text = player1Score.ToString();

                    // Check for game over
                    if (player1Score >= 10)
                    {
                        gameRunning = false;
                        EndGame("Player 1 wins!");
                        return;
                    }
                    ResetBall(1);

                }
                // Move the ball
                ballX += ballSpeedX;
                ballY += ballSpeedY;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Handle player input for paddle movement
            if ((e.KeyCode == Keys.W ))
            {
                p1Action = "up";
            }
            else if ((e.KeyCode == Keys.S))
            {
                p1Action = "down";
            }
            else if ((e.KeyCode == Keys.Up))
            {
                p2Action = "up";
            }
            else if ((e.KeyCode == Keys.Down))
            {
                p2Action = "down";
            }

            e.SuppressKeyPress = true;

        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            // Stop paddle movement when keys are released
            if ((e.KeyCode == Keys.W))
            {
                p1Action = "";
            }
            else if ((e.KeyCode == Keys.S))
            {
                p1Action = "";
            }
            else if ((e.KeyCode == Keys.Up))
            {
                p2Action = "";
            }
            else if ((e.KeyCode == Keys.Down))
            {
                p2Action = "";
            }

            e.SuppressKeyPress = true;
        }

        private void ResetBall(int direction)
        {
            // Reset ball to center and set direction towards the player who scored
            ballX = 250;
            ballY = 140;

            ballSpeedX = 5 * direction;
            ballSpeedY = 0;
        }

        private void EndGame(string message)
        {
            // Show game over message and ask if players want to play again
            var result = MessageBox.Show(
                message + "\n\nPlay again?",
                "Game Over",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (result == DialogResult.Yes)
            {
                ResetGame();
            }
            else
            {
                Application.Exit();
            }
        }

        private void ResetGame()
        {
            // Reset neccesary game variables to start a new game
            player1Score = 0;
            player2Score = 0;

            p1ScoreLabel.Text = "0";
            p2ScoreLabel.Text = "0";

            p1PaddleY = 150;
            p2PaddleY = 150;

            ResetBall(1);

            gameRunning = true;
            _ = timer();
        }
    }
}
