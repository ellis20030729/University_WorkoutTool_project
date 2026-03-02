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

//需要call CalculateCalories : 1.add(ok) 2.delete(ok) 3.BodyData changed 4.GoalData changed

namespace FinalProject
{
    public partial class Diet : Form
    {
        public Diet()
        {
            InitializeComponent();
        }

        private void Diet_Load(object sender, EventArgs e)
        {
            SetLabel();
            SetTextBox();
        }


        static double quantity;
        static int grams_of_one_count;
        static string deleteItem;


        double foodKcal;
        String foodName;
        List<double> foodKcal_List = new List<double>();
        List<String> foodName_List = new List<String>();




        private void buttonSearch_Click(object sender, EventArgs e)
        {
            //鏈接資料庫
            SqlConnection data = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;" + "AttachDbFilename=|DataDirectory|Calories.mdf");

            //這裏的“search”是用combobox，如果輸入不是空的就會開始查詢
            if (ComboboxSearch.Text != "")
            {
                //sql query的指令
                string command = "SELECT Name,kCal FROM CalorieData WHERE Name LIKE N'%" + ComboboxSearch.Text + "%'" + "OR Nickname LIKE N'%" + ComboboxSearch.Text + "%'";

                //各種資料庫與程式的鏈接
                SqlDataAdapter adapt = new SqlDataAdapter(command, data);
                data.Open();
                DataSet ds = new DataSet();
                adapt.Fill(ds, "CalorieData");

                //combo box會顯示的各個食物名稱
                ComboboxSearch.DisplayMember = "Name";
                //每個選項會相對應到的值，也就是卡路裏
                ComboboxSearch.ValueMember = "kCal";
                //把資料庫的查詢結果鏈接到combo box
                ComboboxSearch.DataSource = ds.Tables["CalorieData"];

                ComboboxSearch.DroppedDown = true;
                //如果要獲得使用者選的食物相對應的卡路里量，就透過ComboBox.SelectedValue來取得
                //textBoxKcal.Text = "" + ComboboxSearch.SelectedValue;
            }

        }

        private void buttonHome_Click(object sender, EventArgs e)
        {
            Program.menu.Show();
            Program.menu.RefreshData();
            this.Hide();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (ComboboxSearch.Text == "")
            {
                MessageBox.Show("Please Enter Your Food !", "", MessageBoxButtons.OK);
                return;
            }

            foodKcal = Convert.ToDouble(ComboboxSearch.SelectedValue);
            foodName = ComboboxSearch.Text;

            Form1 form1 = new Form1();
            DialogResult dialogResult = form1.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                foodKcal = foodKcal * quantity * ((double)grams_of_one_count / 100);
                Program.totalKcal += foodKcal;

                foodKcal_List.Add(foodKcal);
                foodName_List.Add(foodName);

                textBoxKcal.Text += Math.Round(foodKcal,2).ToString() + "\r\n";
                textBoxFoodName.Text += foodName + "\r\n";

                ComboboxSearch.Text = "";

                CalculateCalories();
                SetLabel();

                Program.menu.RefreshData();

            }
        }
        
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (textBoxFoodName.Text == "")
            {
                MessageBox.Show("No Food !", "", MessageBoxButtons.OK);
                return;
            }

            Form1_2 form1_2 = new Form1_2();
            DialogResult dialogResult = form1_2.ShowDialog();

            int index;

            if(dialogResult == DialogResult.OK)
            {
                if (foodName_List.Contains(deleteItem))
                {
                    index = foodName_List.IndexOf(deleteItem);
                    Program.totalKcal -= foodKcal_List[index]; 

                    foodName_List.RemoveAt(index);
                    foodKcal_List.RemoveAt(index);

                    CalculateCalories();

                    SetTextBox();
                    SetLabel();

                    Program.menu.RefreshData();
                }
                else
                {
                    MessageBox.Show("Item doesn't exist!","", MessageBoxButtons.OK);
                }
            }

        }

        private void CalculateCalories()
        {
            Program.remainKcal = Program.totalKcalCanEat - Program.totalKcal;
        }
        
        private void SetTextBox()
        {
            textBoxFoodName.Text = "";
            textBoxKcal.Text = "";

            for(int i = 0; i < foodName_List.Count; i++)
            {
                textBoxFoodName.Text += foodName_List[i] + "\r\n";
                textBoxKcal.Text += Math.Round(foodKcal_List[i],2)+ "\r\n";
            }
        }

        private void SetLabel()
        {
            labelKcalTotalCanEat.Text = Math.Round(Program.totalKcalCanEat).ToString();
            labelRemainKcal.Text = Math.Round(Program.remainKcal).ToString();
            if(Math.Round(Program.remainKcal) <= 0)
            {
                labelRemainKcal.ForeColor = ColorTranslator.FromHtml("#e5857b");
            }
            else
            {
                labelRemainKcal.ForeColor = ColorTranslator.FromHtml("#284052");
            }

            labelTotalEat.Text = Math.Round(Program.totalKcal).ToString();
        }

        private void RefreshData()
        {
            CalculateCalories();
            SetLabel();
        }


        public static double SetQuantities
        {
            set{ quantity = value;}
        }
        public static int SetGrams_of_one_count
        {
            set { grams_of_one_count = value; }
        }

        public static string SetDeleteItem
        {
            set { deleteItem = value; }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshData();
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
            DialogResult dialogResult =  form5.ShowDialog();
            if(dialogResult == DialogResult.OK)
            {
                this.Hide();
            }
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
