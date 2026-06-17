namespace DB_PROJECT
{
    partial class ReceptionistForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceptionistForm));
            this.menuTransition = new System.Windows.Forms.Timer(this.components);
            this.Appointment_Pic = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.appointButton = new System.Windows.Forms.Button();
            this.viewAttendanceButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.sellTicketsButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.DashboardButton = new System.Windows.Forms.Button();
            this.viewSalButton = new System.Windows.Forms.Button();
            this.menuPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.HeaderLabel = new System.Windows.Forms.Label();
            this.MenuPic = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.Appointment_Pic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.menuPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuPic)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuTransition
            // 
            this.menuTransition.Tick += new System.EventHandler(this.menuTransition_Tick);
            // 
            // Appointment_Pic
            // 
            this.Appointment_Pic.BackColor = System.Drawing.SystemColors.Desktop;
            this.Appointment_Pic.Image = ((System.Drawing.Image)(resources.GetObject("Appointment_Pic.Image")));
            this.Appointment_Pic.Location = new System.Drawing.Point(10, 263);
            this.Appointment_Pic.Name = "Appointment_Pic";
            this.Appointment_Pic.Size = new System.Drawing.Size(56, 46);
            this.Appointment_Pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Appointment_Pic.TabIndex = 1;
            this.Appointment_Pic.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(8, 181);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(56, 46);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 1;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(11, 424);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(56, 46);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 1;
            this.pictureBox6.TabStop = false;
            // 
            // appointButton
            // 
            this.appointButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.appointButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.appointButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.appointButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.appointButton.Location = new System.Drawing.Point(-1, 247);
            this.appointButton.Name = "appointButton";
            this.appointButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.appointButton.Size = new System.Drawing.Size(347, 77);
            this.appointButton.TabIndex = 0;
            this.appointButton.Text = "Book Appointment";
            this.appointButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.appointButton.UseVisualStyleBackColor = false;
            // 
            // viewAttendanceButton
            // 
            this.viewAttendanceButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.viewAttendanceButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.viewAttendanceButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.viewAttendanceButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.viewAttendanceButton.Location = new System.Drawing.Point(-3, 165);
            this.viewAttendanceButton.Name = "viewAttendanceButton";
            this.viewAttendanceButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.viewAttendanceButton.Size = new System.Drawing.Size(347, 77);
            this.viewAttendanceButton.TabIndex = 0;
            this.viewAttendanceButton.Text = "View Attendance";
            this.viewAttendanceButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.viewAttendanceButton.UseVisualStyleBackColor = false;
            this.viewAttendanceButton.Click += new System.EventHandler(this.viewAttendanceButton_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.logoutButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.logoutButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.logoutButton.Location = new System.Drawing.Point(0, 408);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.logoutButton.Size = new System.Drawing.Size(347, 77);
            this.logoutButton.TabIndex = 0;
            this.logoutButton.Text = "Logout";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.Desktop;
            this.panel6.Controls.Add(this.pictureBox3);
            this.panel6.Controls.Add(this.sellTicketsButton);
            this.panel6.Controls.Add(this.pictureBox1);
            this.panel6.Controls.Add(this.Appointment_Pic);
            this.panel6.Controls.Add(this.pictureBox2);
            this.panel6.Controls.Add(this.pictureBox5);
            this.panel6.Controls.Add(this.DashboardButton);
            this.panel6.Controls.Add(this.pictureBox6);
            this.panel6.Controls.Add(this.appointButton);
            this.panel6.Controls.Add(this.viewSalButton);
            this.panel6.Controls.Add(this.viewAttendanceButton);
            this.panel6.Controls.Add(this.logoutButton);
            this.panel6.Location = new System.Drawing.Point(3, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(354, 488);
            this.panel6.TabIndex = 11;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(11, 341);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(56, 46);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // sellTicketsButton
            // 
            this.sellTicketsButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.sellTicketsButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.sellTicketsButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.sellTicketsButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.sellTicketsButton.Location = new System.Drawing.Point(0, 325);
            this.sellTicketsButton.Name = "sellTicketsButton";
            this.sellTicketsButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.sellTicketsButton.Size = new System.Drawing.Size(347, 77);
            this.sellTicketsButton.TabIndex = 2;
            this.sellTicketsButton.Text = "Sell Ticket";
            this.sellTicketsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.sellTicketsButton.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(11, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(11, 87);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(56, 46);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // DashboardButton
            // 
            this.DashboardButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.DashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DashboardButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.DashboardButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.DashboardButton.Location = new System.Drawing.Point(0, 3);
            this.DashboardButton.Name = "DashboardButton";
            this.DashboardButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.DashboardButton.Size = new System.Drawing.Size(347, 77);
            this.DashboardButton.TabIndex = 0;
            this.DashboardButton.Text = "Profile";
            this.DashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.DashboardButton.UseVisualStyleBackColor = false;
            this.DashboardButton.Click += new System.EventHandler(this.DashboardButton_Click);
            // 
            // viewSalButton
            // 
            this.viewSalButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.viewSalButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.viewSalButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.viewSalButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.viewSalButton.Location = new System.Drawing.Point(0, 82);
            this.viewSalButton.Name = "viewSalButton";
            this.viewSalButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.viewSalButton.Size = new System.Drawing.Size(346, 77);
            this.viewSalButton.TabIndex = 0;
            this.viewSalButton.Text = "View Salary";
            this.viewSalButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.viewSalButton.UseVisualStyleBackColor = false;
            this.viewSalButton.Click += new System.EventHandler(this.viewSalButton_Click);
            // 
            // menuPanel
            // 
            this.menuPanel.BackColor = System.Drawing.SystemColors.Desktop;
            this.menuPanel.Controls.Add(this.panel6);
            this.menuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuPanel.Location = new System.Drawing.Point(0, 66);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(357, 794);
            this.menuPanel.TabIndex = 3;
            // 
            // HeaderLabel
            // 
            this.HeaderLabel.AutoSize = true;
            this.HeaderLabel.Font = new System.Drawing.Font("Britannic Bold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HeaderLabel.ForeColor = System.Drawing.SystemColors.Desktop;
            this.HeaderLabel.Location = new System.Drawing.Point(81, 0);
            this.HeaderLabel.Name = "HeaderLabel";
            this.HeaderLabel.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.HeaderLabel.Size = new System.Drawing.Size(191, 46);
            this.HeaderLabel.TabIndex = 0;
            this.HeaderLabel.Text = "THE HOSPITAL";
            this.HeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MenuPic
            // 
            this.MenuPic.Image = ((System.Drawing.Image)(resources.GetObject("MenuPic.Image")));
            this.MenuPic.Location = new System.Drawing.Point(25, 3);
            this.MenuPic.Name = "MenuPic";
            this.MenuPic.Size = new System.Drawing.Size(53, 63);
            this.MenuPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.MenuPic.TabIndex = 13;
            this.MenuPic.TabStop = false;
            this.MenuPic.Click += new System.EventHandler(this.MenuPic_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.HeaderLabel);
            this.panel1.Controls.Add(this.MenuPic);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1283, 66);
            this.panel1.TabIndex = 2;
            // 
            // ReceptionistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 860);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.panel1);
            this.IsMdiContainer = true;
            this.Name = "ReceptionistForm";
            this.Text = "Receptionist";
            ((System.ComponentModel.ISupportInitialize)(this.Appointment_Pic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.menuPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MenuPic)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer menuTransition;
        private System.Windows.Forms.PictureBox Appointment_Pic;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Button appointButton;
        private System.Windows.Forms.Button viewAttendanceButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button viewSalButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button DashboardButton;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.PictureBox MenuPic;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button sellTicketsButton;
    }
}