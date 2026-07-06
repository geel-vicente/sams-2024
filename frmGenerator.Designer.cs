namespace QRCodeWebcam
{
    partial class frmGenerator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pic = new System.Windows.Forms.PictureBox();
            this.txtNAME = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.txtGRSEC = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAGE = new System.Windows.Forms.TextBox();
            this.txtCONTACTNO = new System.Windows.Forms.TextBox();
            this.txtBDATE = new System.Windows.Forms.TextBox();
            this.btnOpenCam = new System.Windows.Forms.Button();
            this.btnCon = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtLRN = new System.Windows.Forms.TextBox();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.radioMale = new MetroFramework.Controls.MetroRadioButton();
            this.radioFemale = new MetroFramework.Controls.MetroRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // pic
            // 
            this.pic.Location = new System.Drawing.Point(570, 28);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(262, 235);
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            // 
            // txtNAME
            // 
            this.txtNAME.Location = new System.Drawing.Point(174, 70);
            this.txtNAME.Name = "txtNAME";
            this.txtNAME.Size = new System.Drawing.Size(329, 22);
            this.txtNAME.TabIndex = 1;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnGenerate.Location = new System.Drawing.Point(622, 278);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(168, 39);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Generate your Qr Code";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // txtGRSEC
            // 
            this.txtGRSEC.Location = new System.Drawing.Point(174, 113);
            this.txtGRSEC.Name = "txtGRSEC";
            this.txtGRSEC.Size = new System.Drawing.Size(329, 22);
            this.txtGRSEC.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "NAME:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(58, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "GR. AND SEC.:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(58, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "AGE:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(58, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "CONTACT NO.:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(58, 294);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "BIRTHDATE:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(58, 160);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "SEX:";
            // 
            // txtAGE
            // 
            this.txtAGE.Location = new System.Drawing.Point(174, 198);
            this.txtAGE.Name = "txtAGE";
            this.txtAGE.Size = new System.Drawing.Size(329, 22);
            this.txtAGE.TabIndex = 12;
            // 
            // txtCONTACTNO
            // 
            this.txtCONTACTNO.Location = new System.Drawing.Point(174, 241);
            this.txtCONTACTNO.Name = "txtCONTACTNO";
            this.txtCONTACTNO.Size = new System.Drawing.Size(329, 22);
            this.txtCONTACTNO.TabIndex = 13;
            // 
            // txtBDATE
            // 
            this.txtBDATE.Location = new System.Drawing.Point(174, 288);
            this.txtBDATE.Name = "txtBDATE";
            this.txtBDATE.Size = new System.Drawing.Size(329, 22);
            this.txtBDATE.TabIndex = 14;
            // 
            // btnOpenCam
            // 
            this.btnOpenCam.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnOpenCam.Location = new System.Drawing.Point(61, 404);
            this.btnOpenCam.Name = "btnOpenCam";
            this.btnOpenCam.Size = new System.Drawing.Size(218, 36);
            this.btnOpenCam.TabIndex = 15;
            this.btnOpenCam.Text = "Open Camera Scanner";
            this.btnOpenCam.UseVisualStyleBackColor = true;
            this.btnOpenCam.Click += new System.EventHandler(this.btnOpenCam_Click);
            // 
            // btnCon
            // 
            this.btnCon.Location = new System.Drawing.Point(374, 404);
            this.btnCon.Name = "btnCon";
            this.btnCon.Size = new System.Drawing.Size(161, 36);
            this.btnCon.TabIndex = 16;
            this.btnCon.Text = "Connect to Database";
            this.btnCon.UseVisualStyleBackColor = true;
            this.btnCon.Click += new System.EventHandler(this.btnCon_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(402, 385);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(94, 16);
            this.lblStatus.TabIndex = 18;
            this.lblStatus.Text = "Not connected";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(58, 341);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "LRN:";
            // 
            // txtLRN
            // 
            this.txtLRN.Location = new System.Drawing.Point(174, 335);
            this.txtLRN.Name = "txtLRN";
            this.txtLRN.Size = new System.Drawing.Size(329, 22);
            this.txtLRN.TabIndex = 20;
            // 
            // btnAttendance
            // 
            this.btnAttendance.Location = new System.Drawing.Point(645, 404);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(167, 36);
            this.btnAttendance.TabIndex = 21;
            this.btnAttendance.Text = "Check Attendance";
            this.btnAttendance.UseVisualStyleBackColor = true;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // radioMale
            // 
            this.radioMale.AutoSize = true;
            this.radioMale.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.radioMale.Location = new System.Drawing.Point(221, 161);
            this.radioMale.Name = "radioMale";
            this.radioMale.Size = new System.Drawing.Size(58, 20);
            this.radioMale.Style = MetroFramework.MetroColorStyle.Red;
            this.radioMale.TabIndex = 22;
            this.radioMale.Text = "Male";
            this.radioMale.UseSelectable = true;
            // 
            // radioFemale
            // 
            this.radioFemale.AutoSize = true;
            this.radioFemale.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.radioFemale.Location = new System.Drawing.Point(355, 161);
            this.radioFemale.Name = "radioFemale";
            this.radioFemale.Size = new System.Drawing.Size(73, 20);
            this.radioFemale.Style = MetroFramework.MetroColorStyle.Red;
            this.radioFemale.TabIndex = 23;
            this.radioFemale.Text = "Female";
            this.radioFemale.UseSelectable = true;
            // 
            // frmGenerator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 468);
            this.Controls.Add(this.radioFemale);
            this.Controls.Add(this.radioMale);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.txtLRN);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnCon);
            this.Controls.Add(this.btnOpenCam);
            this.Controls.Add(this.txtBDATE);
            this.Controls.Add(this.txtCONTACTNO);
            this.Controls.Add(this.txtAGE);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtGRSEC);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.txtNAME);
            this.Controls.Add(this.pic);
            this.Name = "frmGenerator";
            this.Text = "Qr Code Generator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.Load += new System.EventHandler(this.Form2_Load);
            this.Shown += new System.EventHandler(this.Form2_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.TextBox txtNAME;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtGRSEC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAGE;
        private System.Windows.Forms.TextBox txtCONTACTNO;
        private System.Windows.Forms.TextBox txtBDATE;
        private System.Windows.Forms.Button btnOpenCam;
        private System.Windows.Forms.Button btnCon;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtLRN;
        private System.Windows.Forms.Button btnAttendance;
        private MetroFramework.Controls.MetroRadioButton radioMale;
        private MetroFramework.Controls.MetroRadioButton radioFemale;
    }
}