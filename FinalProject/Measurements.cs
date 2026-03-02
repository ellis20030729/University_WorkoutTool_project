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
    public partial class Measurements : Form
    {
        public Measurements()
        {
            InitializeComponent();
        }

       private void Measurements_Load(object sender, EventArgs e)
        {
            SetBodyData();
            SetGoalData();
            CalculateTDEE();

        }


        //default
        static public string gender = "Male";
        static public int age = 20, height = 172, weight = 61, targetWeight = 65, weeklyTarget = 4, activityLevel = 1; 
        static public float weeklyTarget_times, activityLevel_times;


        double BMR,TDEE,kcalCanEat;

        private void labelExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Environment.Exit(0);
        }

        private void labelMinimun_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        

        double BMI = weight / ((double)height*height*0.0001) ;

        private void buttonDiet_Click(object sender, EventArgs e)
        {
            Program.diet.Show();
            this.Hide();
        }

        private void buttonWorkout_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            DialogResult dialogResult = form5.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void buttonMenu_Click(object sender, EventArgs e)
        {
            Program.menu.Show();
            Program.menu.RefreshData();
            this.Hide();
        }

        

        private void buttonEditBody_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            DialogResult dialogResult = form2.ShowDialog();
            if(dialogResult == DialogResult.OK)
            {
                SetBodyData();
                CalculateTDEE();
                CalculateCalories();
                
            }

        }

        private void buttonEditGoal_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            DialogResult dialogResult = form3.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                SetGoalData();
                CalculateTDEE();
                CalculateCalories();
            }
        }

        private void SetBodyData()
        {
            BMI = weight / ((double)height * height * 0.0001);

            labelGender2.Text = gender;
            labelHeight2.Text = height + " cm";
            labelWeight2.Text = weight + " kg";
            if(BMI >= 24)
            {
                labelBMI2.Text = Math.Round(BMI,2) + " (Overweight)";
            }else if (BMI >= 18.5)
            {
                labelBMI2.Text = Math.Round(BMI, 2) + " (Normal weight)";
            }
            else
            {
                labelBMI2.Text = Math.Round(BMI, 2) + " (Underweight)";
            }

            labelAge2.Text = age + " years old";
            
        }


        private void SetGoalData()
        {
            labelTargetWeight2.Text = targetWeight + " kg";

            switch (weeklyTarget)
            {
                case 0:
                    labelWeeklyTarget2.Text = "Minus 1 kg";
                    weeklyTarget_times = -1000;
                    break;
                case 1:
                    labelWeeklyTarget2.Text = "Minus 0.75 kg";
                    weeklyTarget_times = -825;
                    break;
                case 2:
                    labelWeeklyTarget2.Text = "Minus 0.5 kg";
                    weeklyTarget_times = -550;
                    break;
                case 3:
                    labelWeeklyTarget2.Text = "Minus 0.25 kg";
                    weeklyTarget_times = -300;
                    break;
                case 4:
                    labelWeeklyTarget2.Text = "Maintain";
                    weeklyTarget_times = 0;
                    break;
                case 5:
                    labelWeeklyTarget2.Text = "Plus 0.25 kg";
                    weeklyTarget_times = 300;
                    break;
                case 6:
                    labelWeeklyTarget2.Text = "Plus 0.5 kg";
                    weeklyTarget_times = 500;
                    break;
            }

            switch (activityLevel)
            {
                case 0:
                    labelActivityLevel2.Text = "Sedentary";
                    activityLevel_times = 1.2f;
                    break;
                case 1:
                    labelActivityLevel2.Text = "Light Exercise";
                    activityLevel_times = 1.375f;
                    break;
                case 2:
                    labelActivityLevel2.Text = "Moderate Exercise";
                    activityLevel_times = 1.55f;
                    break;
                case 3:
                    labelActivityLevel2.Text = "Heavy Exercise";
                    activityLevel_times = 1.725f;
                    break;
                case 4:
                    labelActivityLevel2.Text = "Athlete";
                    activityLevel_times = 1.9f;
                    break;

            }


        }

        private void CalculateTDEE()
        {
            if(gender == "Male")
            {
                BMR = (10 * weight) + (6.25 * height) - (5 * age) + 5;
            }
            else
            {
                BMR = (10 * weight) + (6.25 * height) - (5 * age) -161;
            }

            TDEE = BMR * activityLevel_times;
            labelTDEE2.Text = "" + Math.Round(TDEE) + " kcal";

            if(TDEE + weeklyTarget_times >= BMR)
            {
                kcalCanEat = TDEE + weeklyTarget_times;
            }
            else 
            {
                kcalCanEat = BMR;
            }

            Program.totalKcalCanEat = kcalCanEat;
        }

        private void CalculateCalories()
        {
            Program.remainKcal = Program.totalKcalCanEat - Program.totalKcal;
        }

    }
}
