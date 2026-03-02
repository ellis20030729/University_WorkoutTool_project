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
    public partial class Form6 : Form
    {
        public String choose;
        public Form6()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            choose = "Resume";
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            choose = "Restart";
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Workout.Self.choose = "Leave";
            choose = "Leave";
            this.Close();
        }

        private void Form6_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (choose == "Restart")
            {
                Workout.Self.time = 30;
                Workout.Self.clock.Text = "30";
                Workout.Self.timer1.Start();
                Workout.Self.media.Ctlcontrols.play();
            }
            else if (choose == "Leave")
            {
                Workout.Self.Close();
                Program.menu.Show();
            }
            else
            {
                Workout.Self.timer1.Start();
                Workout.Self.media.Ctlcontrols.play();
            }
        }
    }
}
