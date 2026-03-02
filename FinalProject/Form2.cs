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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (comboBoxGender.Text == "" || textBoxAge.Text == "" || textBoxHeight.Text == "" || textBoxWeight.Text == "")
            {
                MessageBox.Show("Textbox can't be blank");
                return;
            }

            Measurements.gender = comboBoxGender.Text;
            Measurements.age = Convert.ToInt32(textBoxAge.Text);
            Measurements.height = Convert.ToInt32(textBoxHeight.Text);
            Measurements.weight = Convert.ToInt32(textBoxWeight.Text);
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // 1200 1200 1303 1553    1853    2153 2403
        //  基   基  550  300              300  600      
        
        // 1200 1226 1526 1776    2076    2376 2626
        //       850  550  300

    }
}
