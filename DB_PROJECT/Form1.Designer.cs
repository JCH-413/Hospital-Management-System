namespace DatabaseProject
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.HeaderLabel = new System.Windows.Forms.Label();
            this.MenuPic = new System.Windows.Forms.PictureBox();
            this.menuPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.DashboardButton = new System.Windows.Forms.Button();
            this.empPanel = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.custSprtButton = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.recepButton = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.medicalStaffButton = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.empButton = new System.Windows.Forms.Button();
            this.Appointment_Pic = new System.Windows.Forms.PictureBox();
            this.appointButton = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.feedbackButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.empTransition = new System.Windows.Forms.Timer(this.components);
            this.menuTransition = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuPic)).BeginInit();
            this.menuPanel.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.empPanel.SuspendLayout();
            this.panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Appointment_Pic)).BeginInit();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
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
            this.panel1.Size = new System.Drawing.Size(1231, 66);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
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
            this.MenuPic.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // menuPanel
            // 
            this.menuPanel.BackColor = System.Drawing.SystemColors.Desktop;
            this.menuPanel.Controls.Add(this.panel2);
            this.menuPanel.Controls.Add(this.empPanel);
            this.menuPanel.Controls.Add(this.panel6);
            this.menuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuPanel.Location = new System.Drawing.Point(0, 66);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(357, 670);
            this.menuPanel.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.DashboardButton);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(354, 77);
            this.panel2.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(9, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // DashboardButton
            // 
            this.DashboardButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.DashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DashboardButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.DashboardButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.DashboardButton.Location = new System.Drawing.Point(-3, 0);
            this.DashboardButton.Name = "DashboardButton";
            this.DashboardButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.DashboardButton.Size = new System.Drawing.Size(347, 77);
            this.DashboardButton.TabIndex = 0;
            this.DashboardButton.Text = "Profile";
            this.DashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.DashboardButton.UseVisualStyleBackColor = false;
            this.DashboardButton.Click += new System.EventHandler(this.DashboardButton_Click);
            // 
            // empPanel
            // 
            this.empPanel.Controls.Add(this.panel9);
            this.empPanel.Controls.Add(this.panel8);
            this.empPanel.Controls.Add(this.panel5);
            this.empPanel.Controls.Add(this.panel3);
            this.empPanel.Location = new System.Drawing.Point(3, 86);
            this.empPanel.Name = "empPanel";
            this.empPanel.Size = new System.Drawing.Size(354, 337);
            this.empPanel.TabIndex = 9;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.pictureBox7);
            this.panel9.Controls.Add(this.custSprtButton);
            this.panel9.Location = new System.Drawing.Point(0, 254);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(343, 77);
            this.panel9.TabIndex = 11;
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(9, 15);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(56, 46);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 1;
            this.pictureBox7.TabStop = false;
            // 
            // custSprtButton
            // 
            this.custSprtButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.custSprtButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.custSprtButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.custSprtButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.custSprtButton.Location = new System.Drawing.Point(-3, 0);
            this.custSprtButton.Name = "custSprtButton";
            this.custSprtButton.Padding = new System.Windows.Forms.Padding(60, 0, 0, 0);
            this.custSprtButton.Size = new System.Drawing.Size(346, 77);
            this.custSprtButton.TabIndex = 0;
            this.custSprtButton.Text = "Customer Support";
            this.custSprtButton.UseVisualStyleBackColor = false;
            this.custSprtButton.Click += new System.EventHandler(this.custSprtButton_Click);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.pictureBox4);
            this.panel8.Controls.Add(this.recepButton);
            this.panel8.Location = new System.Drawing.Point(1, 171);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(343, 77);
            this.panel8.TabIndex = 10;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(9, 15);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(56, 46);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 1;
            this.pictureBox4.TabStop = false;
            // 
            // recepButton
            // 
            this.recepButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.recepButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.recepButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.recepButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.recepButton.Location = new System.Drawing.Point(-3, 0);
            this.recepButton.Name = "recepButton";
            this.recepButton.Padding = new System.Windows.Forms.Padding(60, 0, 0, 0);
            this.recepButton.Size = new System.Drawing.Size(346, 77);
            this.recepButton.TabIndex = 0;
            this.recepButton.Text = "Cashier";
            this.recepButton.UseVisualStyleBackColor = false;
            this.recepButton.Click += new System.EventHandler(this.recepButton_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.pictureBox3);
            this.panel5.Controls.Add(this.medicalStaffButton);
            this.panel5.Location = new System.Drawing.Point(1, 88);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(343, 77);
            this.panel5.TabIndex = 9;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(9, 15);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(56, 46);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 1;
            this.pictureBox3.TabStop = false;
            // 
            // medicalStaffButton
            // 
            this.medicalStaffButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.medicalStaffButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.medicalStaffButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.medicalStaffButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.medicalStaffButton.Location = new System.Drawing.Point(-3, 0);
            this.medicalStaffButton.Name = "medicalStaffButton";
            this.medicalStaffButton.Padding = new System.Windows.Forms.Padding(60, 0, 0, 0);
            this.medicalStaffButton.Size = new System.Drawing.Size(346, 77);
            this.medicalStaffButton.TabIndex = 0;
            this.medicalStaffButton.Text = "Doctor/Nurse";
            this.medicalStaffButton.UseVisualStyleBackColor = false;
            this.medicalStaffButton.Click += new System.EventHandler(this.medicalStaffButton_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.empButton);
            this.panel3.Location = new System.Drawing.Point(1, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(343, 77);
            this.panel3.TabIndex = 8;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(9, 15);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(56, 46);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // empButton
            // 
            this.empButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.empButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.empButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.empButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.empButton.Location = new System.Drawing.Point(-3, 0);
            this.empButton.Name = "empButton";
            this.empButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.empButton.Size = new System.Drawing.Size(346, 77);
            this.empButton.TabIndex = 0;
            this.empButton.Text = "Employees";
            this.empButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.empButton.UseVisualStyleBackColor = false;
            this.empButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // Appointment_Pic
            // 
            this.Appointment_Pic.BackColor = System.Drawing.SystemColors.Desktop;
            this.Appointment_Pic.Image = ((System.Drawing.Image)(resources.GetObject("Appointment_Pic.Image")));
            this.Appointment_Pic.Location = new System.Drawing.Point(9, 97);
            this.Appointment_Pic.Name = "Appointment_Pic";
            this.Appointment_Pic.Size = new System.Drawing.Size(56, 46);
            this.Appointment_Pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Appointment_Pic.TabIndex = 1;
            this.Appointment_Pic.TabStop = false;
            // 
            // appointButton
            // 
            this.appointButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.appointButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.appointButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.appointButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.appointButton.Location = new System.Drawing.Point(-3, 82);
            this.appointButton.Name = "appointButton";
            this.appointButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.appointButton.Size = new System.Drawing.Size(347, 77);
            this.appointButton.TabIndex = 0;
            this.appointButton.Text = "Appointments";
            this.appointButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.appointButton.UseVisualStyleBackColor = false;
            this.appointButton.Click += new System.EventHandler(this.appointButton_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.Desktop;
            this.panel6.Controls.Add(this.Appointment_Pic);
            this.panel6.Controls.Add(this.pictureBox5);
            this.panel6.Controls.Add(this.pictureBox6);
            this.panel6.Controls.Add(this.appointButton);
            this.panel6.Controls.Add(this.feedbackButton);
            this.panel6.Controls.Add(this.logoutButton);
            this.panel6.Location = new System.Drawing.Point(3, 429);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(354, 239);
            this.panel6.TabIndex = 11;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(9, 15);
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
            this.pictureBox6.Location = new System.Drawing.Point(9, 180);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(56, 46);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 1;
            this.pictureBox6.TabStop = false;
            // 
            // feedbackButton
            // 
            this.feedbackButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.feedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.feedbackButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.feedbackButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.feedbackButton.Location = new System.Drawing.Point(-3, 0);
            this.feedbackButton.Name = "feedbackButton";
            this.feedbackButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.feedbackButton.Size = new System.Drawing.Size(347, 77);
            this.feedbackButton.TabIndex = 0;
            this.feedbackButton.Text = "Feedbacks";
            this.feedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.feedbackButton.UseVisualStyleBackColor = false;
            this.feedbackButton.Click += new System.EventHandler(this.feedbackButton_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.logoutButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.logoutButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.logoutButton.Location = new System.Drawing.Point(-3, 165);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.logoutButton.Size = new System.Drawing.Size(347, 77);
            this.logoutButton.TabIndex = 0;
            this.logoutButton.Text = "Logout";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // empTransition
            // 
            this.empTransition.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // menuTransition
            // 
            this.menuTransition.Tick += new System.EventHandler(this.menuTransition_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1231, 736);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuPic)).EndInit();
            this.menuPanel.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.empPanel.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Appointment_Pic)).EndInit();
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.Button DashboardButton;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button empButton;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button feedbackButton;
        private System.Windows.Forms.PictureBox Appointment_Pic;
        private System.Windows.Forms.Button appointButton;
        private System.Windows.Forms.PictureBox MenuPic;
        private System.Windows.Forms.Timer empTransition;
        private System.Windows.Forms.Panel empPanel;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Button custSprtButton;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button recepButton;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button medicalStaffButton;
        private System.Windows.Forms.Timer menuTransition;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Button logoutButton;
    }
}

