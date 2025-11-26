using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO_Game_Training.Properties;

namespace XO_Game_Training
{
    public partial class Form1 : Form
    {
        stGameStatus GameStatus;
        enum enPlayer { Player1, Player2  };
        public Form1()
        {
            InitializeComponent();
        }

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;

        }


        enPlayer PlayerTurn = enPlayer.Player1; 
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.White;

            Pen Pen = new Pen(White);
            Pen.Width = 10;

            // Pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 400, 50, 400, 500);
            e.Graphics.DrawLine(Pen, 550, 50, 550, 500);

            e.Graphics.DrawLine(Pen, 700, 200, 250, 200);
            e.Graphics.DrawLine(Pen, 700, 350, 250, 350);
           
        }

        void EndGame()
        {
            lblTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player 1";
                    break;


                case enWinner.Player2:
                    lblWinner.Text = "Player 2";
                    break;

                default:
                    lblWinner.Text = "Draw";
                    break;


            }
            MessageBox.Show("Game Over", "Game Over");
        }

        public  bool checkValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?"  && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag .ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }

               
                else if (btn1.Tag .ToString() == "O")
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }

                else
                {
                    GameStatus.Winner = enWinner.Draw;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }

            

                
            }

            else

            {
                return false;
            }
        }

        public  void CheckWinner()
        {
          if (checkValues(button1, button2, button3)) 
          return;

          if (checkValues(button4, button5, button6)) 
          return;

          if (checkValues(button7, button8, button9)) 
          return;



      
          if (checkValues(button1, button4, button7)) 
          return;

          if (checkValues(button2, button5, button8)) 
          return;

          if (checkValues(button3, button6, button9)) 
          return;



      
          if (checkValues(button1, button5, button9)) 
          return;

            if (checkValues(button3, button5, button7))
                return;

            

        }

        public void ChangeImage(Button btn)
        {

            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:

                        btn.Image = Resources.X;
                        btn.Tag = "X";
                        lblTurn.Text = "Player 2";
                        PlayerTurn = enPlayer.Player2;
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;
                
                
                    case enPlayer.Player2:

                        btn.Image = Resources.O;
                        btn.Tag = "O";
                        lblTurn.Text = "Player 1";
                        PlayerTurn = enPlayer.Player1;
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;


                }


            }

            else 
            {
                MessageBox.Show("Wrong Choice", "Error",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (GameStatus.PlayCount == 9 && GameStatus.Winner == enWinner.GameInProgress)
            {
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }


        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage( (Button) sender);
        }

        void ResetButton(Button btn)
        {
            btn.Tag = "?";
            btn.Image = Resources.question_mark;
            btn.BackColor = Color.Transparent;

        }

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);

            lblTurn.Text = "Player 1";
            lblWinner.Text = "In Progress";

            GameStatus.PlayCount = 0;
            GameStatus.Winner = enWinner.GameInProgress;
            GameStatus.GameOver = false;  
            PlayerTurn = enPlayer.Player1;
        }

        private void lblWinner_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GameStatus = new stGameStatus();
            GameStatus.Winner = enWinner.GameInProgress;
            GameStatus.GameOver = false;
            GameStatus.PlayCount = 0;

        }
    }
}
