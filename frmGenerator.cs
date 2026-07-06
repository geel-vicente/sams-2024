using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace QRCodeWebcam
{
    public partial class frmGenerator : MetroFramework.Forms.MetroForm
    {
        public frmGenerator()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf;Integrated Security=True");
        String qrString;
        String qrString2;


        string strGender; bool allEmpty = true;

        private void btnGenerate_Click(object sender, EventArgs e)
        {

            GenerateQRCode();
        }

        private void btnOpenCam_Click(object sender, EventArgs e)
        {
            frmWebcam form1 = new frmWebcam();
            form1.ShowDialog();
        }

        private void btnCon_Click(object sender, EventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Closed)
            {
                conn.Open();
                MessageBox.Show("Connected to database succesfully.");
                lblStatus.Text = "Connected";
                
            }
            else if (conn != null && conn.State == ConnectionState.Open)
            {
                MessageBox.Show("Already connected.");
            }
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Closed)
            {
                conn.Open();
                lblStatus.Text = "Not Connected";
            } 
            else if (conn != null && conn.State == ConnectionState.Open)
            {
                lblStatus.Text = "Connected";
            }

        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Closed)
            {
                lblStatus.Text = "Not Connected";
            }
            else if (conn != null && conn.State == ConnectionState.Open)
            {
                lblStatus.Text = "Connected";
            }

        }

        public void GenerateQRCode()
        {
            if (radioMale.Checked)
                strGender = radioMale.Text;
            else if (radioFemale.Checked)
                strGender = radioFemale.Text;

            try
            {
                SqlCommand cmd = new SqlCommand
                    ("INSERT INTO yourDatabase (dtName, dtGrsec, dtSex, dtAge, dtContactno, dtBdate, dtUniqueID) values('" + txtNAME.Text + "','" + txtGRSEC.Text + "','" + strGender + "','" + txtAGE.Text + "','" + txtCONTACTNO.Text + "','" + txtBDATE.Text + "','" + txtLRN.Text + "')", conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception error1)
            {
                MessageBox.Show(error1.Message.ToString());
            }

            try
            {
                qrString = txtNAME.Text + txtGRSEC.Text + strGender + txtAGE.Text + txtCONTACTNO.Text + txtBDATE.Text;
                qrString2 = txtNAME.Text + "\n" + txtGRSEC.Text + "\n" + strGender + "\n" + txtAGE.Text + "\n" + txtCONTACTNO.Text + "\n" + txtBDATE.Text + "\n" + txtLRN.Text;
                QRCodeGenerator qr = new QRCodeGenerator();
                QRCodeData data = qr.CreateQrCode(txtNAME.Text, QRCodeGenerator.ECCLevel.Q);
                QRCode code = new QRCode(data);
                pic.Image = code.GetGraphic(5);
            }
            catch (Exception error2)
            {
                throw new InvalidOperationException(error2.Message);
            }
        }
    }
}
