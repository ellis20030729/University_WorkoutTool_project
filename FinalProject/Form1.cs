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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (textBoxQuantity.Text == "" || comboBoxGrams.Text == "")
            {
                return;
            }

            Diet.SetQuantities = Convert.ToDouble(textBoxQuantity.Text);
            Diet.SetGrams_of_one_count = Convert.ToInt32(comboBoxGrams.Text);
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void labelExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelMinimun_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
