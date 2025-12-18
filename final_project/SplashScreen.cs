using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace final_project
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        Timer tmr;
        private void Splashscreen_Shown(object sender, EventArgs e)
        {
            //tmr = new Timer();            
            //tmr.Interval = 3000;            
            //tmr.Start();

            //tmr.Tick += tmr_Tick;
        }
        private void SplashScreen_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
        void tmr_Tick(object sender, EventArgs e)
        {
           

           

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(5);
            if (progressBar1.Value == 100)
            {
                timer1.Stop();
                this.Hide();

            }
            if (progressBar1.Value == 100)
            {
                Main mf = new Main();
                mf.ShowDialog();


            }
        }

       
    }
}
