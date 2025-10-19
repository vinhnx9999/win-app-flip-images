using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Button = System.Windows.Forms.Button;

namespace VinhFlipImages
{
    public partial class FormFlipImages : Form
    {
        private int totalClicks = 0;
        private int picMatched = 0;
        private int yourScore = 0;

        Button[] _buttons;

        private readonly int MAX_ROWS = 20;
        private readonly int MAX_PIC_ROW = 5;

        private readonly int PIC_WIDTH = 100;
        private readonly int PIC_HEIGHT = 70;
        private readonly int PIC_BODER = 5;

        private readonly int NUMBER_OF_SCORE_CORRECT = 10;
        private readonly int NUMBER_OF_SCORE_WRONG = 5;

        public FormFlipImages()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void easyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateBoardGame(5);
        }

        private void difficultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateBoardGame(10);
        }

        private void difficultToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CreateBoardGame(15);
        }

        private void CreateBoardGame(int numberOfImages)
        {
            Random random = new Random();
            ArrayList list = new ArrayList();
            
            InitButtons(numberOfImages);
            int i;

            for (i = 0; i < numberOfImages; i++)
            {
                int j = random.Next(0, MAX_ROWS);
                _buttons[i].Tag = j;
                list.Add(j);
            }

            for (i = numberOfImages; i < numberOfImages * 2; i++)
            {
                int x = random.Next(0, list.Count - 1);
                _buttons[i].Tag = list[x];
                list.RemoveAt(x);
            }
        }

        private void InitButtons(int numberOfImages)
        {
            totalClicks = 0;
            picMatched = 0;
            yourScore = 0;

            int i;
            //Clear controls
            if (_buttons != null)
            {
                for (i = 0; i < _buttons.Length; i++)
                {
                    _buttons[i].Visible = false;
                }
            }
            
            //Add new buttons
            int k = 0, j = 1;
            _buttons = new Button[numberOfImages * 2];

            for (i = 0; i < numberOfImages * 2; i++)
            {
                _buttons[i] = new Button
                {
                    Size = new Size(PIC_WIDTH, PIC_HEIGHT),
                    Text = "",
                    Image = Properties.Resources.Default,  
                    BackgroundImageLayout = ImageLayout.Stretch,
                    Location = new Point(PIC_HEIGHT + k * (PIC_WIDTH + PIC_BODER), PIC_HEIGHT + j * (PIC_HEIGHT + PIC_BODER)),
                    Enabled = false
                };

                _buttons[i].Click += new EventHandler(Button_Click_Event);
                this.Controls.Add(_buttons[i]);
                k++;
                if (k == MAX_PIC_ROW)
                {
                    k = 0; j++;
                }
            }
        }

        public void Button_Click_Event(object sender, EventArgs e)
        {
            Button k = (Button)sender;
            k.Image = Image.FromFile(k.Tag.ToString() + ".jpg");
            totalClicks++; 
            
            k.Enabled = false;
            k.Text = " ";
            ImageMatching();
            CheckGameOver();
        }

        private void CheckGameOver()
        {
            if (picMatched == _buttons.Length / 2)
            {
                //timer1.Stop();
                picMatched = 0;
                ShowRandomMessage(yourScore);
                
                //btnPause.Enabled = false;
                //MessageBox.Show("Trò chơi đã kết thúc! Bạn đã làm rất tốt!\nĐiểm của bạn : " + lblYScore.Text + "\nSố lần Click : " + lblClicks.Text + "\nThời gian chơi: " + progressBar1.Value.ToString(), "Chúc mừng");
                //if (Score > intHighScores[0])
                //{
                //    intHighScores[0] = Score;
                //    //Hiển thị form để người dùng nhập tên
                //    strUser[0] = Interaction.InputBox("Chúc mừng " + lblName.Text + " đã có số điểm cao nhất tính đến thời điểm hiện tại!"
                //    + "\nHãy nhập tên bạn muốn công khai với mọi người", "Điểm cao", "Hãy nhập tên để mọi người biết!", 400, 300);
                //    while (strUser[0].Length > 7)
                //    {
                //        MessageBox.Show("Chỉ được phép nhập dưới 7 kí tự!\nTên này là tên ngắn gọn của bạn hoặc biệt danh!", "Chú ý",
                //            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //        strUser[0] = Interaction.InputBox("Tên của bạn dài quá, nhập lại đi!\nÍt hơn 7 kí tự nhé!", "Điểm cao", "Hãy nhập tên để mọi người biết!", 400, 300);
                //    }
                //}
                //ghi điểm cao vào file highscore trong thư mục bin
                //StreamWriter HighScoreStreamWriter = new StreamWriter(Directory.GetCurrentDirectory() + @"/Data/HighScores.txt", false);
                //for (int g = 0; g < 3; g++)
                //{
                //    HighScoreStreamWriter.WriteLine(intHighScores[g]);
                //}
                //HighScoreStreamWriter.Close();
                //Ghi lại tên của người đạt điểm cao
                //StreamWriter strUserStreamWriter = new StreamWriter(Directory.GetCurrentDirectory() + @"/Data/User.txt", false);
                //for (int h = 0; h < 3; h++)
                //{
                //    strUserStreamWriter.WriteLine(strUser[h]);
                //}
                //strUserStreamWriter.Close();
                //Reset lại điểm của người chơi
                yourScore = 0;
                //lblYScore.Text = Score.ToString();
                //Replay();//Chơi lại
            }
        }

        private void ShowRandomMessage(int yourScore)
        {
            Random random = new Random();
            int num = random.Next(0, 7);
            string str;
            switch (num)
            {
                case 1:
                    str = "You won!";
                    break;
                case 2:
                    str = "Victory is yours!";
                    break;
                case 3:
                    str = "Great job!";
                    break;
                case 4:
                    str = "You did it!";
                    break;
                default:
                    str = "I'm so proud of you!";
                    break;
            }

            MessageBox.Show($"{str} Your score: {yourScore} with {totalClicks} clicks");
        }

        private void ImageMatching()
        {
            for (int i = 0; i < _buttons.Length - 1; i++)
            {
                for (int j = i + 1; j < _buttons.Length; j++)
                {
                    if (_buttons[i].Enabled == false && _buttons[j].Enabled == false)
                    {
                        if (_buttons[i].Tag.ToString() == _buttons[j].Tag.ToString())
                        {
                            //correctSound();
                            System.Threading.Thread.Sleep(500);
                            _buttons[i].Enabled = true;
                            _buttons[j].Enabled = true;
                            _buttons[i].Visible = false;
                            _buttons[j].Visible = false;
                            yourScore += NUMBER_OF_SCORE_CORRECT;
                            picMatched++;
                        }
                        else
                        {
                            //wrongSound();
                            System.Threading.Thread.Sleep(500);
                            _buttons[i].Enabled = true;
                            _buttons[j].Enabled = true;

                            if (yourScore > 0)
                                yourScore -= NUMBER_OF_SCORE_WRONG;

                            _buttons[i].Image = Image.FromFile("Default.jpg");
                            _buttons[j].Image = Image.FromFile("Default.jpg");
                        }
                    }
                    _buttons[i].Text = " ";
                    _buttons[j].Text = " ";
                }
            }
        }
    }
}
