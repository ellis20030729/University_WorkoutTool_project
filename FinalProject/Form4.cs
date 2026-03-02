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
    public partial class Form4 : Form
    {
        int time = 10;
        public Form4()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Workout.Self.Show();
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            clock.Text = time.ToString();
            if (time <= 0)
            {
                Workout.Self.Show();
                this.Close();
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            clock.Text = time.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            time += 20;
            clock.Text = time.ToString();
        }

        private void Form4_FormClosing(object sender, FormClosingEventArgs e)
        {
            Workout.Self.time = 30;
            Workout.Self.clock.Text = "30";
            Workout.Self.timer1.Start();
            Workout.Self.check();
            Workout.Self.media.Ctlcontrols.play();
        }

        private void labelMinimun_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void labelExit_Click(object sender, EventArgs e)
        {
            Workout.Self.Show();
            this.Close();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            pictureBoxPenguin.Location = new Point(pictureBoxPenguin.Location.X + 1, pictureBoxPenguin.Location.Y);
            if (pictureBoxPenguin.Location.X >= 449) pictureBoxPenguin.Location = new Point(-91, pictureBoxPenguin.Location.Y);
        }
    }
}
