
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Arkanoid.Models;
using Arkanoid.Services;

namespace Arkanoid
{
    public partial class MainWindow : Window
    {

        private DispatcherTimer gameTimer;

        // Herné objekty
        private Ball ball = null!;
        private Paddle paddle = null!;
        private GameEngine gameEngine = null!;
        private List<Brick> bricks = new List<Brick>();

        public MainWindow()
        {
            InitializeComponent();

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            gameTimer.Tick += GameTimer_Tick;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GameCanvas.Focus();

            CreateBricks();

            // Vytvorenie loptičky
            ball = new Ball(0, 0);
            GameCanvas.Children.Add(ball.Shape);

            double paddleX = (GameCanvas.ActualWidth - 95) / 2;
            double paddleY = GameCanvas.ActualHeight - 45;

            paddle = new Paddle(paddleX, paddleY);

            GameCanvas.Children.Remove(Paddle);
            GameCanvas.Children.Add(paddle.Shape);

            gameEngine = new GameEngine(ball, paddle, bricks);

            gameEngine.BrickDestroyed += OnBrickDestroyed;

            gameEngine.ResetBall();

            gameTimer.Start();
        }

        private void CreateBricks()
        {
            bricks.Clear();

            Brush[] colors =
            {
                Brushes.DeepPink,
                Brushes.Orange,
                Brushes.Gold,
                Brushes.LimeGreen
            };

            double startX = 55;
            double startY = 45;

            double brickWidth = 90;
            double brickHeight = 25;

            double horizontalGap = 10;
            double verticalGap = 10;

            int columns = 7;
            int rows = 4;

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    double x = startX +
                        column * (brickWidth + horizontalGap);

                    double y = startY +
                        row * (brickHeight + verticalGap);

                    Brick brick = new Brick(
                        x,
                        y,
                        (rows - row) * 10,
                        colors[row]
                    );

                    bricks.Add(brick);
                    GameCanvas.Children.Add(brick.Shape);
                }
            }
        }


        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left)
            {
                paddle.Move(-1, GameCanvas.ActualWidth);
            }
            else if (e.Key == Key.Right)
            {
                paddle.Move(1, GameCanvas.ActualWidth);
            }
            else
            {
                return;
            }

            e.Handled = true;
        }

        private void OnBrickDestroyed(Brick brick)
        {
            GameCanvas.Children.Remove(brick.Shape);
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            gameEngine.MoveBall();

            gameEngine.CheckWallCollision(GameCanvas.ActualWidth);

            gameEngine.CheckPaddleCollision();

            if (gameEngine.CheckBrickCollision())
            {
                ScoreText.Text = $"SCORE: {gameEngine.Score:D6}";

                if (gameEngine.Bricks.Count == 0)
                {
                    gameTimer.Stop();

                    MessageBox.Show(
                        $"YOU WIN!\nFinal score: {gameEngine.Score}",
                        "ARKANOID"
                    );
                }
            }

            if (gameEngine.CheckBallLost(GameCanvas.ActualHeight))
            {
                LivesText.Text = $"LIVES: {gameEngine.Lives}";

                if (gameEngine.Lives <= 0)
                {
                    gameTimer.Stop();

                    MessageBox.Show("GAME OVER!", "ARKANOID");

                    return;
                }

                gameEngine.ResetBall();
            }
        }
    }
}
