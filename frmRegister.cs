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
    public partial class frmRegister : MetroFramework.Forms.MetroForm
    {
        public frmRegister()
        {
            InitializeComponent();
        }
        
        //DECLARATIONS
        ucGenerator ucGenerator = new ucGenerator();

        private void frmRegister_Load(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            panel.Controls.Add(ucGenerator);
        }
    }
}
