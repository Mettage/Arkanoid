using Arkanoid.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Arkanoid.Services
{
    public class GameEngine
    {
        public Ball Ball { get; }
        public Paddle Paddle { get; }
        public List<Brick> Bricks { get; }

        public int Score { get; private set; }
        public int Lives { get; private set; }
        public event Action<Brick>? BrickDestroyed;

        public GameEngine(Ball ball, Paddle paddle, List<Brick> bricks)
        {
            Ball = ball;
            Paddle = paddle;
            Bricks = bricks;

            Score = 0;
            Lives = 3;
        }
        public void MoveBall()
        {
            Ball.Move();
        }

        public void CheckWallCollision(double canvasWidth)
        {
            double maxX = canvasWidth - Ball.Width;

            if (Ball.X <= 0)
            {
                Ball.X = 0;
                Ball.SpeedX = Math.Abs(Ball.SpeedX);
            }

            if (Ball.X >= maxX)
            {
                Ball.X = maxX;
                Ball.SpeedX = -Math.Abs(Ball.SpeedX);
            }

            if (Ball.Y <= 0)
            {
                Ball.Y = 0;
                Ball.SpeedY = Math.Abs(Ball.SpeedY);
            }
        }
        public void CheckPaddleCollision()
        {
            Rect ballBounds = Ball.Bounds;
            Rect paddleBounds = Paddle.Bounds;

            if (Ball.SpeedY > 0 &&
                ballBounds.IntersectsWith(paddleBounds))
            {
                Ball.Y = Paddle.Y - Ball.Height;

                double ballCenterX = Ball.X + Ball.Width / 2;
                double paddleCenterX = Paddle.X + Paddle.Width / 2;

                double hitPosition =
                    (ballCenterX - paddleCenterX) / (Paddle.Width / 2);

                hitPosition = Math.Clamp(hitPosition, -1, 1);

                Ball.SpeedX = hitPosition * 5;
                Ball.SpeedY = -Math.Abs(Ball.SpeedY);
            }
        }
        public bool CheckBrickCollision()
        {

            Rect ballBounds = Ball.Bounds;

            for (int i = Bricks.Count - 1; i >= 0; i--)
            {
                Brick brick = Bricks[i];

                if (ballBounds.IntersectsWith(brick.Bounds))
                {
                    Ball.SpeedY *= -1;

                    Score += brick.Points;

                    Bricks.RemoveAt(i);

                    BrickDestroyed?.Invoke(brick);

                    return true;
                }
            }

            return false;
        }
        public bool CheckBallLost(double canvasHeight)
        {
            if (Ball.Y > canvasHeight)
            {
                Lives--;

                return true;
            }

            return false;
        }
        public void ResetBall()
        {
            double ballX =
                Paddle.X + (Paddle.Width - Ball.Width) / 2;

            double ballY =
                Paddle.Y - Ball.Height - 2;

            Ball.Reset(ballX, ballY);
        }
    }

}