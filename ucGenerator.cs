using MetroFramework;
using QRCoder;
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
using System.Windows.Forms;

namespace QRCodeWebcam
{
    public partial class ucGenerator : UserControl
    {
        public ucGenerator()
        {
            InitializeComponent();
        }

        // D E C L A R A T I O N S ! ! !

        string createTableQuery = @"
            CREATE TABLE Students (
                StudentID INT PRIMARY KEY,
                Name NVARCHAR(50),
                Age INT
            );";
        string strconn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf;Integrated Security=True";

        string strGender = null; bool allEmpty = true;


        public void GenerateQRCode()
        {
            SqlConnection conn = new SqlConnection(strconn);
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            Random rnd = new Random();
            int randomQR = rnd.Next(1000000, 9999999);

            try
            {
                string command = $"INSERT INTO dbSection1 (dtFirstname, dtSurname, dtGrsec, dtSex, dtAge, dtContactno, dtBdate, dtLRN, dtQRID) VALUES (@fn, @sn, @grsec, @sex, @age, @no, @bdate, @lrn, @qrid)";
                using (SqlCommand generateQR = new SqlCommand(command, conn))
                {
                    generateQR.Parameters.AddWithValue("@fn", txtFNAME.Text);
                    generateQR.Parameters.AddWithValue("@sn", txtSNAME.Text);
                    generateQR.Parameters.AddWithValue("@grsec", GRSEC.SelectedItem);
                    generateQR.Parameters.AddWithValue("@sex", strGender);
                    generateQR.Parameters.AddWithValue("@age", AGE.Value);
                    generateQR.Parameters.AddWithValue("@no", txtCONTACTNO.Text);
                    generateQR.Parameters.AddWithValue("@bdate", BDATE.Value);
                    generateQR.Parameters.AddWithValue("@lrn", txtLRN.Text);
                    generateQR.Parameters.AddWithValue("@qrid", randomQR);

                    generateQR.ExecuteNonQuery();
                }
            }
            catch (Exception error1)
            {
                MessageBox.Show(error1.Message.ToString());
            }

            try
            {
                
                QRCodeGenerator qr = new QRCodeGenerator();
                QRCodeData data = qr.CreateQrCode(randomQR.ToString(), QRCodeGenerator.ECCLevel.Q);
                QRCode code = new QRCode(data);
                pic.Image = code.GetGraphic(5);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception error2)
            {
                throw new InvalidOperationException(error2.Message);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (radioMale.Checked)
                strGender = radioMale.Text;
            else if (radioFemale.Checked)
                strGender = radioFemale.Text;


            if (txtFNAME.Text.Length == 0 || txtFNAME.Text.Length == 0 || txtLRN.Text.Length == 0 || txtCONTACTNO.Text.Length == 0 || GRSEC.SelectedItem == null || strGender == null || AGE.Value == 0)
            {
                MetroMessageBox.Show(this, "\n\nPlease make sure all the boxes are filled.", "Failed to Save.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }else
            {
                Cursor.Current = Cursors.WaitCursor;
                GenerateQRCode();
                Cursor.Current = Cursors.Default;
            }
            
        }
        public void Classes()
        {
            // SQL query to retrieve data from your table
            string query = "SELECT Sections FROM dbAllSec";
            // Create a SqlConnection and a SqlCommand
            SqlConnection conn = new SqlConnection(strconn);
            using (conn)
            {
                if (conn.State == ConnectionState.Closed) 
                    conn.Open();
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    // Execute the query and get a SqlDataReader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Clear existing items in the ListView
                        GRSEC.Items.Clear();

                        // Iterate through the result set
                        while (reader.Read())
                        {
                            GRSEC.Items.Add(reader["Sections"].ToString());
                        }
                    }
                }
            }
        }

        private void ucGenerator_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(strconn);
            conn.Open();
            Classes();
        }
    }
}
