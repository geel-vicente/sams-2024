using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Xml.Linq;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;
using ZXing.QrCode.Internal;

namespace QRCodeWebcam
{
    public partial class frmWebcam : MetroFramework.Forms.MetroForm
    {

        public frmWebcam()
        {
            InitializeComponent();
            InitializeTimer();
        }

        public void InitializeTimer()
        {
            timerTime = new Timer();
            timerTime.Interval = 1000; // 1000 milliseconds = 1 second
            timerTime.Tick += timerTime_Tick;
            timerTime.Start(); // Start the timer
        }

        FilterInfoCollection filterInfoCollection;
        VideoCaptureDevice captureDevice;

        private void frmWebcam_Load(object sender, EventArgs e)
        {
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Loading...";
            lblDateTime.Text = DateTime.Now.ToString("hh:mm:ss\nddd, dd MMMM");
            filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo filterInfo in filterInfoCollection)
                cboDevice.Items.Add(filterInfo.Name);
            cboDevice.SelectedIndex = 0;
            captureDevice = new VideoCaptureDevice(filterInfoCollection[cboDevice.SelectedIndex].MonikerString);
            captureDevice.NewFrame += CaptureDevice_NewFrame;
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Done.";
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Please turn on the camera.";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
        }

        private void CaptureDevice_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pictureBox.Image = (Bitmap)eventArgs.Frame.Clone();
        }

        private void frmWebcam_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (captureDevice.IsRunning)
            {
                captureDevice.Stop();
            }
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Closing...";
            txtTerminal.Clear();
        }

        private void timerWebcam_Tick(object sender, EventArgs e)
        {
            if(pictureBox.Image != null)
            {
                BarcodeReader barcodeReader = new BarcodeReader();
                Result result = barcodeReader.Decode((Bitmap)pictureBox.Image);
                if (result != null)
                {
                    if (captureDevice.IsRunning)
                    {
                        captureDevice.Stop();
                    }
                    lblQRNUM.Text = result.ToString();
                    timerWebcam.Stop();
                    txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "QR Code detected."; //QR Code successfully read.
                    TimeIn();
                }
            }
        }

        private void txtQRCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCheckin_Click(object sender, EventArgs e)
        {
        }
        string strWelcomeName, sex, grsec;
        public void TimeIn()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf;Integrated Security=True");
            conn.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT COUNT(1) FROM dbSection1 WHERE dtQRID = '" + lblQRNUM.Text + "'", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            SqlCommand daCommand = new SqlCommand("SELECT COUNT(1) FROM dbSection1 WHERE dtQRID = '" + lblQRNUM.Text + "'");
            daCommand.Connection = conn;

            SqlCommand daDoubleCommand = new SqlCommand("SELECT COUNT(1) FROM dbAttendance WHERE dtName = '" + strWelcomeName + "';");
            daDoubleCommand.Connection = conn;

            int userCount = (int)daCommand.ExecuteScalar();
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Checking...";
            if (userCount > 0) //If user exists in SECTION 1 DATABASE (need to be changed)
            {
                //Get name of the user from database
                string strLoginName =
                    "SELECT * FROM dbSection1 WHERE dtQRID = @huhu";

                using (SqlCommand comLoginName = new SqlCommand(strLoginName, conn))
                {
                    comLoginName.Parameters.AddWithValue("@huhu", lblQRNUM.Text);

                    SqlDataReader rdrLoginName = comLoginName.ExecuteReader();

                    while (rdrLoginName.Read())
                    {
                        txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Reading...";
                        // Access data using reader["ColumnName"]
                        string name = (string)rdrLoginName["dtFirstname"];
                        string name2 = (string)rdrLoginName["dtSurname"];
                        string gender = (string)rdrLoginName["dtSex"];
                        string studentclass = (string)rdrLoginName["dtGrsec"];

                        // Process the retrieved data (e.g., display it)
                        strWelcomeName = name + " " + name2;
                        txtStudent.Text = strWelcomeName;
                        sex = gender; grsec = studentclass;
                    }
                    rdrLoginName.Close();

                }

                int userCount2 = (int)daDoubleCommand.ExecuteScalar();
                if (userCount2 > 0) //If student has already taken an attendance
                {
                    txtTerminal.Text = txtTerminal.Text + Environment.NewLine + Environment.NewLine + "You have already taken an attendance for today." + Environment.NewLine;

                }
                else if (userCount2 == 0) //If student hasn't taken an attendance yet, and was just about to
                {
                    string dataDate = DateTime.Now.ToString("yyyy:MM:dd");
                    string dataTime = DateTime.Now.ToString("hh:mm:ss");
                    string hays = 
                        ("INSERT INTO dbAttendance (dtName, dtSex, dtGrsec, dtDate, dtTime) VALUES ('" + strWelcomeName + "', '"+sex+"', '"+grsec+"', '" + dataDate + "', '" + dataTime + "')");
                    SqlCommand cmd1 = new SqlCommand(hays, conn);
                    cmd1.ExecuteNonQuery();

                    //Done taking attendance and placing it to the database
                    txtTerminal.Text = txtTerminal.Text + Environment.NewLine + Environment.NewLine + "Successfully timed-in." + Environment.NewLine;

                }
            }

        }

        private void timerTime_Tick(object sender, EventArgs e)
        {
            //User clock
            DateTime timeNow = DateTime.Now;
            lblDateTime.Text = timeNow.ToString("hh:mm:ss\nddd, dd MMMM");

        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            btnPause.Visible = true;
            btnPlay.Visible = false;
            captureDevice.Start();
            timerWebcam.Start();
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Camera started.";
            Cursor.Current = Cursors.Default;
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            btnPause.Visible = false;
            btnPlay.Visible = true;
            captureDevice.Stop();
            pictureBox.Image = null;
            timerWebcam.Stop();
            txtTerminal.Text = txtTerminal.Text + Environment.NewLine + "Camera stopped.";
            txtStudent.Clear();
            lblQRNUM.Text = "";
            Cursor.Current = Cursors.Default;
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

        }

        private void txtTerminal_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            textBox.SelectionStart = textBox.Text.Length;
            textBox.ScrollToCaret();
        }
    }
}
