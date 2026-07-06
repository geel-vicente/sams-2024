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
    public partial class ucLogin : UserControl
    {
        public ucLogin()
        {
            InitializeComponent();
            
        }

        private Form parentForm;
        public void SetParentForm(Form frmLogin)
        {
            parentForm = frmLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            loginprocess(); //shows frmMain form
            Cursor.Current = Cursors.Default;
        }

        //SQL Connection String (PUBLIC)
        SqlConnection conn = new SqlConnection
            (@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf; Integrated Security = True");

        //User clock
        DateTime timeNow = DateTime.Now;

        //User Full name after logging in
        public string strWelcomeName = "";


        //for interactive warnings for empty textboxes

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length == 0)
            {
                lblInputun.Visible = true;
            }
            else
            {
                lblInputun.Visible = false;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length == 0)
            {
                lblInputpw.Visible = true;
            }
            else
            {
                lblInputpw.Visible = false;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length == 0)
            {
                lblInputun.Visible = true;
            }
            else
            {
                lblInputun.Visible = false;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length == 0)
            {
                lblInputpw.Visible = true;
            }
            else
            {
                lblInputpw.Visible = false;
            }
        }

        public void loginprocess()
        {
            //if both textboxes are not empty
            if (!(txtUsername.Text == "" || txtPassword.Text == ""))
            {

                //SQL Command to check is username and password exists
                string strLogin =
                   ("SELECT COUNT(1) FROM dbAccounts WHERE dtUsername = @Username AND dtPassword = @Password;");

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                using (SqlCommand comLogin = new SqlCommand(strLogin, conn))
                {
                    comLogin.Parameters.AddWithValue("@Username", txtUsername.Text);
                    comLogin.Parameters.AddWithValue("@Password", txtPassword.Text);

                    int userCount = (int)comLogin.ExecuteScalar();

                    //if username exists and password is correct
                    if (userCount > 0)
                    {

                        //Get name of the user from database
                        string strLoginName =
                            "SELECT dtName FROM dbAccounts WHERE dtUsername = @Username AND dtPassword = @Password";

                        using (SqlCommand comLoginName = new SqlCommand(strLoginName, conn))
                        {
                            comLoginName.Parameters.AddWithValue("@Username", txtUsername.Text);
                            comLoginName.Parameters.AddWithValue("@Password", txtPassword.Text);

                            SqlDataReader rdrLoginName = comLoginName.ExecuteReader();

                            while (rdrLoginName.Read())
                            {
                                // Access data using reader["ColumnName"]
                                string name = (string)rdrLoginName["dtName"];

                                // Process the retrieved data (e.g., display it)
                                strWelcomeName = name;
                            }
                            rdrLoginName.Close();

                        }

                        //Track the login and record it in database
                        string strLoginTrack =
                            ($"INSERT INTO dbAccLogin (dtName, dtDate, dtTime) VALUES (@name, @date, @time);");

                        string liveDate = timeNow.ToString("yyyy-MM-dd");
                        string liveTime = timeNow.ToString("hh:mm:ss");

                        using (SqlCommand comLoginTrack = new SqlCommand(strLoginTrack, conn))
                        {
                            comLoginTrack.Parameters.AddWithValue("@name", strWelcomeName);
                            comLoginTrack.Parameters.AddWithValue("@date", liveDate);
                            comLoginTrack.Parameters.AddWithValue("@time", liveTime);

                            comLoginTrack.ExecuteNonQuery();
                        }
                        //Successful Login
                        frmMain frmMain = new frmMain();
                        frmMain.SetData(strWelcomeName);
                        frmMain.Show();
                        if (parentForm != null)
                        {
                            // Close the parent form
                            parentForm.Close();
                        }

                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show
                            (this, "\n\nThe username or password is incorrect. Please try again.", "User not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }


            }
            else
            {
                MetroFramework.MetroMessageBox.Show
                    (this, "\n\nPlease type your username and password or create a new account.", "No input detected.", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }






        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
            btnHide.Visible = true;
            btnShow.Visible = false;
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '•';
            btnShow.Visible = true;
            btnHide.Visible = false;
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                loginprocess(); //shows frmMain form
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                loginprocess(); //shows frmMain form
                Cursor.Current = Cursors.Default;
            }
        }

        private void ucLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                loginprocess(); //shows frmMain form
                Cursor.Current = Cursors.Default;
            }
        }
    }
}
