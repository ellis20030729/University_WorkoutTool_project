using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace FinalProject
{
    static class Program
    {
        public static Menu menu;
        public static Diet diet;

        public static double totalKcal = 0, totalKcalCanEat = 2186, remainKcal = 2186;

        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            menu = new Menu();
            Start start = new Start();           

            Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(start);
        }
    }
}
