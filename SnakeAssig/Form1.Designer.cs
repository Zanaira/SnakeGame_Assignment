namespace SnakeAssig
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlGame = new Panel();
            lblGameOver = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            lblHighScore = new Label();
            btnStart = new Button();
            btnRestart = new Button();
            btnPause = new Button();
            lblLevel = new Label();
            pnlGame.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGame
            // 
            pnlGame.BackColor = SystemColors.Desktop;
            pnlGame.Controls.Add(lblGameOver);
            pnlGame.Location = new Point(20, 20);
            pnlGame.Name = "pnlGame";
            pnlGame.Size = new Size(585, 400);
            pnlGame.TabIndex = 0;
            pnlGame.Paint += pnlGame_Paint;
            // 
            // lblGameOver
            // 
            lblGameOver.AutoSize = true;
            lblGameOver.Font = new Font("Stencil", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGameOver.ForeColor = Color.Firebrick;
            lblGameOver.Location = new Point(145, 72);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(259, 52);
            lblGameOver.TabIndex = 3;
            lblGameOver.Text = "Game Over";
            lblGameOver.Visible = false;
            // 
            // timer1
            // 
            timer1.Interval = 400;
            timer1.Tick += timer1_Tick;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(633, 25);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(114, 29);
            lblScore.TabIndex = 1;
            lblScore.Text = "Score: 0";
            // 
            // lblHighScore
            // 
            lblHighScore.AutoSize = true;
            lblHighScore.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHighScore.Location = new Point(633, 55);
            lblHighScore.Name = "lblHighScore";
            lblHighScore.Size = new Size(181, 29);
            lblHighScore.TabIndex = 2;
            lblHighScore.Text = "High Score: 0";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(633, 195);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 3;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(633, 275);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(112, 34);
            btnRestart.TabIndex = 4;
            btnRestart.Text = "ReStart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Visible = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(633, 235);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(112, 34);
            btnPause.TabIndex = 5;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Visible = false;
            btnPause.Click += btnPause_Click;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLevel.Location = new Point(633, 92);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(109, 29);
            lblLevel.TabIndex = 6;
            lblLevel.Text = "Level: 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 644);
            Controls.Add(lblLevel);
            Controls.Add(btnPause);
            Controls.Add(btnRestart);
            Controls.Add(btnStart);
            Controls.Add(lblHighScore);
            Controls.Add(lblScore);
            Controls.Add(pnlGame);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            pnlGame.ResumeLayout(false);
            pnlGame.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlGame;
        private System.Windows.Forms.Timer timer1;
        private Label lblScore;
        private Label lblGameOver;
        private Label lblHighScore;
        private Button btnStart;
        private Button btnRestart;
        private Button btnPause;
        private Label lblLevel;
    }
}
