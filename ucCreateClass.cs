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
    public partial class ucCreateClass : UserControl
    {
        public ucCreateClass()
        {
            InitializeComponent();
        }

        //SQL Connection String (PUBLIC)
        SqlConnection conn = new SqlConnection
            (@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf; Integrated Security = True");

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Track the login and record it in database
            string strLoginTrack =
                ($"INSERT INTO dbAllSec (Section1, Section2, Section3, Section4, Section5, Section6) VALUES (@sec1, @sec2, @sec3, @sec4, @sec5, @sec6);");

            using (SqlCommand comLoginTrack = new SqlCommand(strLoginTrack, conn))
            {
                comLoginTrack.Parameters.AddWithValue("@sec1", txtClass1.Text);
                comLoginTrack.Parameters.AddWithValue("@sec2", txtClass2.Text);
                comLoginTrack.Parameters.AddWithValue("@sec3", txtClass3.Text);
                comLoginTrack.Parameters.AddWithValue("@sec4", txtClass4.Text);
                comLoginTrack.Parameters.AddWithValue("@sec5", txtClass5.Text);
                comLoginTrack.Parameters.AddWithValue("@sec6", txtClass6.Text);

                comLoginTrack.ExecuteNonQuery();
            }

        }
    }
}
