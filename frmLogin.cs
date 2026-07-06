using QRCoder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QRCodeWebcam
{
    public partial class frmLogin : MetroFramework.Forms.MetroForm
    {

        public frmLogin()
        {
            InitializeComponent();
        }



        //User Full name after logging in
        public string strWelcomeName = "";

        ucMainLogin ucMainLogin = new ucMainLogin();
        ucLogin ucLogin = new ucLogin();


        private void frmLogin_Load(object sender, EventArgs e)
        {
            pnlLogin.Controls.Add(ucMainLogin);
            ucLogin.SetParentForm(this);
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {

        }


        private void linkAdmin_Click(object sender, EventArgs e)
        {
            pnlLogin.Controls.Clear();
            pnlLogin.Controls.Add(ucLogin);
            linkAdmin.Visible = false;
            btnBack.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            pnlLogin.Controls.Clear();
            pnlLogin.Controls.Add(ucMainLogin);
            linkAdmin.Visible = true;
            btnBack.Visible = false;
        }

    }
}


