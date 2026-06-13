using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game
{
    public partial class FormXOXO : Form
    {
        #region Datatypes
        int first;
        int type;
        int playerscore;
        int botscore;
        int drawscore;
        string set;
        string playerset;
        string botset;
        string turn;
        bool end = false;
        Random rnd = new Random();
        #endregion

        #region Init Load
        public FormXOXO()
        {
            InitializeComponent();
        }
        private void FormStage1_Load(object sender, EventArgs e)
        {
            first = rnd.Next(0, 2);
            type = rnd.Next(0, 2);
        }
        #endregion

        #region Buttons
        private void btn1_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn1.Text = playerset;
            }
            else
            {
                btn1.Text = botset;
            }
            BOT();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn2.Text = playerset;
            }
            else
            {
                btn2.Text = botset;
            }
            BOT();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn3.Text = playerset;
            }
            else
            {
                btn3.Text = botset;
            }
            BOT();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn4.Text = playerset;
            }
            else
            {
                btn4.Text = botset;
            }
            BOT();
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn5.Text = playerset;
            }
            else
            {
                btn5.Text = botset;
            }
            BOT();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn6.Text = playerset;
            }
            else
            {
                btn6.Text = botset;
            }
            BOT();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn7.Text = playerset;
            }
            else
            {
                btn7.Text = botset;
            }
            BOT();
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn8.Text = playerset;
            }
            else
            {
                btn8.Text = botset;
            }
            BOT();
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (turn == "PLY")
            {
                btn9.Text = playerset;
            }
            else
            {
                btn9.Text = botset;
            }
            BOT();
        }
        #endregion

        #region Start
        private void btnstart_Click(object sender, EventArgs e)
        {
            if (end == true)
            {
                end = false;
                btn1.Text = string.Empty;
                btn2.Text = string.Empty;
                btn3.Text = string.Empty;
                btn4.Text = string.Empty;
                btn5.Text = string.Empty;
                btn6.Text = string.Empty;
                btn7.Text = string.Empty;
                btn8.Text = string.Empty;
                btn9.Text = string.Empty;
                txtA.Text = string.Empty;
            }
            lblongoing.Visible = true;
            btnstart.Enabled = false;
            btn1.Enabled = true;
            btn2.Enabled = true;
            btn3.Enabled = true;
            btn4.Enabled = true;
            btn5.Enabled = true;
            btn6.Enabled = true;
            btn7.Enabled = true;
            btn8.Enabled = true;
            btn9.Enabled = true;

            if (first == 0)
            {
                type = rnd.Next(0, 2);
                if (type == 0)
                {
                    set = "X";
                }
                else
                {
                    set = "O";
                }
                playerset = set;
                lblPlayer.Text = set;
                if (playerset == "X")
                {
                    botset = "O";
                    lblBot.Text = "O";
                }
                else
                {
                    botset = "X";
                    lblBot.Text = "X";
                }
                PLY();
            }
            else
            {
                type = rnd.Next(0, 2);
                if (type == 0)
                {
                    set = "X";
                }
                else
                {
                    set = "O";
                }
                botset = set;
                lblBot.Text = set;
                if (botset == "X")
                {
                    playerset = "O";
                    lblPlayer.Text = "O";
                }
                else
                {
                    playerset = "X";
                    lblPlayer.Text = "X";
                }
                BOT();
            }
        }
        #endregion

        #region CheckWin
        public void CheckWin()
        {
            ///Start///
            //Horizontal
            if (btn1.Text == "X" && btn2.Text == "X" && btn3.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn1.Text == "O" && btn2.Text == "O" && btn3.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (btn4.Text == "X" && btn5.Text == "X" && btn6.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn4.Text == "O" && btn5.Text == "O" && btn6.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (btn7.Text == "X" && btn8.Text == "X" && btn9.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn7.Text == "O" && btn8.Text == "O" && btn9.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            //Vertical
            if (btn1.Text == "X" && btn4.Text == "X" && btn7.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn1.Text == "O" && btn4.Text == "O" && btn7.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (btn2.Text == "X" && btn5.Text == "X" && btn8.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn2.Text == "O" && btn5.Text == "O" && btn8.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (btn3.Text == "X" && btn6.Text == "X" && btn9.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn3.Text == "O" && btn6.Text == "O" && btn9.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            //Cross
            if (btn1.Text == "X" && btn5.Text == "X" && btn9.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn1.Text == "O" && btn5.Text == "O" && btn9.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (btn3.Text == "X" && btn5.Text == "X" && btn7.Text == "X")
            {
                if (playerset == "X")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            else if (btn3.Text == "O" && btn5.Text == "O" && btn7.Text == "O")
            {
                if (playerset == "O")
                {
                    MessageBox.Show("YOU WIN!");
                    txtA.Text = "Player WIN!";
                    playerscore = playerscore + 1;
                }
                else
                {
                    MessageBox.Show("YOU LOSE!");
                    txtA.Text = "Bot WIN!";
                    botscore = botscore + 1;
                }
                EndGame();
            }
            if (end == false)
            {
                if (btn1.Text != string.Empty && btn2.Text != string.Empty && btn3.Text != string.Empty && btn4.Text != string.Empty && btn5.Text != string.Empty && btn6.Text != string.Empty && btn7.Text != string.Empty && btn8.Text != string.Empty && btn9.Text != string.Empty)
                {
                    drawscore = drawscore + 1;
                    MessageBox.Show("DRAW!");
                    txtA.Text = "DRAW!";
                    EndGame();
                }
            }
            ///End///
        }
        #endregion

        #region Turn
        public void PLY()
        {
            CheckWin();
            if (end == false)
            {
                btn1.Enabled = true;
                btn2.Enabled = true;
                btn3.Enabled = true;
                btn4.Enabled = true;
                btn5.Enabled = true;
                btn6.Enabled = true;
                btn7.Enabled = true;
                btn8.Enabled = true;
                btn9.Enabled = true;
                txtA.Text = "Player's turn";
                turn = "PLY";
            }
        }
        public void BOT()
        {
            CheckWin();
            if (end == false)
            {
                btn1.Enabled = false;
                btn2.Enabled = false;
                btn3.Enabled = false;
                btn4.Enabled = false;
                btn5.Enabled = false;
                btn6.Enabled = false;
                btn7.Enabled = false;
                btn8.Enabled = false;
                btn9.Enabled = false;
                turn = "BOT";
                txtA.Text = "Bot's turn";
                BotTurn.Enabled = true;
            }
        }
        #endregion

        #region Bot Moves
        private void BotTurn_Tick(object sender, EventArgs e)
        {
            #region Bot Counter
            //Bot Counter
            if ((btn1.Text == playerset && btn2.Text == playerset && btn3.Text == string.Empty) || (btn1.Text == botset && btn2.Text == botset && btn3.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn3.Text = botset;
                PLY();
            }
            else if ((btn1.Text == playerset && btn3.Text == playerset && btn2.Text == string.Empty) || (btn1.Text == botset && btn3.Text == botset && btn2.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn2.Text = botset;
                PLY();
            }
            else if ((btn2.Text == playerset && btn3.Text == playerset && btn1.Text == string.Empty) || (btn2.Text == botset && btn3.Text == botset && btn1.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn1.Text = botset;
                PLY();
            }
            else if ((btn4.Text == playerset && btn5.Text == playerset && btn6.Text == string.Empty) || (btn4.Text == botset && btn5.Text == botset && btn6.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn6.Text = botset;
                PLY();
            }
            else if ((btn4.Text == playerset && btn6.Text == playerset && btn5.Text == string.Empty) || (btn4.Text == botset && btn6.Text == botset && btn5.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn5.Text = botset;
                PLY();
            }
            else if ((btn5.Text == playerset && btn6.Text == playerset && btn4.Text == string.Empty) || (btn5.Text == botset && btn6.Text == botset && btn4.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn4.Text = botset;
                PLY();
            }
            else if ((btn7.Text == playerset && btn8.Text == playerset && btn9.Text == string.Empty) || (btn7.Text == botset && btn8.Text == botset && btn9.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn9.Text = botset;
                PLY();
            }
            else if ((btn7.Text == playerset && btn9.Text == playerset && btn8.Text == string.Empty) || (btn7.Text == botset && btn9.Text == botset && btn8.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn8.Text = botset;
                PLY();
            }
            else if ((btn8.Text == playerset && btn9.Text == playerset && btn7.Text == string.Empty) || (btn8.Text == botset && btn9.Text == botset && btn7.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn7.Text = botset;
                PLY();
            }
            else if ((btn1.Text == playerset && btn4.Text == playerset && btn7.Text == string.Empty) || (btn1.Text == botset && btn4.Text == botset && btn7.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn7.Text = botset;
                PLY();
            }
            else if ((btn1.Text == playerset && btn7.Text == playerset && btn4.Text == string.Empty) || (btn1.Text == botset && btn7.Text == botset && btn4.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn4.Text = botset;
                PLY();
            }
            else if ((btn2.Text == playerset && btn5.Text == playerset && btn8.Text == string.Empty) || (btn2.Text == botset && btn5.Text == botset && btn8.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn8.Text = botset;
                PLY();
            }
            else if ((btn2.Text == playerset && btn8.Text == playerset && btn5.Text == string.Empty) || (btn2.Text == botset && btn8.Text == botset && btn5.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn5.Text = botset;
                PLY();
            }
            else if ((btn5.Text == playerset && btn8.Text == playerset && btn2.Text == string.Empty) || (btn5.Text == botset && btn8.Text == botset && btn2.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn2.Text = botset;
                PLY();
            }
            else if ((btn3.Text == playerset && btn6.Text == playerset && btn9.Text == string.Empty) || (btn3.Text == botset && btn6.Text == botset && btn9.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn9.Text = botset;
                PLY();
            }
            else if ((btn3.Text == playerset && btn9.Text == playerset && btn6.Text == string.Empty) || (btn3.Text == botset && btn9.Text == botset && btn6.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn6.Text = botset;
                PLY();
            }
            else if ((btn6.Text == playerset && btn9.Text == playerset && btn3.Text == string.Empty) || (btn6.Text == botset && btn9.Text == botset && btn3.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn3.Text = botset;
                PLY();
            }
            else if ((btn1.Text == playerset && btn5.Text == playerset && btn9.Text == string.Empty) || (btn1.Text == botset && btn5.Text == botset && btn9.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn9.Text = botset;
                PLY();
            }
            else if ((btn1.Text == playerset && btn9.Text == playerset && btn5.Text == string.Empty) || (btn1.Text == botset && btn9.Text == botset && btn5.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn5.Text = botset;
                PLY();
            }
            else if ((btn5.Text == playerset && btn9.Text == playerset && btn1.Text == string.Empty) || (btn5.Text == botset && btn9.Text == botset && btn1.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn1.Text = botset;
                PLY();
            }
            else if ((btn4.Text == playerset && btn5.Text == playerset && btn7.Text == string.Empty) || (btn4.Text == botset && btn5.Text == botset && btn7.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn7.Text = botset;
                PLY();
            }
            else if ((btn4.Text == playerset && btn7.Text == playerset && btn5.Text == string.Empty) || (btn4.Text == botset && btn7.Text == botset && btn5.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn5.Text = botset;
                PLY();
            }
            else if ((btn5.Text == playerset && btn7.Text == playerset && btn4.Text == string.Empty) || (btn5.Text == botset && btn7.Text == botset && btn4.Text == string.Empty))
            {
                BotTurn.Enabled = false;
                btn4.Text = botset;
                PLY();
            }
            #endregion

            #region Bot Decision
            else
            {
                //Bot Decision
                int decision = rnd.Next(1, 10);
                if (decision == 1)
                {
                    if (btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn2.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn3.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn4.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn7.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn5.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn1.Text != string.Empty && btn9.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 2)
                {
                    if (btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn1.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn3.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn5.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn2.Text != string.Empty && btn8.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 3)
                {
                    if (btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn2.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn1.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn6.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn9.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn5.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn3.Text != string.Empty && btn7.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 4)
                {
                    if (btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn5.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn6.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn1.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn4.Text != string.Empty && btn7.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 5)
                {
                    if (btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn1.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn9.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn2.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn8.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn3.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn7.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn4.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn5.Text != string.Empty && btn6.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 6)
                {
                    if (btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn5.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn4.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn3.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn6.Text != string.Empty && btn9.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 7)
                {
                    if (btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn8.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn9.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn5.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn3.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn4.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn7.Text != string.Empty && btn1.Text != string.Empty && btn4.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn4.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 8)
                {
                    if (btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn9.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn7.Text != string.Empty && btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn5.Text != string.Empty && btn2.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn2.Text = botset;
                        PLY();
                    }
                    else if (btn8.Text != string.Empty && btn2.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (decision == 9)
                {
                    if (btn9.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn9.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn8.Text != string.Empty && btn7.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn7.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn7.Text != string.Empty && btn8.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn8.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn5.Text != string.Empty && btn1.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn1.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn1.Text != string.Empty && btn5.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn5.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn6.Text != string.Empty && btn3.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn3.Text = botset;
                        PLY();
                    }
                    else if (btn9.Text != string.Empty && btn3.Text != string.Empty && btn6.Text == string.Empty)
                    {
                        BotTurn.Enabled = false;
                        btn6.Text = botset;
                        PLY();
                    }
                    else
                    {
                        return;
                    }
                }
            }
            #endregion
        }
        #endregion

        #region Check
        private void Check_Tick(object sender, EventArgs e)
        {
            if (btn1.Text != string.Empty)
            {
                btn1.Enabled = false;
            }
            if (btn2.Text != string.Empty)
            {
                btn2.Enabled = false;
            }
            if (btn3.Text != string.Empty)
            {
                btn3.Enabled = false;
            }
            if (btn4.Text != string.Empty)
            {
                btn4.Enabled = false;
            }
            if (btn5.Text != string.Empty)
            {
                btn5.Enabled = false;
            }
            if (btn6.Text != string.Empty)
            {
                btn6.Enabled = false;
            }
            if (btn7.Text != string.Empty)
            {
                btn7.Enabled = false;
            }
            if (btn8.Text != string.Empty)
            {
                btn8.Enabled = false;
            }
            if (btn9.Text != string.Empty)
            {
                btn9.Enabled = false;
            }
        }
        #endregion

        #region EndGame
        public void EndGame()
        {
            first = rnd.Next(0, 2);
            type = rnd.Next(0, 2);
            lblpscore.Text = playerscore.ToString();
            lblbscore.Text = botscore.ToString();
            lbldraw.Text = drawscore.ToString();
            end = true;
            BotTurn.Enabled = false;
            btn1.Enabled = false;
            btn2.Enabled = false;
            btn3.Enabled = false;
            btn4.Enabled = false;
            btn5.Enabled = false;
            btn6.Enabled = false;
            btn7.Enabled = false;
            btn8.Enabled = false;
            btn9.Enabled = false;
            lblongoing.Visible = false;
            btnstart.Enabled = true;
            btnstart.ButtonText = "Play Again";
        }
        #endregion
    }
}
