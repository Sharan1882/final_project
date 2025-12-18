namespace final_project
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pbcom = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.comCOM = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.daymodebox = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnrf = new System.Windows.Forms.Button();
            this.pictureBoxvideo = new System.Windows.Forms.PictureBox();
            this.btnPicturclick = new System.Windows.Forms.Button();
            this.combselectcam = new System.Windows.Forms.ComboBox();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.btnHide = new System.Windows.Forms.Button();
            this.BtnSetting = new System.Windows.Forms.Button();
            this.btnDA = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.btnabout = new System.Windows.Forms.Button();
            this.btnlock = new System.Windows.Forms.Button();
            this.btnfan2 = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.btnf1 = new System.Windows.Forms.Button();
            this.btnF = new System.Windows.Forms.Button();
            this.btnE = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnA = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbcom)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.daymodebox)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxvideo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.pbcom);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.comCOM);
            this.panel1.Location = new System.Drawing.Point(7, 11);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(207, 100);
            this.panel1.TabIndex = 3;
            // 
            // pbcom
            // 
            this.pbcom.Image = global::final_project.Properties.Resources.compport;
            this.pbcom.Location = new System.Drawing.Point(149, 11);
            this.pbcom.Name = "pbcom";
            this.pbcom.Size = new System.Drawing.Size(43, 83);
            this.pbcom.TabIndex = 4;
            this.pbcom.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(12, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Select COM Port";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(3, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(155, 75);
            this.label7.TabIndex = 2;
            this.label7.Text = "COM";
            this.label7.DoubleClick += new System.EventHandler(this.label7_DoubleClick);
            // 
            // comCOM
            // 
            this.comCOM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comCOM.Font = new System.Drawing.Font("Modern No. 20", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comCOM.FormattingEnabled = true;
            this.comCOM.Location = new System.Drawing.Point(3, 36);
            this.comCOM.Name = "comCOM";
            this.comCOM.Size = new System.Drawing.Size(182, 58);
            this.comCOM.TabIndex = 1;
            this.comCOM.SelectedIndexChanged += new System.EventHandler(this.comCOM_SelectedIndexChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel2.Controls.Add(this.daymodebox);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(220, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(312, 100);
            this.panel2.TabIndex = 4;
            // 
            // daymodebox
            // 
            this.daymodebox.Location = new System.Drawing.Point(212, 1);
            this.daymodebox.Name = "daymodebox";
            this.daymodebox.Size = new System.Drawing.Size(98, 98);
            this.daymodebox.TabIndex = 4;
            this.daymodebox.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bookman Old Style", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(0, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 47);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mode";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(83, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Time Mode";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Blue;
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Controls.Add(this.button3);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Location = new System.Drawing.Point(644, 11);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(219, 207);
            this.panel4.TabIndex = 6;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.MediumBlue;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.label10);
            this.panel5.Location = new System.Drawing.Point(153, 107);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(63, 44);
            this.panel5.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.Control;
            this.label10.Location = new System.Drawing.Point(1, 11);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(49, 22);
            this.label10.TabIndex = 1;
            this.label10.Text = "time";
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(162, 7);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(48, 48);
            this.button3.TabIndex = 3;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(3, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 44);
            this.label1.TabIndex = 2;
            this.label1.Text = "date";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.DarkBlue;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(148, 148);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.panel3.Controls.Add(this.btnrf);
            this.panel3.Controls.Add(this.pictureBoxvideo);
            this.panel3.Controls.Add(this.btnPicturclick);
            this.panel3.Controls.Add(this.combselectcam);
            this.panel3.Location = new System.Drawing.Point(114, 224);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(640, 313);
            this.panel3.TabIndex = 8;
            // 
            // btnrf
            // 
            this.btnrf.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnrf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnrf.Image = global::final_project.Properties.Resources.stop;
            this.btnrf.Location = new System.Drawing.Point(203, 3);
            this.btnrf.Name = "btnrf";
            this.btnrf.Size = new System.Drawing.Size(33, 31);
            this.btnrf.TabIndex = 4;
            this.btnrf.UseVisualStyleBackColor = false;
            this.btnrf.Click += new System.EventHandler(this.btnrf_Click);
            // 
            // pictureBoxvideo
            // 
            this.pictureBoxvideo.Location = new System.Drawing.Point(3, 40);
            this.pictureBoxvideo.Name = "pictureBoxvideo";
            this.pictureBoxvideo.Size = new System.Drawing.Size(634, 270);
            this.pictureBoxvideo.TabIndex = 3;
            this.pictureBoxvideo.TabStop = false;
            // 
            // btnPicturclick
            // 
            this.btnPicturclick.BackColor = System.Drawing.Color.Gainsboro;
            this.btnPicturclick.FlatAppearance.BorderSize = 0;
            this.btnPicturclick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPicturclick.Image = global::final_project.Properties.Resources.camera;
            this.btnPicturclick.Location = new System.Drawing.Point(242, 3);
            this.btnPicturclick.Name = "btnPicturclick";
            this.btnPicturclick.Size = new System.Drawing.Size(47, 31);
            this.btnPicturclick.TabIndex = 1;
            this.btnPicturclick.UseVisualStyleBackColor = false;
            this.btnPicturclick.Visible = false;
            this.btnPicturclick.Click += new System.EventHandler(this.btnPicturclick_Click);
            // 
            // combselectcam
            // 
            this.combselectcam.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combselectcam.FormattingEnabled = true;
            this.combselectcam.Location = new System.Drawing.Point(3, 3);
            this.combselectcam.Name = "combselectcam";
            this.combselectcam.Size = new System.Drawing.Size(194, 28);
            this.combselectcam.TabIndex = 0;
            this.combselectcam.SelectedIndexChanged += new System.EventHandler(this.combselectcam_SelectedIndexChanged);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "notifyIcon";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseClick);
            // 
            // btnHide
            // 
            this.btnHide.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnHide.FlatAppearance.BorderSize = 0;
            this.btnHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHide.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHide.Location = new System.Drawing.Point(760, 437);
            this.btnHide.Name = "btnHide";
            this.btnHide.Size = new System.Drawing.Size(100, 48);
            this.btnHide.TabIndex = 11;
            this.btnHide.Text = "Hide";
            this.btnHide.UseVisualStyleBackColor = false;
            this.btnHide.Click += new System.EventHandler(this.btnHide_Click);
            // 
            // BtnSetting
            // 
            this.BtnSetting.BackColor = System.Drawing.Color.SkyBlue;
            this.BtnSetting.FlatAppearance.BorderSize = 0;
            this.BtnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSetting.Font = new System.Drawing.Font("Impact", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSetting.Location = new System.Drawing.Point(760, 329);
            this.BtnSetting.Name = "BtnSetting";
            this.BtnSetting.Size = new System.Drawing.Size(100, 100);
            this.BtnSetting.TabIndex = 12;
            this.BtnSetting.Text = "SOS";
            this.BtnSetting.UseVisualStyleBackColor = false;
            this.BtnSetting.Click += new System.EventHandler(this.BtnSetting_Click);
            // 
            // btnDA
            // 
            this.btnDA.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnDA.FlatAppearance.BorderSize = 0;
            this.btnDA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDA.Font = new System.Drawing.Font("Modern No. 20", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDA.Image = global::final_project.Properties.Resources.dooralarm;
            this.btnDA.Location = new System.Drawing.Point(760, 224);
            this.btnDA.Name = "btnDA";
            this.btnDA.Size = new System.Drawing.Size(100, 100);
            this.btnDA.TabIndex = 12;
            this.btnDA.Text = "Door Alarm";
            this.btnDA.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDA.UseVisualStyleBackColor = false;
            this.btnDA.Click += new System.EventHandler(this.btnDA_Click);
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnclose.FlatAppearance.BorderSize = 0;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnclose.Image = global::final_project.Properties.Resources.off;
            this.btnclose.Location = new System.Drawing.Point(760, 489);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(100, 48);
            this.btnclose.TabIndex = 10;
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // btnabout
            // 
            this.btnabout.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnabout.FlatAppearance.BorderSize = 0;
            this.btnabout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnabout.Font = new System.Drawing.Font("Magneto", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnabout.ForeColor = System.Drawing.Color.White;
            this.btnabout.Image = global::final_project.Properties.Resources.house_hand1;
            this.btnabout.Location = new System.Drawing.Point(538, 12);
            this.btnabout.Name = "btnabout";
            this.btnabout.Size = new System.Drawing.Size(100, 99);
            this.btnabout.TabIndex = 9;
            this.btnabout.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnabout.UseVisualStyleBackColor = false;
            this.btnabout.Click += new System.EventHandler(this.btnabout_Click);
            // 
            // btnlock
            // 
            this.btnlock.BackColor = System.Drawing.Color.Silver;
            this.btnlock.FlatAppearance.BorderSize = 0;
            this.btnlock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlock.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlock.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnlock.Image = global::final_project.Properties.Resources.lock2;
            this.btnlock.Location = new System.Drawing.Point(8, 437);
            this.btnlock.Name = "btnlock";
            this.btnlock.Size = new System.Drawing.Size(100, 100);
            this.btnlock.TabIndex = 7;
            this.btnlock.Text = "DOOR 1";
            this.btnlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnlock.UseVisualStyleBackColor = false;
            this.btnlock.Click += new System.EventHandler(this.btnlock_Click);
            // 
            // btnfan2
            // 
            this.btnfan2.BackColor = System.Drawing.Color.LightCoral;
            this.btnfan2.FlatAppearance.BorderSize = 0;
            this.btnfan2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnfan2.Image = global::final_project.Properties.Resources.download;
            this.btnfan2.Location = new System.Drawing.Point(8, 331);
            this.btnfan2.Name = "btnfan2";
            this.btnfan2.Size = new System.Drawing.Size(100, 100);
            this.btnfan2.TabIndex = 1;
            this.btnfan2.UseVisualStyleBackColor = false;
            this.btnfan2.Click += new System.EventHandler(this.btnfan2_Click);
            // 
            // btnD
            // 
            this.btnD.BackColor = System.Drawing.Color.LightCoral;
            this.btnD.FlatAppearance.BorderSize = 0;
            this.btnD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnD.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnD.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnD.Image = ((System.Drawing.Image)(resources.GetObject("btnD.Image")));
            this.btnD.Location = new System.Drawing.Point(326, 118);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(100, 100);
            this.btnD.TabIndex = 2;
            this.btnD.Text = "D";
            this.btnD.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnD.UseVisualStyleBackColor = false;
            this.btnD.Click += new System.EventHandler(this.btnD_Click);
            // 
            // btnf1
            // 
            this.btnf1.BackColor = System.Drawing.Color.Silver;
            this.btnf1.FlatAppearance.BorderSize = 0;
            this.btnf1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnf1.Image = global::final_project.Properties.Resources._36185_2002;
            this.btnf1.Location = new System.Drawing.Point(8, 224);
            this.btnf1.Name = "btnf1";
            this.btnf1.Size = new System.Drawing.Size(100, 100);
            this.btnf1.TabIndex = 0;
            this.btnf1.UseVisualStyleBackColor = false;
            this.btnf1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnF
            // 
            this.btnF.BackColor = System.Drawing.Color.LightCoral;
            this.btnF.FlatAppearance.BorderSize = 0;
            this.btnF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnF.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnF.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnF.Image = ((System.Drawing.Image)(resources.GetObject("btnF.Image")));
            this.btnF.Location = new System.Drawing.Point(538, 118);
            this.btnF.Name = "btnF";
            this.btnF.Size = new System.Drawing.Size(100, 100);
            this.btnF.TabIndex = 2;
            this.btnF.Text = "F";
            this.btnF.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnF.UseVisualStyleBackColor = false;
            this.btnF.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnE
            // 
            this.btnE.BackColor = System.Drawing.Color.LightCoral;
            this.btnE.FlatAppearance.BorderSize = 0;
            this.btnE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnE.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnE.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnE.Image = ((System.Drawing.Image)(resources.GetObject("btnE.Image")));
            this.btnE.Location = new System.Drawing.Point(432, 118);
            this.btnE.Name = "btnE";
            this.btnE.Size = new System.Drawing.Size(100, 100);
            this.btnE.TabIndex = 2;
            this.btnE.Text = "E";
            this.btnE.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnE.UseVisualStyleBackColor = false;
            this.btnE.Click += new System.EventHandler(this.btnE_Click);
            // 
            // btnC
            // 
            this.btnC.BackColor = System.Drawing.Color.Silver;
            this.btnC.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnC.FlatAppearance.BorderSize = 0;
            this.btnC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnC.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnC.Image = ((System.Drawing.Image)(resources.GetObject("btnC.Image")));
            this.btnC.Location = new System.Drawing.Point(220, 118);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(100, 100);
            this.btnC.TabIndex = 2;
            this.btnC.Text = "C";
            this.btnC.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnC.UseVisualStyleBackColor = false;
            this.btnC.Click += new System.EventHandler(this.btnC_Click);
            // 
            // btnB
            // 
            this.btnB.BackColor = System.Drawing.Color.Silver;
            this.btnB.FlatAppearance.BorderSize = 0;
            this.btnB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnB.Image = ((System.Drawing.Image)(resources.GetObject("btnB.Image")));
            this.btnB.Location = new System.Drawing.Point(114, 118);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(100, 100);
            this.btnB.TabIndex = 2;
            this.btnB.Text = "B";
            this.btnB.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnB.UseVisualStyleBackColor = false;
            this.btnB.Click += new System.EventHandler(this.btnB_Click);
            // 
            // btnA
            // 
            this.btnA.BackColor = System.Drawing.Color.Silver;
            this.btnA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnA.FlatAppearance.BorderSize = 0;
            this.btnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnA.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnA.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnA.Image = ((System.Drawing.Image)(resources.GetObject("btnA.Image")));
            this.btnA.Location = new System.Drawing.Point(8, 118);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(100, 100);
            this.btnA.TabIndex = 0;
            this.btnA.Text = "A";
            this.btnA.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnA.UseVisualStyleBackColor = false;
            this.btnA.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(871, 549);
            this.Controls.Add(this.BtnSetting);
            this.Controls.Add(this.btnDA);
            this.Controls.Add(this.btnHide);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.btnabout);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnlock);
            this.Controls.Add(this.btnfan2);
            this.Controls.Add(this.btnD);
            this.Controls.Add(this.btnf1);
            this.Controls.Add(this.btnF);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.btnE);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnA);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "menu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Main_FormClosing);
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbcom)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.daymodebox)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxvideo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnF;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comCOM;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnf1;
        private System.Windows.Forms.Button btnfan2;
        private System.Windows.Forms.Button btnlock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox daymodebox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox combselectcam;
        private System.Windows.Forms.PictureBox pictureBoxvideo;
        private System.Windows.Forms.Button btnPicturclick;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnrf;
        private System.Windows.Forms.Button btnabout;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Button btnHide;
        private System.Windows.Forms.Button btnDA;
        private System.Windows.Forms.Button BtnSetting;
        private System.Windows.Forms.PictureBox pbcom;
        private System.Windows.Forms.Timer timer1;
    }
}

