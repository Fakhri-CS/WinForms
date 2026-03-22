using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Properties;

namespace WindowsFormsApp1
{
    public partial class XO : Form
    {
        public XO()
        {
            InitializeComponent();
        }
        enum enWin { Win, Draw, InProgress }
        bool flag = false;
        int[] arr = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private void Form1_Load(object sender, EventArgs e)
        {
            lblWinner.Text = "In Progress";
        }

        void PPaint(int k)
        {
            switch(k)
            {
                case 1:
                    pictureBox1.BackColor = Color.Green; break;
                case 2:
                    pictureBox2.BackColor = Color.Green; break;
                case 3:
                    pictureBox3.BackColor = Color.Green; break;
                case 4:
                    pictureBox4.BackColor = Color.Green; break;
                case 5:
                    pictureBox5.BackColor = Color.Green; break;
                case 6:
                    pictureBox6.BackColor = Color.Green; break;
                case 7:
                    pictureBox7.BackColor = Color.Green; break;
                case 8:
                    pictureBox8.BackColor = Color.Green; break;
                case 9:
                    pictureBox9.BackColor = Color.Green; break;
            }
        }
        void MarkBox(int x, int y, int z)
        {
            PPaint(x);
            PPaint(y);
            PPaint(z);
        }
        bool IsEqual(int x, int y, int z)
        {
            if (x != 0 && y != 0 && z != 0)
                return (x == y && y == z);
            return false;
        }
        enWin CheckWin()
        {
            /* 0 1 2
               3 4 5
               6 7 8 */


            if (IsEqual(arr[0],arr[1],arr[2]))
            {
                MarkBox(1, 2, 3);
                return enWin.Win;
            }
            if(IsEqual(arr[3], arr[4], arr[5]))
            {
                MarkBox(4, 5, 6);
                return enWin.Win;
            }
            if(IsEqual(arr[6], arr[7], arr[8]))
            {
                MarkBox(7, 8, 9);
                return enWin.Win;
            }
            if (IsEqual(arr[0], arr[4], arr[8]))
            {
                MarkBox(1, 5, 9);
                return enWin.Win;
            }
            if(IsEqual(arr[2], arr[4], arr[6]))
            {
                MarkBox(3, 5, 7);
                return enWin.Win;
            }
            if (IsEqual(arr[0], arr[3], arr[6]))
            {
                MarkBox(1, 4, 7);
                return enWin.Win;
            }
            if(IsEqual(arr[1], arr[4], arr[7]))
            {
                MarkBox(2, 5, 8);
                return enWin.Win;
            }
            if(IsEqual(arr[2], arr[5], arr[8]))
            {
                MarkBox(3, 6, 9);
                return enWin.Win;
            }
            for (int i = 0; i < 9; i++) if (arr[i] == 0) return enWin.InProgress;
            return enWin.Draw;
        }
        void StopGame(string WinnerName)
        {
            gbGame.Enabled = false;
            if (WinnerName != "Draw")
                MessageBox.Show($"The Winner is: {WinnerName}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show($"There is No Winner", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ChangePicture(PictureBox pictureBox)
        {
            if(pictureBox.Enabled)
            {
            pictureBox.Image = flag ? Resources.O : Resources.X;
            flag = !flag;
            }
            lblTurn.Text = flag ? "Player2" : "Player1";

        }
        void PrintResult()
        {
            if (CheckWin() == enWin.Win)
            {
                if (flag)
                {
                    lblWinner.Text = "Player1";
                    lblTurn.Text = "";
                    StopGame("Player1");
                }
                else
                {
                    lblWinner.Text = "Player2";
                    lblTurn.Text = "";
                    StopGame("Player2");
                }
            }
            if (CheckWin() == enWin.InProgress)
            {
                lblWinner.Text = "In Progress";
            }
            if (CheckWin() == enWin.Draw)
            {
                lblWinner.Text = "Draw";
                lblTurn.Text = "";
                StopGame("Draw");
            }
        }
        bool ChangeToXO(int x)
        {
            if (arr[x] == 0)
               { arr[x] = flag ? 2 : 1; return true; }
            else
                {MessageBox.Show("You can't put here!","Error" , MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(0))
                ChangePicture(pictureBox1);
            PrintResult();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(1))
                ChangePicture(pictureBox2);
            PrintResult();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(2))
                ChangePicture(pictureBox3);
            PrintResult();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(3))
                ChangePicture(pictureBox4);
            PrintResult();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(4))
                ChangePicture(pictureBox5);
            PrintResult();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(5))
                ChangePicture(pictureBox6);
            PrintResult();
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(6))
                ChangePicture(pictureBox7);
            PrintResult();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(7))
                ChangePicture(pictureBox8);
            PrintResult();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if(ChangeToXO(8))
                ChangePicture(pictureBox9);
            PrintResult();
        }

        private void gbGame_Enter(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = pictureBox2.Image = pictureBox3.Image = pictureBox4.Image = pictureBox5.Image = pictureBox6.Image = pictureBox7.Image = pictureBox8.Image = pictureBox9.Image = Resources.question_mark_96;
            pictureBox1.BackColor = pictureBox2.BackColor = pictureBox3.BackColor = pictureBox4.BackColor = pictureBox5.BackColor = pictureBox6.BackColor = pictureBox7.BackColor = pictureBox8.BackColor = pictureBox9.BackColor = Color.Transparent;
            gbGame.Enabled = true;
            for (int i = 0; i < 9; i++) arr[i] = 0;
            lblWinner.Text = "In Progress";
            lblTurn.Text = "Player1";
            flag = false;
        }
    }
}
