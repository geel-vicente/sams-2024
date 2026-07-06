using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeWebcam
{
    public partial class ucMainLogin : UserControl
    {
        public ucMainLogin()
        {
            InitializeComponent();
            InitializeTimer();
        }

        //SQL Connection String (PUBLIC)
        SqlConnection conn = new SqlConnection
            (@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf; Integrated Security = True");

        public void InitializeTimer()
        {
            liveTimer = new Timer();
            liveTimer.Interval = 1000; // 1000 milliseconds = 1 second
            liveTimer.Tick += liveTimer_Tick;
            liveTimer.Start(); // Start the timer
        }

        private void liveTimer_Tick(object sender, EventArgs e)
        {
            //User clock
            DateTime timeNow = DateTime.Now;
            lblTime.Text = timeNow.ToString("HH:mm");
            lblDate.Text = timeNow.ToString("ddd, dd MMMM");

        }
        private void btnStart_Click_1(object sender, EventArgs e)
        {
            frmWebcam frmWebcam = new frmWebcam();
            frmWebcam.ShowDialog();

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister frmRegister = new frmRegister();
            frmRegister.ShowDialog();
        }
    }
}
