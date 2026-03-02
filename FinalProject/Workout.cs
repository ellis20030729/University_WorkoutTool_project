using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Workout : Form
    {
        public static Workout Self;
        public int time = 30;
        public int exercise = 0;
        int now = 0;
        public string source;
        public Workout(int x)
        {
            InitializeComponent();
            Self = this;
            exercise = x;
            if (x == 0)
            {
                source = "chest1.MOV";
                title.Text = "槌式平舉";
            }
            else if (x == 1)
            {
                source = "chest11.MOV";
                title.Text = "膝蓋俯臥撐";
            }
            else if (x == 2)
            {
                source = "arms1.MOV";
                title.Text = "啞鈴彎舉";
            }
            else if (x == 3)
            {
                source = "arms11.MOV";
                title.Text = "地板雙臂屈伸";
            }
            else if (x == 4)
            {
                source = "abs1.MOV";
                title.Text = "屈膝捲腹";
            }
            else if (x == 5)
            {
                source = "back1.MOV";  
                title.Text = "硬舉";
            }
            else if (x == 6)
            {
                source = "back11.MOV";
                title.Text = "直臂挺身";
            }
            else if (x == 7)
            {
                source = "legs1.MOV";
                title.Text = "酒杯深蹲";
            }
            else if (x == 8)
            {
                source = "legs11.MOV";
                title.Text = "深蹲";
            }
            media.URL = source;
            media.settings.setMode("loop", true);
            media.settings.volume = 0;
            media.settings.mute = true;
            media.Ctlcontrols.stop();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            media.Ctlcontrols.pause();
            Form6 form6 = new Form6();
            form6.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            media.Ctlcontrols.pause();
            DialogResult result;
            result = MessageBox.Show("確定要回到主畫面嗎", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                this.Close();
                Program.menu.Show();
                return;
            }
            else
            {
                timer1.Start();
                media.Ctlcontrols.play();
                return;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            clock.Text = time.ToString();
            if (time <= 0)
            {
                now++;
                timer1.Stop();
                media.Ctlcontrols.stop();
                if (now >= 5)
                {
                    MessageBox.Show("恭喜完成訓練\n按下確認後返回主畫面");
                    this.Close();
                    Program.menu.Show();
                    return;
                }
                Form4 form4 = new Form4();
                form4.Show();
                this.Hide();
            }
        }

        public void check()
        {
            if (exercise == 0)
            {
                switch (now)
                {
                    case 0: source = "chest1.MOV"; title.Text = "槌式平舉"; break;
                    case 1: source = "chest2.MOV"; title.Text = "啞鈴過頭拉"; break;
                    case 2: source = "chest3.MOV"; title.Text = "啞鈴胸推"; break;
                    case 3: source = "chest4.MOV"; title.Text = "中握距握推"; break;
                    case 4: source = "chest5.MOV"; title.Text = "啞鈴飛鳥"; break;
                }
            }
            else if (exercise == 1)
            {
                switch (now)
                {
                    case 0: source = "chest11.MOV"; title.Text = "膝蓋俯臥撐"; break;
                    case 1: source = "chest12.MOV"; title.Text = "俯臥撐"; break;
                    case 2: source = "chest13.MOV"; title.Text = "寬距俯臥撐"; break;
                    case 3: source = "chest14.MOV"; title.Text = "手高位俯臥撐"; break;
                    case 4: source = "chest15.MOV"; title.Text = "腳高位俯臥撐"; break;
                }
            }
            else if (exercise == 2)
            {
                switch (now)
                {
                    case 0: source = "arms1.MOV"; title.Text = "啞鈴彎舉"; break;
                    case 1: source = "arms2.MOV"; title.Text = "啞鈴斜彎舉"; break;
                    case 2: source = "arms3.MOV"; title.Text = "俯身臂曲伸"; break;
                    case 3: source = "arms4.MOV"; title.Text = "槌式彎舉"; break;
                    case 4: source = "arms5.MOV"; title.Text = "過頭臂曲伸"; break;
                }
            }
            else if (exercise == 3)
            {
                switch (now)
                {
                    case 0: source = "arms11.MOV"; title.Text = "地板雙臂屈伸"; break;
                    case 1: source = "arms12.MOV"; title.Text = "窄版伏地挺身"; break;
                    case 2: source = "arms13.MOV"; title.Text = "反向撐體"; break;
                    case 3: source = "arms14.MOV"; title.Text = "伏地挺身"; break;
                    case 4: source = "arms15.MOV"; title.Text = "反手伏地挺身"; break;
                }
            }
            else if (exercise == 4)
            {
                switch (now)
                {
                    case 0: source = "abs1.MOV"; title.Text = "屈膝捲腹"; break;
                    case 1: source = "abs2.MOV"; title.Text = "雙抬腿"; break;
                    case 2: source = "abs3.MOV"; title.Text = "俄羅斯轉體"; break;
                    case 3: source = "abs4.MOV"; title.Text = "左右觸腳踝"; break;
                    case 4: source = "abs5.MOV"; title.Text = "棒式"; break;
                }
            }
            else if (exercise == 5)
            {
                switch (now)
                {
                    case 0: source = "back1.MOV"; title.Text = "硬舉"; break;
                    case 1: source = "back2.MOV"; title.Text = "前傾飛鳥"; break;
                    case 2: source = "back3.MOV"; title.Text = "啞鈴划船"; break;
                    case 3: source = "back4.MOV"; title.Text = "左側啞鈴划船"; break;
                    case 4: source = "back4.MOV"; title.Text = "右側啞鈴划船"; break;
                }
            }
            else if (exercise == 6)
            {
                switch (now)
                {
                    case 0: source = "back11.MOV"; title.Text = "直臂挺身"; break;
                    case 1: source = "back12.MOV"; title.Text = "支撐轉體"; break;
                    case 2: source = "back13.MOV"; title.Text = "Y伸展"; break;
                    case 3: source = "back14.MOV"; title.Text = "W伸展"; break;
                    case 4: source = "back15.MOV"; title.Text = "舉肘"; break;
                }
            }
            else if (exercise == 7)
            {
                switch (now)
                {
                    case 0: source = "legs1.MOV"; title.Text = "酒杯深蹲"; break;
                    case 1: source = "legs2.MOV"; title.Text = "硬舉"; break;
                    case 2: source = "legs3.MOV"; title.Text = "啞鈴弓步"; break;
                    case 3: source = "legs4.MOV"; title.Text = "腿部彎舉"; break;
                    case 4: source = "legs5.MOV"; title.Text = "啞鈴提踵"; break;
                }
            }
            else if (exercise == 8)
            {
                switch (now)
                {
                    case 0: source = "legs11.MOV"; title.Text = "深蹲"; break;
                    case 1: source = "legs12.MOV"; title.Text = "弓步"; break;
                    case 2: source = "legs13.MOV"; title.Text = "跳躍"; break;
                    case 3: source = "legs14.MOV"; title.Text = "蹲跳"; break;
                    case 4: source = "legs15.MOV"; title.Text = "腳開合跳"; break;
                }
            }
            media.URL = source;
        }

        private void last_Click(object sender, EventArgs e)
        {
            now--;
            timer1.Stop();
            media.Ctlcontrols.pause();
            if (now < 0)
            {
                MessageBox.Show("沒有上一個動作了！");
                now = 0;
                timer1.Start();
                media.Ctlcontrols.play();
                return;
            }
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void next_Click(object sender, EventArgs e)
        {
            now++;
            timer1.Stop();
            media.Ctlcontrols.pause();
            if (now >= 5)
            {
                DialogResult result;
                result = MessageBox.Show("沒有下一個動作了\n請問要結束此訓練嗎？", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    this.Close();
                    Program.menu.Show();
                    return;
                }
                else
                {
                    now = 4;
                    timer1.Start();
                    media.Ctlcontrols.play();
                    return;
                }
            }
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void labelExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Environment.Exit(0);
        }

        private void labelMinimun_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void buttonMeasurements_Click(object sender, EventArgs e)
        {
            Measurements measurements = new Measurements();
            measurements.Show();
            this.Close();
        }

        private void buttonDiet_Click(object sender, EventArgs e)
        {
            Program.diet.Show();
            this.Close();
        }
    }
}
