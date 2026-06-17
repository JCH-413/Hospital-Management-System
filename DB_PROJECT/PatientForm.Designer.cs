namespace DB_PROJECT
{
    partial class PatientForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PatientForm));
            this.menuTransition = new System.Windows.Forms.Timer(this.components);
            this.Appointment_Pic = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.appointHistoryButton = new System.Windows.Forms.Button();
            this.feedbackButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.editEHRButton = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.DashboardButton = new System.Windows.Forms.Button();
            this.bookAppointButton = new System.Windows.Forms.Button();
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
            this.Appointment_Pic.Location = new System.Drawing.Point(9, 190);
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
            this.pictureBox5.Location = new System.Drawing.Point(12, 360);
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
            this.pictureBox6.Location = new System.Drawing.Point(9, 443);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(56, 46);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 1;
            this.pictureBox6.TabStop = false;
            // 
            // appointHistoryButton
            // 
            this.appointHistoryButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.appointHistoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.appointHistoryButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.appointHistoryButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.appointHistoryButton.Location = new System.Drawing.Point(-3, 175);
            this.appointHistoryButton.Name = "appointHistoryButton";
            this.appointHistoryButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.appointHistoryButton.Size = new System.Drawing.Size(347, 77);
            this.appointHistoryButton.TabIndex = 0;
            this.appointHistoryButton.Text = "Appointment History";
            this.appointHistoryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.appointHistoryButton.UseVisualStyleBackColor = false;
            this.appointHistoryButton.Click += new System.EventHandler(this.appointHistoryButton_Click);
            // 
            // feedbackButton
            // 
            this.feedbackButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.feedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.feedbackButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.feedbackButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.feedbackButton.Location = new System.Drawing.Point(0, 345);
            this.feedbackButton.Name = "feedbackButton";
            this.feedbackButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.feedbackButton.Size = new System.Drawing.Size(347, 77);
            this.feedbackButton.TabIndex = 0;
            this.feedbackButton.Text = "Feedbacks";
            this.feedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.feedbackButton.UseVisualStyleBackColor = false;
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.logoutButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.logoutButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.logoutButton.Location = new System.Drawing.Point(-3, 428);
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
            this.panel6.Controls.Add(this.pictureBox1);
            this.panel6.Controls.Add(this.editEHRButton);
            this.panel6.Controls.Add(this.pictureBox2);
            this.panel6.Controls.Add(this.DashboardButton);
            this.panel6.Controls.Add(this.Appointment_Pic);
            this.panel6.Controls.Add(this.pictureBox5);
            this.panel6.Controls.Add(this.bookAppointButton);
            this.panel6.Controls.Add(this.pictureBox6);
            this.panel6.Controls.Add(this.appointHistoryButton);
            this.panel6.Controls.Add(this.feedbackButton);
            this.panel6.Controls.Add(this.logoutButton);
            this.panel6.Location = new System.Drawing.Point(3, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(354, 637);
            this.panel6.TabIndex = 11;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(11, 273);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(56, 46);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // editEHRButton
            // 
            this.editEHRButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.editEHRButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.editEHRButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.editEHRButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.editEHRButton.Location = new System.Drawing.Point(-1, 258);
            this.editEHRButton.Name = "editEHRButton";
            this.editEHRButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.editEHRButton.Size = new System.Drawing.Size(347, 77);
            this.editEHRButton.TabIndex = 4;
            this.editEHRButton.Text = "Edit Medical Records";
            this.editEHRButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editEHRButton.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.Desktop;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 107);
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
            this.DashboardButton.Location = new System.Drawing.Point(0, 9);
            this.DashboardButton.Name = "DashboardButton";
            this.DashboardButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.DashboardButton.Size = new System.Drawing.Size(347, 77);
            this.DashboardButton.TabIndex = 0;
            this.DashboardButton.Text = "Profile";
            this.DashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.DashboardButton.UseVisualStyleBackColor = false;
            this.DashboardButton.Click += new System.EventHandler(this.DashboardButton_Click);
            // 
            // bookAppointButton
            // 
            this.bookAppointButton.BackColor = System.Drawing.SystemColors.Desktop;
            this.bookAppointButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bookAppointButton.Font = new System.Drawing.Font("Berlin Sans FB", 12F);
            this.bookAppointButton.ForeColor = System.Drawing.Color.FloralWhite;
            this.bookAppointButton.Location = new System.Drawing.Point(0, 92);
            this.bookAppointButton.Name = "bookAppointButton";
            this.bookAppointButton.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
            this.bookAppointButton.Size = new System.Drawing.Size(346, 77);
            this.bookAppointButton.TabIndex = 0;
            this.bookAppointButton.Text = "Book Appointment";
            this.bookAppointButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bookAppointButton.UseVisualStyleBackColor = false;
            this.bookAppointButton.Click += new System.EventHandler(this.bookAppointButton_Click);
            // 
            // menuPanel
            // 
            this.menuPanel.BackColor = System.Drawing.SystemColors.Desktop;
            this.menuPanel.Controls.Add(this.panel6);
            this.menuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuPanel.Location = new System.Drawing.Point(0, 66);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(357, 789);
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
            this.panel1.Size = new System.Drawing.Size(1281, 66);
            this.panel1.TabIndex = 2;
            // 
            // PatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 855);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.panel1);
            this.IsMdiContainer = true;
            this.Name = "PatientForm";
            this.Text = "Patient";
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
        private System.Windows.Forms.Button appointHistoryButton;
        private System.Windows.Forms.Button feedbackButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button bookAppointButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button DashboardButton;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.PictureBox MenuPic;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button editEHRButton;
    }
}