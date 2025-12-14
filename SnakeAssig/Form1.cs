using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace SnakeAssig
{
    public partial class Form1 : Form
    {
        List<Point> snake = new List<Point>();
        Point food;
        int score = 0;
        int highScore = 0;

        int cellSize = 20;
        int gridWidth;
        int gridHeight;


        int level = 1;


        enum Direction { Up, Down, Left, Right }
        Direction direction = Direction.Right;

        enum FoodType { Normal, Fast, Slow, Bonus }
        FoodType currentFoodType;


        Random rand = new Random();
        bool gameOver = false;
        bool isPaused = false;

        // A flag to prevent multiple direction changes inside one tick
        bool pendingDirectionChange = false;
        public Form1()
        {
            InitializeComponent();
            this.pnlGame.DoubleBuffered(true);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            gridWidth = pnlGame.Width / cellSize;   // 585 / 20 = 29 cells
            gridHeight = pnlGame.Height / cellSize; // 400 / 20 = 20 cells

            ResetGame();
            ResetGame();
        }
        private void ResetGame()
        {
            snake.Clear();
            score = 0;
            lblScore.Text = "Score: 0";
            lblGameOver.Visible = false;
            //   lblInstructions.Visible = false; // if you have it

            // Starting snake of length 3 (center)
            int startX = gridWidth / 2;
            int startY = gridHeight / 2;

            snake.Add(new Point(startX, startY));
            snake.Add(new Point(startX - 1, startY));
            snake.Add(new Point(startX - 2, startY));

            direction = Direction.Right;
            gameOver = false;
            isPaused = false;
            pendingDirectionChange = false;

            SpawnFood();

            // enable/disable buttons
            btnPause.Visible = true;
            btnRestart.Visible = true;
            btnStart.Visible = true;

            btnPause.Enabled = true;
            btnRestart.Enabled = false;  // restart disabled while playing
            btnStart.Enabled = false;

            timer1.Interval = 150; // starting speed
            timer1.Start();
        }
        void SpawnFood()
        {
            while (true)
            {
                int x = rand.Next(0, gridWidth);
                int y = rand.Next(0, gridHeight);

                Point p = new Point(x, y);

                if (!snake.Contains(p))
                {
                    food = p;

                    int type = rand.Next(0, 4); // 0–3 random
                    currentFoodType = (FoodType)type;

                    break;
                }
            }
        }

        void HandleFoodEffect()
        {
            switch (currentFoodType)
            {
                case FoodType.Normal:
                    score += 10;
                    break;

                case FoodType.Fast:
                    score += 20;
                    timer1.Interval = Math.Max(40, timer1.Interval - 20);
                    break;

                case FoodType.Slow:
                    score += 30;
                    timer1.Interval += 20;
                    break;

                case FoodType.Bonus:
                    score += 50;
                    break;
            }
        }



        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Optional: draw faint grid lines
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    Rectangle rect = new Rectangle(
                        x * cellSize,
                        y * cellSize,
                        cellSize,
                        cellSize
                    );
                    using (Pen p = new Pen(Color.FromArgb(30, Color.White)))
                        g.DrawRectangle(p, rect);
                }
            }


            // Draw food
            Rectangle foodRect = new Rectangle(food.X * cellSize, food.Y * cellSize, cellSize, cellSize);
            Brush foodBrush = Brushes.Red;

            switch (currentFoodType)
            {
                case FoodType.Fast:
                    foodBrush = Brushes.Yellow;
                    break;

                case FoodType.Slow:
                    foodBrush = Brushes.Blue;
                    break;

                case FoodType.Bonus:
                    foodBrush = Brushes.Green;
                    break;
            }

            g.FillEllipse(foodBrush, foodRect);


            // Draw snake
            for (int i = 0; i < snake.Count; i++)
            {
                var s = snake[i];
                Rectangle r = new Rectangle(s.X * cellSize, s.Y * cellSize, cellSize, cellSize);
                if (i == 0) g.FillRectangle(Brushes.GreenYellow, r); // head
                else g.FillRectangle(Brushes.Green, r); // body
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (snake[0] == food)
            {
                HandleFoodEffect();
                lblScore.Text = "Score: " + score;
                SpawnFood();
            }
            if (gameOver || isPaused) return;

            MoveSnake();
            UpdateLevel();
            pendingDirectionChange = false; // allow direction change next tick
            pnlGame.Invalidate(); // cause redraw

        }
        private void MoveSnake()
        {
            Point head = snake[0];
            Point newHead = head;

            switch (direction)
            {
                case Direction.Up:
                    newHead = new Point(head.X, head.Y - 1);
                    break;
                case Direction.Down:
                    newHead = new Point(head.X, head.Y + 1);
                    break;
                case Direction.Left:
                    newHead = new Point(head.X - 1, head.Y);
                    break;
                case Direction.Right:
                    newHead = new Point(head.X + 1, head.Y);
                    break;
            }

            // Wall collision
            if (newHead.X < 0 || newHead.X >= gridWidth ||
     newHead.Y < 0 || newHead.Y >= gridHeight)
            {
                EndGame();
                return;
            }


            // Self collision
            if (snake.Contains(newHead))
            {
                EndGame();
                return;
            }

            // Add new head
            snake.Insert(0, newHead);

            // Eat food?
            if (newHead == food)
            {
                HandleFoodEffect();
                UpdateScoreLabels();
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);  // normal movement
            }

        }

        private void EndGame()
        {
            gameOver = true;
            timer1.Stop();

            if (score > highScore) highScore = score;

            lblGameOver.Visible = true;
            lblGameOver.Text = $"GAME OVER\nScore: {score}";
            btnStart.Enabled = true;
            btnRestart.Enabled = true;
            btnPause.Enabled = false;

            btnStart.Visible = true;
            btnRestart.Visible = true;
            btnPause.Visible = true;

            UpdateScoreLabels();
        }
        private void UpdateScoreLabels()
        {
            lblScore.Text = $"Score: {score}";
            lblHighScore.Text = $"High Score: {highScore}";
        }

        void UpdateLevel()
        {
            if (score >= level * 50)
            {
                level++;
                timer1.Interval = Math.Max(40, timer1.Interval - 10);
                lblLevel.Text = "Level: " + level;
            }
        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (gameOver) return;

            isPaused = !isPaused;
            if (isPaused)
            {
                timer1.Stop();
                btnPause.Text = "Resume";
            }
            else
            {
                timer1.Start();
                btnPause.Text = "Pause";
            }

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (isPaused || gameOver) return base.ProcessCmdKey(ref msg, keyData);

            if (pendingDirectionChange) return base.ProcessCmdKey(ref msg, keyData);

            Direction newDir = direction;

            switch (keyData)
            {
                case Keys.Up:
                    newDir = Direction.Up; break;
                case Keys.Down:
                    newDir = Direction.Down; break;
                case Keys.Left:
                    newDir = Direction.Left; break;
                case Keys.Right:
                    newDir = Direction.Right; break;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            // Prevent instant 180-degree reversal
            if ((direction == Direction.Up && newDir == Direction.Down) ||
                (direction == Direction.Down && newDir == Direction.Up) ||
                (direction == Direction.Left && newDir == Direction.Right) ||
                (direction == Direction.Right && newDir == Direction.Left))
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            direction = newDir;
            pendingDirectionChange = true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
// Extension to turn on double buffering for controls (optional)
public static class ControlExtensions
{
    public static void DoubleBuffered(this Control c, bool setting)
    {
        System.Reflection.PropertyInfo aProp =
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        aProp.SetValue(c, setting, null);
    }
}
