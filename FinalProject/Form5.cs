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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            //Muscle of back
            int choose = 0;
            if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("請選擇選項！");
                return;
            }
            if (comboBox1.Text.Equals("Chest") && comboBox2.Text.Equals("Yes"))
            {
                choose = 0;
            }
            else if (comboBox1.Text.Equals("Chest") && comboBox2.Text.Equals("No"))
            {
                choose = 1;
            }
            else if (comboBox1.Text.Equals("Arms") && comboBox2.Text.Equals("Yes"))
            {
                choose = 2;
            }
            else if (comboBox1.Text.Equals("Arms") && comboBox2.Text.Equals("No"))
            {
                choose = 3;
            }
            else if (comboBox1.Text.Equals("Abs") && comboBox2.Text.Equals("No"))
            {
                choose = 4;
            }
            else if (comboBox1.Text.Equals("Muscle of back") && comboBox2.Text.Equals("Yes"))
            {
                choose = 5;
            }
            else if (comboBox1.Text.Equals("Muscle of back") && comboBox2.Text.Equals("No"))
            {
                choose = 6;
            }
            else if (comboBox1.Text.Equals("Legs") && comboBox2.Text.Equals("Yes"))
            {
                choose = 7;
            }
            else if (comboBox1.Text.Equals("Legs") && comboBox2.Text.Equals("No"))
            {
                choose = 8;
            }
            DialogResult = DialogResult.OK;
            //Program.menu.Hide();
            Form4 new_window = new Form4();
            Workout workout = new Workout(choose);
            workout.Hide();
            new_window.Show();
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Abs")
            {
                comboBox2.Text = "No";
                comboBox2.Enabled = false;
            }
            else
            {
                comboBox2.Enabled = true;
                comboBox2.Text = "";
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelMinimun_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void labelExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
