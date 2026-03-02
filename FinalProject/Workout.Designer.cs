namespace FinalProject
{
    partial class Workout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Workout));
            this.label1 = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.buttonLast = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.workout_image = new System.Windows.Forms.ImageList(this.components);
            this.clock = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.media = new AxWMPLib.AxWindowsMediaPlayer();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonMeasurements = new System.Windows.Forms.Button();
            this.buttonWorkout = new System.Windows.Forms.Button();
            this.buttonDiet = new System.Windows.Forms.Button();
            this.labelExit = new System.Windows.Forms.Label();
            this.labelMinimun = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.media)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.label1.Location = new System.Drawing.Point(441, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "訓練 : ";
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.title.Location = new System.Drawing.Point(577, 87);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(107, 38);
            this.title.TabIndex = 1;
            this.title.Text = "開合跳";
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonMenu.BackgroundImage")));
            this.buttonMenu.FlatAppearance.BorderSize = 0;
            this.buttonMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMenu.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMenu.ForeColor = System.Drawing.Color.SlateGray;
            this.buttonMenu.Location = new System.Drawing.Point(3, 0);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(271, 80);
            this.buttonMenu.TabIndex = 0;
            this.buttonMenu.Text = "Home";
            this.buttonMenu.UseVisualStyleBackColor = true;
            this.buttonMenu.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonLast
            // 
            this.buttonLast.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonLast.BackgroundImage")));
            this.buttonLast.Font = new System.Drawing.Font("Stencil", 10F);
            this.buttonLast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.buttonLast.Location = new System.Drawing.Point(643, 466);
            this.buttonLast.Name = "buttonLast";
            this.buttonLast.Size = new System.Drawing.Size(100, 55);
            this.buttonLast.TabIndex = 8;
            this.buttonLast.Text = "Last";
            this.buttonLast.UseVisualStyleBackColor = true;
            this.buttonLast.Click += new System.EventHandler(this.last_Click);
            // 
            // buttonNext
            // 
            this.buttonNext.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonNext.BackgroundImage")));
            this.buttonNext.Font = new System.Drawing.Font("Stencil", 10F);
            this.buttonNext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.buttonNext.Location = new System.Drawing.Point(904, 466);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(100, 55);
            this.buttonNext.TabIndex = 9;
            this.buttonNext.Text = "Next";
            this.buttonNext.UseVisualStyleBackColor = true;
            this.buttonNext.Click += new System.EventHandler(this.next_Click);
            // 
            // button6
            // 
            this.button6.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button6.BackgroundImage")));
            this.button6.Font = new System.Drawing.Font("Stencil", 10F);
            this.button6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.button6.Location = new System.Drawing.Point(749, 461);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(149, 65);
            this.button6.TabIndex = 10;
            this.button6.Text = "Pause";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // workout_image
            // 
            this.workout_image.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.workout_image.ImageSize = new System.Drawing.Size(16, 16);
            this.workout_image.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // clock
            // 
            this.clock.BackColor = System.Drawing.Color.Transparent;
            this.clock.Font = new System.Drawing.Font("Tempus Sans ITC", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.clock.Image = ((System.Drawing.Image)(resources.GetObject("clock.Image")));
            this.clock.Location = new System.Drawing.Point(684, 200);
            this.clock.Name = "clock";
            this.clock.Size = new System.Drawing.Size(279, 233);
            this.clock.TabIndex = 12;
            this.clock.Text = "30";
            this.clock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.media);
            this.panel1.Location = new System.Drawing.Point(81, 189);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(450, 354);
            this.panel1.TabIndex = 14;
            // 
            // media
            // 
            this.media.Enabled = true;
            this.media.Location = new System.Drawing.Point(5, 0);
            this.media.Name = "media";
            this.media.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("media.OcxState")));
            this.media.Size = new System.Drawing.Size(443, 370);
            this.media.TabIndex = 13;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.Control;
            this.panel3.Controls.Add(this.button1);
            this.panel3.Controls.Add(this.buttonMeasurements);
            this.panel3.Controls.Add(this.buttonWorkout);
            this.panel3.Controls.Add(this.buttonDiet);
            this.panel3.Controls.Add(this.buttonMenu);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 612);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1083, 80);
            this.panel3.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.SlateGray;
            this.button1.Location = new System.Drawing.Point(-613, 406);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(205, 80);
            this.button1.TabIndex = 6;
            this.button1.Text = "Home";
            this.button1.UseVisualStyleBackColor = false;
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
            this.buttonMeasurements.Location = new System.Drawing.Point(812, 0);
            this.buttonMeasurements.Name = "buttonMeasurements";
            this.buttonMeasurements.Size = new System.Drawing.Size(271, 80);
            this.buttonMeasurements.TabIndex = 5;
            this.buttonMeasurements.Text = "Measurements";
            this.buttonMeasurements.UseVisualStyleBackColor = false;
            this.buttonMeasurements.Click += new System.EventHandler(this.buttonMeasurements_Click);
            // 
            // buttonWorkout
            // 
            this.buttonWorkout.BackColor = System.Drawing.Color.LightSteelBlue;
            this.buttonWorkout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonWorkout.BackgroundImage")));
            this.buttonWorkout.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.buttonWorkout.FlatAppearance.BorderSize = 0;
            this.buttonWorkout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.buttonWorkout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWorkout.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonWorkout.ForeColor = System.Drawing.Color.Black;
            this.buttonWorkout.Image = ((System.Drawing.Image)(resources.GetObject("buttonWorkout.Image")));
            this.buttonWorkout.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.buttonWorkout.Location = new System.Drawing.Point(541, 0);
            this.buttonWorkout.Name = "buttonWorkout";
            this.buttonWorkout.Size = new System.Drawing.Size(271, 80);
            this.buttonWorkout.TabIndex = 4;
            this.buttonWorkout.Text = "WORKOUT";
            this.buttonWorkout.UseVisualStyleBackColor = false;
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
            this.buttonDiet.Location = new System.Drawing.Point(271, 0);
            this.buttonDiet.Name = "buttonDiet";
            this.buttonDiet.Size = new System.Drawing.Size(271, 80);
            this.buttonDiet.TabIndex = 0;
            this.buttonDiet.Text = "Diet";
            this.buttonDiet.UseVisualStyleBackColor = false;
            this.buttonDiet.Click += new System.EventHandler(this.buttonDiet_Click);
            // 
            // labelExit
            // 
            this.labelExit.AutoSize = true;
            this.labelExit.BackColor = System.Drawing.Color.Transparent;
            this.labelExit.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExit.Location = new System.Drawing.Point(1036, 18);
            this.labelExit.Name = "labelExit";
            this.labelExit.Size = new System.Drawing.Size(24, 28);
            this.labelExit.TabIndex = 16;
            this.labelExit.Text = "X";
            this.labelExit.Click += new System.EventHandler(this.labelExit_Click);
            // 
            // labelMinimun
            // 
            this.labelMinimun.AutoSize = true;
            this.labelMinimun.BackColor = System.Drawing.Color.Transparent;
            this.labelMinimun.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMinimun.Location = new System.Drawing.Point(996, 13);
            this.labelMinimun.Name = "labelMinimun";
            this.labelMinimun.Size = new System.Drawing.Size(30, 28);
            this.labelMinimun.TabIndex = 17;
            this.labelMinimun.Text = "__";
            this.labelMinimun.Click += new System.EventHandler(this.labelMinimun_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-586, -292);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1173, 1201);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // Workout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1083, 692);
            this.Controls.Add(this.labelExit);
            this.Controls.Add(this.labelMinimun);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.clock);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.buttonNext);
            this.Controls.Add(this.buttonLast);
            this.Controls.Add(this.title);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Workout";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Workout";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.media)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Button buttonMenu;
        private System.Windows.Forms.Button buttonLast;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.ImageList workout_image;
        public System.Windows.Forms.Label clock;
        public System.Windows.Forms.Timer timer1;
        public AxWMPLib.AxWindowsMediaPlayer media;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonMeasurements;
        private System.Windows.Forms.Button buttonWorkout;
        private System.Windows.Forms.Button buttonDiet;
        private System.Windows.Forms.Label labelExit;
        private System.Windows.Forms.Label labelMinimun;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}