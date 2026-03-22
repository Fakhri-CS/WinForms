using System;
using System.Collections.Generic;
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
    public partial class MemoryGame : Form
    {
        private Image[] Images = {Properties.Resources.Book, Properties.Resources.Boy, Properties.Resources.Girl, Properties.Resources.Pen, Properties.Resources.X, Properties.Resources.O, Properties.Resources.cat, Properties.Resources.tree, Properties.Resources.QuestionMark };
        private int[] Frequency = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private byte DescendingCountToStartGame = 5, timeToGoToGame = 0, RightImages = 0, ProgressTime_SecondSection = 0, ProgressTime_MinutesSection = 0;
        private int BtnTag1 = -1, BtnTag2 = - 1;
        public MemoryGame()
        {
            InitializeComponent();
        }
        private void Distribute_Images()
        {
            Random random = new Random();
            foreach(Control control in panel1.Controls)
            {
                if(control is Button button)
                {
                    int imgNum = random.Next(0, 8);
                    while (Frequency[imgNum] == 2) imgNum = random.Next(0, 8);
                    button.Tag = imgNum;
                    Frequency[imgNum]++;
                }
            }
        }
        private void Hide_Images()
        {
            foreach(Control control in panel1.Controls)
            {
                if(control is Button button)
                {
                    button.BackgroundImage = Images[8];
                }
            }
        }
        private void Show_Images()
        {
            foreach (Control control in panel1.Controls)
            {
                if (control is Button button)
                {
                    button.BackgroundImage = Images[(int)button.Tag];
                    button.Enabled = false;
                }
            }
        }
        private void EnableOrDisable_Images(bool flag)
        {
            foreach (Control control in panel1.Controls)
            {
                if (control is Button button)
                   button.Enabled = flag;
            }
        }
        private void Start_Game()
        {
            TimeToStartGame.Enabled = false;
            Hide_Images();
            lblGameInfo.Text = "Game is running";
            ProgressTime.Enabled = true;
            EnableOrDisable_Images(true);
        }
        private void MemoryGame_Load(object sender, EventArgs e)
        {
            Distribute_Images();
            Hide_Images();
            EnableOrDisable_Images(false);
        }
        private void Hide_TwoImg()
        {
            foreach (Control control in panel1.Controls)
            {
                if (control is Button button)
                {
                    if ((int)button.Tag == BtnTag1 || (int)button.Tag == BtnTag2)
                    {
                        button.BackgroundImage = Images[8];
                    }
                    button.Enabled = true;
                }
            }
            TimeToHideCards.Enabled = false;
        }
        private void FinishGame()
        {
            ProgressTime.Enabled = false;
            var x = MessageBox.Show("You Finished at: " + lblTimer.Text, "Game Finish", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (x == DialogResult.OK) Restart();
        }
        private void Button_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (button.BackgroundImage != Images[8])
                    return;
            }
                ((Button)sender).BackgroundImage = Images[(int)((Button)sender).Tag];
                if (BtnTag1 == -1) { BtnTag1 = (int)((Button)sender).Tag; } 
                else if (BtnTag1 != -1 && BtnTag2 == -1) { BtnTag2 = (int)((Button)sender).Tag; }
                if (BtnTag1 != -1 && BtnTag2 != -1)
                {
                    if(BtnTag1 == BtnTag2)
                    {
                        RightImages += 2;
                        if (RightImages == 16)
                            FinishGame();
                        BtnTag1 = BtnTag2 = -1;
                    }
                    else
                    {
                        EnableOrDisable_Images(false);
                        TimeToHideCards.Enabled = true;
                    }
                }
            
        }
        private void ResetFrequency()
        {
            for (int i = 0; i < Frequency.Length; i++)
                Frequency[i] = 0;
        }
        private void Restart()
        {
            Hide_Images();
            btnPlay.Enabled = true;
            EnableOrDisable_Images(false);
            ProgressTime_MinutesSection = ProgressTime_SecondSection = timeToGoToGame = RightImages = 0;
            DescendingCountToStartGame = 5;
            BtnTag1 = BtnTag2 = -1;
            ResetFrequency();
            Distribute_Images();
            lblTimer.Text = lblGameInfo.Text = "";
            ProgressTime.Enabled = TimeToGoToGame.Enabled = TimeToHideCards.Enabled = TimeToStartGame.Enabled = false;
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
           var x =  MessageBox.Show("Are you sure to restart?", "Restart", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (x == DialogResult.Yes) Restart();
        }

        private void TimeToStartGame_Tick(object sender, EventArgs e)
        {
           if (DescendingCountToStartGame > 0)
           {
                DescendingCountToStartGame--;
                lblTimer.Text = "The Game will Start in " + DescendingCountToStartGame.ToString();
           }
            else
                Start_Game();
        }

        private void ProgressTime_Tick(object sender, EventArgs e)
        {
            if (ProgressTime_SecondSection != 0 && ProgressTime_SecondSection % 60 == 0) ProgressTime_MinutesSection++;
            ProgressTime_SecondSection++;
            lblTimer.Text = ProgressTime_MinutesSection.ToString() + " : " + (ProgressTime_SecondSection % 60).ToString();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            btnPlay.Enabled = false;
            TimeToGoToGame.Enabled = true;
            lblGameInfo.Text = "Take a Look in the pictures.";
            Show_Images();
        }

        private void TimeToHideCards_Tick(object sender, EventArgs e)
        {
            Hide_TwoImg();
            BtnTag1 = BtnTag2 = -1;
        }

        private void TimeToGoToGame_Tick(object sender, EventArgs e)
        {
            if (timeToGoToGame < 3)
            {
                timeToGoToGame++;
            }
            else
            {
                TimeToStartGame.Enabled = true;
                TimeToGoToGame.Enabled = false;
            }
        }
    }
}
