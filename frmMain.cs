using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeWebcam
{
    public partial class frmMain : MetroFramework.Forms.MetroForm
    {
        public frmMain()
        {
            InitializeComponent();
            InitializeTimer();
        }
        //Declarations:
        ucSearch ucSearch = new ucSearch();
        ucAttendance ucAttendance = new ucAttendance();
        ucGenerator ucGenerator = new ucGenerator();
        ucCreateClass ucCreateClass = new ucCreateClass();
        ucMasterlist ucMasterlist = new ucMasterlist();
        ucSettings ucSettings = new ucSettings();

        public void InitializeTimer()
        {
            timerClock = new Timer();
            timerClock.Interval = 1000; // 1000 milliseconds = 1 second
            timerClock.Tick += timerClock_Tick;
            timerClock.Start(); // Start the timer
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            DateTime userclock = DateTime.Now;
            lblClock.Text = userclock.ToString("hh:mm:ss\n ddd, dd MMMM");
        }

        public void SetData(string strWelcomeName)
        {

        }


        private void frmMain_Load(object sender, EventArgs e)
        {
            btnAttendance.PerformClick();
        }

        // PANEL - USERCONTROL SWITCHING
        private void btnHome_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(ucSearch);
        }
        private void btnAttendance_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(ucAttendance);
        }

        private void btnQrcode_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(ucGenerator);
        }
        private void btnClass_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(ucCreateClass);
        }

        private void pnlMain_ControlAdded(object sender, ControlEventArgs e)
        {
            if (pnlMain.Controls.Contains(ucSearch))
            {
                btnHome.Style = MetroFramework.MetroColorStyle.White;
                btnHome.TileImage = Properties.Resources.home_red;
                btnHome.ForeColor = Color.Red;
            }else if (pnlMain.Controls.Contains(ucAttendance))
            {
                btnAttendance.Style = MetroFramework.MetroColorStyle.White;
                btnAttendance.TileImage = Properties.Resources.attendance_red;
                btnAttendance.ForeColor = Color.Red;
            }else if (pnlMain.Controls.Contains(ucGenerator))
            {
                btnQrcode.Style = MetroFramework.MetroColorStyle.White;
                btnQrcode.TileImage = Properties.Resources.qr_red;
                btnQrcode.ForeColor = Color.Red;
            }
            else if (pnlMain.Controls.Contains(ucCreateClass))
            {
                btnClass.Style = MetroFramework.MetroColorStyle.White;
                btnClass.TileImage = Properties.Resources.class_red;
                btnClass.ForeColor = Color.Red;
            }
            else if (pnlMain.Controls.Contains(ucMasterlist))//uc not done
            {
                btnMasterlist.Style = MetroFramework.MetroColorStyle.White;
                btnMasterlist.TileImage = Properties.Resources.list_red;
                btnMasterlist.ForeColor = Color.Red;
            }
            else if (pnlMain.Controls.Contains(ucSettings))//uc not done
            {
                btnSettings.Style = MetroFramework.MetroColorStyle.White;
                btnSettings.TileImage = Properties.Resources.settings_red;
                btnSettings.ForeColor = Color.Red;
            }
        }
        // UI ANIMATION
        private void pnlMain_ControlRemoved(object sender, ControlEventArgs e)
        {
            if (btnHome.Style == MetroFramework.MetroColorStyle.White)
            {
                btnHome.Style = MetroFramework.MetroColorStyle.Red;
                btnHome.TileImage = Properties.Resources.home_white;
                btnHome.ForeColor = Color.White;
            }
            else if (btnAttendance.Style == MetroFramework.MetroColorStyle.White)
            {
                btnAttendance.Style = MetroFramework.MetroColorStyle.Red;
                btnAttendance.TileImage = Properties.Resources.attendance_white;
                btnAttendance.ForeColor = Color.White;
            }
            else if (btnQrcode.Style == MetroFramework.MetroColorStyle.White)
            {
                btnQrcode.Style = MetroFramework.MetroColorStyle.Red;
                btnQrcode.TileImage = Properties.Resources.qr_white;
                btnQrcode.ForeColor = Color.White;
            }
            else if (btnClass.Style == MetroFramework.MetroColorStyle.White)
            {
                btnClass.Style = MetroFramework.MetroColorStyle.Red;
                btnClass.TileImage = Properties.Resources.class_white;
                btnClass.ForeColor = Color.White;
            }
            else if (btnMasterlist.Style == MetroFramework.MetroColorStyle.White)
            {
                btnMasterlist.Style = MetroFramework.MetroColorStyle.Red;
                btnMasterlist.TileImage = Properties.Resources.list_white;
                btnMasterlist.ForeColor = Color.White;
            }
            else if (btnSettings.Style == MetroFramework.MetroColorStyle.White)
            {
                btnSettings.Style = MetroFramework.MetroColorStyle.Red;
                btnSettings.TileImage = Properties.Resources.settings_white;
                btnSettings.ForeColor = Color.White;
            }
        }

    }
}
