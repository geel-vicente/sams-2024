namespace QRCodeWebcam
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.pnlMain = new MetroFramework.Controls.MetroPanel();
            this.btnAttendance = new MetroFramework.Controls.MetroTile();
            this.btnMasterlist = new MetroFramework.Controls.MetroTile();
            this.btnSettings = new MetroFramework.Controls.MetroTile();
            this.btnHome = new MetroFramework.Controls.MetroTile();
            this.btnClass = new MetroFramework.Controls.MetroTile();
            this.btnQrcode = new MetroFramework.Controls.MetroTile();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlMain.HorizontalScrollbarBarColor = true;
            this.pnlMain.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlMain.HorizontalScrollbarSize = 10;
            this.pnlMain.Location = new System.Drawing.Point(353, 188);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1009, 663);
            this.pnlMain.TabIndex = 2;
            this.pnlMain.VerticalScrollbarBarColor = true;
            this.pnlMain.VerticalScrollbarHighlightOnWheel = false;
            this.pnlMain.VerticalScrollbarSize = 10;
            this.pnlMain.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.pnlMain_ControlAdded);
            this.pnlMain.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.pnlMain_ControlRemoved);
            // 
            // btnAttendance
            // 
            this.btnAttendance.ActiveControl = null;
            this.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttendance.ForeColor = System.Drawing.Color.White;
            this.btnAttendance.Location = new System.Drawing.Point(21, 529);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(303, 140);
            this.btnAttendance.Style = MetroFramework.MetroColorStyle.Red;
            this.btnAttendance.TabIndex = 4;
            this.btnAttendance.Text = "Attendance";
            this.btnAttendance.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnAttendance.TileImage = global::QRCodeWebcam.Properties.Resources.attendance_white;
            this.btnAttendance.TileImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAttendance.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnAttendance.UseCustomForeColor = true;
            this.btnAttendance.UseSelectable = true;
            this.btnAttendance.UseTileImage = true;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // btnMasterlist
            // 
            this.btnMasterlist.ActiveControl = null;
            this.btnMasterlist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasterlist.ForeColor = System.Drawing.Color.White;
            this.btnMasterlist.Location = new System.Drawing.Point(21, 695);
            this.btnMasterlist.Margin = new System.Windows.Forms.Padding(5);
            this.btnMasterlist.Name = "btnMasterlist";
            this.btnMasterlist.Size = new System.Drawing.Size(139, 140);
            this.btnMasterlist.Style = MetroFramework.MetroColorStyle.Red;
            this.btnMasterlist.TabIndex = 5;
            this.btnMasterlist.Text = "Masterlist";
            this.btnMasterlist.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnMasterlist.TileImage = global::QRCodeWebcam.Properties.Resources.list_white;
            this.btnMasterlist.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMasterlist.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnMasterlist.UseCustomForeColor = true;
            this.btnMasterlist.UseSelectable = true;
            this.btnMasterlist.UseTileImage = true;
            // 
            // btnSettings
            // 
            this.btnSettings.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            this.btnSettings.ActiveControl = null;
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(184, 695);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(139, 140);
            this.btnSettings.Style = MetroFramework.MetroColorStyle.Red;
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "Settings";
            this.btnSettings.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnSettings.TileImage = global::QRCodeWebcam.Properties.Resources.settings_white;
            this.btnSettings.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSettings.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnSettings.UseCustomForeColor = true;
            this.btnSettings.UseSelectable = true;
            this.btnSettings.UseTileImage = true;
            // 
            // btnHome
            // 
            this.btnHome.ActiveControl = null;
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(21, 199);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(303, 140);
            this.btnHome.Style = MetroFramework.MetroColorStyle.Red;
            this.btnHome.TabIndex = 7;
            this.btnHome.Text = "Home";
            this.btnHome.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnHome.TileImage = global::QRCodeWebcam.Properties.Resources.home_white;
            this.btnHome.TileImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnHome.UseCustomForeColor = true;
            this.btnHome.UseSelectable = true;
            this.btnHome.UseTileImage = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnClass
            // 
            this.btnClass.ActiveControl = null;
            this.btnClass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClass.ForeColor = System.Drawing.Color.White;
            this.btnClass.Location = new System.Drawing.Point(21, 363);
            this.btnClass.Margin = new System.Windows.Forms.Padding(5);
            this.btnClass.Name = "btnClass";
            this.btnClass.Size = new System.Drawing.Size(139, 140);
            this.btnClass.Style = MetroFramework.MetroColorStyle.Red;
            this.btnClass.TabIndex = 3;
            this.btnClass.Text = "Create Class";
            this.btnClass.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnClass.TileImage = global::QRCodeWebcam.Properties.Resources.class_white;
            this.btnClass.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClass.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnClass.UseCustomForeColor = true;
            this.btnClass.UseSelectable = true;
            this.btnClass.UseTileImage = true;
            this.btnClass.Click += new System.EventHandler(this.btnClass_Click);
            // 
            // btnQrcode
            // 
            this.btnQrcode.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            this.btnQrcode.ActiveControl = null;
            this.btnQrcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQrcode.ForeColor = System.Drawing.Color.White;
            this.btnQrcode.Location = new System.Drawing.Point(184, 363);
            this.btnQrcode.Name = "btnQrcode";
            this.btnQrcode.Size = new System.Drawing.Size(139, 140);
            this.btnQrcode.Style = MetroFramework.MetroColorStyle.Red;
            this.btnQrcode.TabIndex = 4;
            this.btnQrcode.Text = "QR Code";
            this.btnQrcode.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.btnQrcode.TileImage = global::QRCodeWebcam.Properties.Resources.qr_white;
            this.btnQrcode.TileImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnQrcode.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.btnQrcode.UseCustomForeColor = true;
            this.btnQrcode.UseSelectable = true;
            this.btnQrcode.UseTileImage = true;
            this.btnQrcode.Click += new System.EventHandler(this.btnQrcode_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Candara", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(151, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 58);
            this.label1.TabIndex = 12;
            this.label1.Text = "SAMS\r\n";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Candara Light", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Location = new System.Drawing.Point(177, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(548, 37);
            this.label2.TabIndex = 13;
            this.label2.Text = "Student Attendance Management System";
            // 
            // lblClock
            // 
            this.lblClock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Cascadia Code ExtraLight", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClock.Location = new System.Drawing.Point(1138, 51);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(175, 44);
            this.lblClock.TabIndex = 15;
            this.lblClock.Text = "00:00:00\r\nMon, 01 January";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1100, 59);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 29);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(38, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(107, 98);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(0, 122);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(1394, 53);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 16;
            this.pictureBox3.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1371, 890);
            this.Controls.Add(this.lblClock);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnMasterlist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClass);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnQrcode);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pictureBox3);
            this.Name = "frmMain";
            this.Padding = new System.Windows.Forms.Padding(21, 60, 21, 20);
            this.Resizable = false;
            this.Style = MetroFramework.MetroColorStyle.Red;
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MetroFramework.Controls.MetroPanel pnlMain;
        private MetroFramework.Controls.MetroTile btnClass;
        private MetroFramework.Controls.MetroTile btnQrcode;
        private MetroFramework.Controls.MetroTile btnAttendance;
        private MetroFramework.Controls.MetroTile btnMasterlist;
        private MetroFramework.Controls.MetroTile btnSettings;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.PictureBox pictureBox3;
        private MetroFramework.Controls.MetroTile btnHome;
    }
}