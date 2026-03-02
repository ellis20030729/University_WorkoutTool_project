namespace FinalProject
{
    partial class Menu
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.buttonDiet = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelRemainKcal = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonWorkout = new System.Windows.Forms.Button();
            this.buttonMeasurements = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelExit = new System.Windows.Forms.Label();
            this.labelMinimun = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonDiet
            // 
            this.buttonDiet.BackColor = System.Drawing.Color.LightSteelBlue;
            this.buttonDiet.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonDiet.BackgroundImage")));
            this.buttonDiet.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.buttonDiet.FlatAppearance.BorderSize = 0;
            this.buttonDiet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.buttonDiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDiet.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDiet.ForeColor = System.Drawing.Color.SlateGray;
            this.buttonDiet.Location = new System.Drawing.Point(205, 0);
            this.buttonDiet.Name = "buttonDiet";
            this.buttonDiet.Size = new System.Drawing.Size(205, 80);
            this.buttonDiet.TabIndex = 0;
            this.buttonDiet.Text = "Diet";
            this.buttonDiet.UseVisualStyleBackColor = false;
            this.buttonDiet.Click += new System.EventHandler(this.buttonDiet_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.Font = new System.Drawing.Font("Cooper Black", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.labelTitle.Location = new System.Drawing.Point(248, 164);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(315, 55);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Let\'s Get Fit";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(171)))), ((int)(((byte)(149)))));
            this.label1.Location = new System.Drawing.Point(102, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(215, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Calories Remaining";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.labelRemainKcal);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(25)))), ((int)(((byte)(32)))));
            this.panel1.Location = new System.Drawing.Point(209, 263);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(410, 245);
            this.panel1.TabIndex = 3;
            // 
            // labelRemainKcal
            // 
            this.labelRemainKcal.AutoSize = true;
            this.labelRemainKcal.BackColor = System.Drawing.Color.Transparent;
            this.labelRemainKcal.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRemainKcal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(171)))), ((int)(((byte)(149)))));
            this.labelRemainKcal.Location = new System.Drawing.Point(109, 130);
            this.labelRemainKcal.Name = "labelRemainKcal";
            this.labelRemainKcal.Size = new System.Drawing.Size(100, 46);
            this.labelRemainKcal.TabIndex = 3;
            this.labelRemainKcal.Text = "2186";
            this.labelRemainKcal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(171)))), ((int)(((byte)(149)))));
            this.label2.Location = new System.Drawing.Point(215, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 46);
            this.label2.TabIndex = 4;
            this.label2.Text = "kcal";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonWorkout
            // 
            this.buttonWorkout.BackColor = System.Drawing.Color.LightSteelBlue;
            this.buttonWorkout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonWorkout.BackgroundImage")));
            this.buttonWorkout.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.buttonWorkout.FlatAppearance.BorderSize = 0;
            this.buttonWorkout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.buttonWorkout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWorkout.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonWorkout.ForeColor = System.Drawing.Color.SlateGray;
            this.buttonWorkout.Location = new System.Drawing.Point(410, 0);
            this.buttonWorkout.Name = "buttonWorkout";
            this.buttonWorkout.Size = new System.Drawing.Size(205, 80);
            this.buttonWorkout.TabIndex = 4;
            this.buttonWorkout.Text = "Workout";
            this.buttonWorkout.UseVisualStyleBackColor = false;
            this.buttonWorkout.Click += new System.EventHandler(this.buttonWorkout_Click);
            // 
            // buttonMeasurements
            // 
            this.buttonMeasurements.BackColor = System.Drawing.Color.LightSteelBlue;
            this.buttonMeasurements.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonMeasurements.BackgroundImage")));
            this.buttonMeasurements.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.buttonMeasurements.FlatAppearance.BorderSize = 0;
            this.buttonMeasurements.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.buttonMeasurements.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMeasurements.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMeasurements.ForeColor = System.Drawing.Color.SlateGray;
            this.buttonMeasurements.Location = new System.Drawing.Point(615, 0);
            this.buttonMeasurements.Name = "buttonMeasurements";
            this.buttonMeasurements.Size = new System.Drawing.Size(205, 80);
            this.buttonMeasurements.TabIndex = 5;
            this.buttonMeasurements.Text = "Measurements";
            this.buttonMeasurements.UseVisualStyleBackColor = false;
            this.buttonMeasurements.Click += new System.EventHandler(this.buttonMeasurements_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelExit
            // 
            this.labelExit.AutoSize = true;
            this.labelExit.BackColor = System.Drawing.Color.Transparent;
            this.labelExit.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExit.Location = new System.Drawing.Point(774, 14);
            this.labelExit.Name = "labelExit";
            this.labelExit.Size = new System.Drawing.Size(24, 28);
            this.labelExit.TabIndex = 6;
            this.labelExit.Text = "X";
            this.labelExit.Click += new System.EventHandler(this.labelExit_Click);
            // 
            // labelMinimun
            // 
            this.labelMinimun.AutoSize = true;
            this.labelMinimun.BackColor = System.Drawing.Color.Transparent;
            this.labelMinimun.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMinimun.Location = new System.Drawing.Point(734, 9);
            this.labelMinimun.Name = "labelMinimun";
            this.labelMinimun.Size = new System.Drawing.Size(30, 28);
            this.labelMinimun.TabIndex = 7;
            this.labelMinimun.Text = "__";
            this.labelMinimun.Click += new System.EventHandler(this.labelMinimun_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.Controls.Add(this.labelExit);
            this.panel2.Controls.Add(this.labelMinimun);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(820, 55);
            this.panel2.TabIndex = 8;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Bisque;
            this.panel3.Controls.Add(this.button1);
            this.panel3.Controls.Add(this.buttonMeasurements);
            this.panel3.Controls.Add(this.buttonWorkout);
            this.panel3.Controls.Add(this.buttonDiet);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 591);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(820, 80);
            this.panel3.TabIndex = 9;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(205, 80);
            this.button1.TabIndex = 6;
            this.button1.Text = "Home";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(477, -60);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(407, 338);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(-44, 317);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(304, 341);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 22;
            this.pictureBox2.TabStop = false;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(820, 671);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonDiet;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelRemainKcal;
        private System.Windows.Forms.Button buttonWorkout;
        private System.Windows.Forms.Button buttonMeasurements;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelExit;
        private System.Windows.Forms.Label labelMinimun;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

