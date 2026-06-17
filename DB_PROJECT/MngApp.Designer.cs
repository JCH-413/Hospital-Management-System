namespace DB_PROJECT
{
    partial class MngApp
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
            this.label1 = new System.Windows.Forms.Label();
            this.button = new System.Windows.Forms.Button();
            this.date = new System.Windows.Forms.DateTimePicker();
            this.time = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Britannic Bold", 14F);
            this.label1.Location = new System.Drawing.Point(81, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "MANAGE APPOINTMENTS";
            // 
            // button
            // 
            this.button.BackColor = System.Drawing.SystemColors.Desktop;
            this.button.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.button.ForeColor = System.Drawing.Color.FloralWhite;
            this.button.Location = new System.Drawing.Point(182, 272);
            this.button.Name = "button";
            this.button.Size = new System.Drawing.Size(235, 42);
            this.button.TabIndex = 25;
            this.button.Text = "Add Timeslot";
            this.button.UseVisualStyleBackColor = false;
            this.button.Click += new System.EventHandler(this.button_Click);
            // 
            // date
            // 
            this.date.Location = new System.Drawing.Point(87, 203);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(308, 26);
            this.date.TabIndex = 30;
            this.date.Value = new System.DateTime(2024, 5, 16, 1, 4, 31, 0);
            // 
            // time
            // 
            this.time.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.time.Location = new System.Drawing.Point(414, 203);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(127, 26);
            this.time.TabIndex = 31;
            this.time.Value = new System.DateTime(2024, 5, 16, 1, 4, 31, 0);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(83, 176);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 24);
            this.label7.TabIndex = 32;
            this.label7.Text = "Timeslot";
            this.label7.Visible = false;
            // 
            // MngApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1291, 822);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.time);
            this.Controls.Add(this.date);
            this.Controls.Add(this.button);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MngApp";
            this.Text = "MngDoctor";
            this.Load += new System.EventHandler(this.MngApp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button;
        private System.Windows.Forms.DateTimePicker date;
        private System.Windows.Forms.DateTimePicker time;
        private System.Windows.Forms.Label label7;
    }
}