using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Collections;
//using System.Threading;
using AForge.Video;
using AForge.Video.DirectShow;

namespace final_project
{
    public partial class Main : Form
    {
        SerialPort port;

        
        private FilterInfoCollection webcam;
        private VideoCaptureDevice cam;

        public Main()
        {
            InitializeComponent();


        }

        

        void Arduino_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (port != null && port.IsOpen)
            {
                port.Close();
            }
        }

        private void PortWrite(string message)
        {
            if (port != null && port.IsOpen)
            {
                port.Write(message);
            }
        }

        // form load
        private void Main_Load(object sender, EventArgs e)
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                comCOM.Items.Add(port);
            }

            comCOM.Visible = false;


            if (COM == null)
            {
                COM = "COM4";
            }
            else
            {
                
            }

           
            bmp = new Bitmap(WIDTH + 1, HIGHT + 1);

            //center
            cx = WIDTH / 2;
            cy = HIGHT / 2;


            //timer
            t.Interval = 1000;
            t.Tick += new EventHandler(this.t_Tick);
            t.Start();

            label1.Text = DateTime.Now.ToShortDateString();
            timer1.Start();
            cam_load();
        }


        //button A
        private void button1_Click(object sender, EventArgs e)
        {
            string stat = btnA.BackColor.ToString();

            if (stat == "Color [Silver]")
            {
                btnA.BackColor = Color.LightGreen;
                PortWrite("A");
            }
            else
            {
                btnA.BackColor = Color.Silver;
                PortWrite("a");
            }

        }

        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //button B
        private void btnB_Click(object sender, EventArgs e)
        {

            string stat = btnB.BackColor.ToString();

            if (stat == "Color [Silver]")
            {
                btnB.BackColor = Color.LightGreen;
                PortWrite("B");
            }
            else
            {
                btnB.BackColor = Color.Silver;
                PortWrite("b");
            }
        }

        //button C
        private void btnC_Click(object sender, EventArgs e)
        {
            string stat = btnC.BackColor.ToString();

            if (stat == "Color [Silver]")
            {
                btnC.BackColor = Color.LightGreen;
                PortWrite("C");
            }
            else
            {
                btnC.BackColor = Color.Silver;
                PortWrite("c");
            }
        }

        //button D
        private void btnD_Click(object sender, EventArgs e)
        {
            string stat = btnD.BackColor.ToString();

            if (stat == "Color [LightCoral]")
            {
                btnD.BackColor = Color.LightGreen;
                PortWrite("D");
            }
            else
            {
                btnD.BackColor = Color.LightCoral;
                PortWrite("d");
            }
        }

        //button E
        private void btnE_Click(object sender, EventArgs e)
        {
            string stat = btnE.BackColor.ToString();

            if (stat == "Color [LightCoral]")
            {
                btnE.BackColor = Color.LightGreen;
                PortWrite("E");
            }
            else
            {
                btnE.BackColor = Color.LightCoral;
                PortWrite("e");
            }
        }

        //button F
        private void btnF_Click(object sender, EventArgs e)
        {
            string stat = btnF.BackColor.ToString();

            if (stat == "Color [LightCoral]")
            {
                btnF.BackColor = Color.LightGreen;
                PortWrite("F");
            }
            else
            {
                btnF.BackColor = Color.LightCoral;
                PortWrite("f");
            }
        }

        //COM Port Change
        private void label7_DoubleClick(object sender, EventArgs e)
        {
            label7.Visible = false;
            comCOM.Visible = true;
            pbcom.Visible = false;


            comCOM.Items.Clear();

            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                comCOM.Items.Add(port);
            }

            cl();
        }

        public void cl()
        {
            port = null;
        }

        string COM;
        private void comCOM_SelectedIndexChanged(object sender, EventArgs e)
        {
            COM = comCOM.Text;            

            this.FormClosed += new FormClosedEventHandler(Arduino_FormClosed);
            if (port == null)
            {
                port = new SerialPort(COM, 9600);//Set your board COM
                port.Open();
            }
            else
            {
               MessageBox.Show("ERROR");
            }

            label7.Text = COM;

            label7.Visible = true;
            comCOM.Visible = false;
        }    


        //clock
        Timer t = new Timer();

        int WIDTH = 148, HIGHT = 148, secHand = 50, minHAND = 50, hrHAND = 30;

        int cx, cy;

        Bitmap bmp;
        Graphics g;

        private void t_Tick(object sender, EventArgs e)
        {//Creat Graphics
            g = Graphics.FromImage(bmp);

            int ss = DateTime.Now.Second;
            int mm = DateTime.Now.Minute;
            int hh = DateTime.Now.Hour;

            int[] handcoord = new int[2];

            g.Clear(Color.Transparent);

            //g.DrawEllipse(new Pen(Color.Black, 1f), 0, 0, Width, Height);

            g.DrawString("12", new Font("Arial", 12), Brushes.White, new PointF(62, 6));
            g.DrawString("3", new Font("Arial", 12), Brushes.White, new PointF(126, 66));
            g.DrawString("6", new Font("Arial", 12), Brushes.White, new PointF(70, 118));
            g.DrawString("9", new Font("Arial", 12), Brushes.White, new PointF(10, 66));


            handcoord = msCoord(ss, secHand);
            g.DrawLine(new Pen(Color.White, 1f), new Point(cx, cy), new Point(handcoord[0], handcoord[1]));

            handcoord = msCoord(mm, minHAND);
            g.DrawLine(new Pen(Color.White, 2f), new Point(cx, cy), new Point(handcoord[0], handcoord[1]));

            handcoord = hrCoord(hh % 12, mm, hrHAND);
            g.DrawLine(new Pen(Color.White, 3f), new Point(cx, cy), new Point(handcoord[0], handcoord[1]));

            pictureBox1.Image = bmp;

            string time = hh + ":" + mm;
            label10.Text = time;

            g.Dispose();

            //time mode
           if(hh <= 11)
           {
               daymodebox.Image = Properties.Resources.morning2;
               label4.Text = "Morning";
           }
           else if (hh <= 17)
           {
               daymodebox.Image = Properties.Resources.afternoon2;
               label4.Text = "Afternoon";
           }
           else if (hh <= 19)
           {
              daymodebox.Image = Properties.Resources.evening2;
               label4.Text = "Evening";
           }
           else
           {
               daymodebox.Image = Properties.Resources.nignt2;
               label4.Text = "Night";
           }

        }

        //coorfor minute and second hand
        private int[] msCoord(int val, int hlen)
        {
            int[] coord = new int[2];
            val *= 6;

            if (val >= 0 && val <= 180)
            {
                coord[0] = cx + (int)(hlen * Math.Sin(Math.PI * val / 180));
                coord[1] = cx - (int)(hlen * Math.Cos(Math.PI * val / 180));
            }
            else
            {
                coord[0] = cx - (int)(hlen * -Math.Sin(Math.PI * val / 180));
                coord[1] = cx - (int)(hlen * Math.Cos(Math.PI * val / 180));
            }
            return coord;
        }

        //coorfor Hour hand
        private int[] hrCoord(int hval, int mval, int hlen)
        {
            int[] coord = new int[2];

            int val = (int)((hval * 30) + (mval * 0.5));

            if (val >= 0 && val <= 180)
            {
                coord[0] = cx + (int)(hlen * Math.Sin(Math.PI * val / 180));
                coord[1] = cx - (int)(hlen * Math.Cos(Math.PI * val / 180));
            }
            else
            {
                coord[0] = cx - (int)(hlen * -Math.Sin(Math.PI * val / 180));
                coord[1] = cx - (int)(hlen * Math.Cos(Math.PI * val / 180));
            }
            return coord;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("timedate.cpl");
        }


        //button fan 1
        private void button1_Click_1(object sender, EventArgs e)
        {
            string stat = btnf1.BackColor.ToString();

            if (stat == "Color [Silver]")
            {                
                btnf1.BackColor = Color.LightGreen;
                PortWrite("G");
            }
            else
            {
                btnf1.BackColor = Color.Silver;
                PortWrite("g");
            }
        }

        //button fan2
        private void btnfan2_Click(object sender, EventArgs e)
        {
            string stat = btnfan2.BackColor.ToString();

            if (stat == "Color [LightCoral]")
            {
                btnfan2.BackColor = Color.LightGreen;
                PortWrite("H");
            }
            else
            {
                btnfan2.BackColor = Color.LightCoral;
                PortWrite("h");
            }
        }

        //button lock
        private void btnlock_Click(object sender, EventArgs e)
        {
            string stat = btnlock.BackColor.ToString();
            //MessageBox.Show(stat);

            if (stat == "Color [Silver]")
            {
                btnlock.BackColor = Color.LightGray;
                btnlock.Image = Properties.Resources.lock0;
                PortWrite("1");
            }
            else
            {
                btnlock.BackColor = Color.Silver;
                btnlock.Image = Properties.Resources.lock2;
                PortWrite("0");
            }
        }

        //camera 
        private void combselectcam_SelectedIndexChanged(object sender, EventArgs e)
        {
            cam = new VideoCaptureDevice(webcam[combselectcam.SelectedIndex].MonikerString);
            cam.NewFrame += new NewFrameEventHandler(cam_NewFrame);
            cam.Start();

            combselectcam.Enabled = false;

            btnrf.Image = Properties.Resources.stop;
        }

        void cam_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap bit = (Bitmap)eventArgs.Frame.Clone();
            pictureBoxvideo.Image = bit;
        }

        //int count = 0;
        private void btnPicturclick_Click(object sender, EventArgs e)
        {
            string stat = btnPicturclick.BackColor.ToString();

            if (stat == "Color [Gainsboro]")
            {
                btnPicturclick.BackColor = Color.LightGreen;
                
            }
            else
            {
                btnPicturclick.BackColor = Color.Gainsboro;
                
            }
           
        }


        
        private void cam_load()
        {
            webcam = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo VideoCaptureDevice in webcam)
            {
                combselectcam.Items.Add(VideoCaptureDevice.Name);
               
            }
            combselectcam.SelectedIndex = 0;
            
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            cam.Stop();
        }

        private void btnrf_Click(object sender, EventArgs e)
        {
            if (cam.IsRunning)
            {
                cam.Stop();
            }

            combselectcam.Enabled = true;

            btnrf.Image = Properties.Resources.play;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you wanna to Exit this Application?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                //code for Cancel
            }
        }

        // application hide
        private void btnHide_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            
            if(this.WindowState==FormWindowState.Minimized)
            {
                this.Hide();
                //notifyIcon1.Icon = SystemIcons.Application;
                notifyIcon1.ShowBalloonTip(1000, "Smart Hand", " Application minimize ", ToolTipIcon.Info);
                //notifyIcon1.BalloonTipText = "Smart Hand";
                //notifyIcon1.ShowBalloonTip(1000);
            }
        }

        private void notifyIcon1_MouseClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.ShowBalloonTip(1000, "Smart Hand", " Application Show ", ToolTipIcon.Info);
        }

        //door alarm
        private void btnDA_Click(object sender, EventArgs e)
        {
            string stat = btnDA.BackColor.ToString();
            //MessageBox.Show(stat);

            if (stat == "Color [WhiteSmoke]")
            {
                btnDA.BackColor = Color.Red;
                PortWrite("I");
            }
            else
            {
                btnDA.BackColor = Color.WhiteSmoke;
                PortWrite("i");
            }
        }

        private void BtnSetting_Click(object sender, EventArgs e)
        {
            string stat = BtnSetting.BackColor.ToString();
            //MessageBox.Show(stat);

            if (stat == "Color [SkyBlue]")
            {
                DialogResult result = MessageBox.Show("Do you wanna Start SOS", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    BtnSetting.BackColor = Color.Red;
                    PortWrite("J");
                }
                else
                {
                    //code for Cancel
                }

                
            }
            else
            {
                BtnSetting.BackColor = Color.SkyBlue;
                PortWrite("j");
            }
        }

        private void btnabout_Click(object sender, EventArgs e)
        { 
            //System.Diagnostics.Process.Start(path.loc.pathstring);//Smatr_hand\\index.html
            System.Diagnostics.Process.Start("D:\\HND\\Final_Project\\final_project\\final_project\\webpage\\home.html");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        
    }
}
