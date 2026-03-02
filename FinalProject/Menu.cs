using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace FinalProject
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }



        private void Menu_Load(object sender, EventArgs e)
        {
            Program.diet = new Diet();
        }

        private void buttonDiet_Click(object sender, EventArgs e)
        {
            Program.diet.Show();
            this.Hide();
        }
        private void buttonMeasurements_Click(object sender, EventArgs e)
        {
            Measurements measurements = new Measurements();
            measurements.Show();
            this.Hide();

        }
        private void buttonWorkout_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            DialogResult dialogResult = form5.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                this.Hide();
            }
        }

        public void RefreshData()
        {
            labelRemainKcal.Text = Math.Round(Program.remainKcal).ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshData();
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
    }
}
