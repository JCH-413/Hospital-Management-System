using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DB_PROJECT
{
    public partial class CustomerSupportForm : Form
    {
        ViewProfile profile;
        ViewFeedbackForm feedback;
        ViewSalaryForm salary;
        ViewAttendanceForm attendance;
        public CustomerSupportForm()
        {
            InitializeComponent();
        }
        
        bool menuExpand = true;
        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if (!menuExpand)
            {
                menuPanel.Width += 10;
                if (menuPanel.Width >= 230)
                {
                    menuTransition.Stop();
                    menuExpand = true;
                }
                panel6.Width = menuPanel.Width;
            }
            else
            {
                menuPanel.Width -= 10;
                if (menuPanel.Width <= 50)
                {
                    menuTransition.Stop();
                    menuExpand = false;
                }
                panel6.Width = menuPanel.Width;
            }
        }
        private void MenuPic_Click(object sender, EventArgs e)
        {
            menuTransition.Start();
        }

        // BUTTONS FUNCTIONALITY ----
        private void logoutButton_Click(object sender, EventArgs e)
        {
            SigninForm signin = new SigninForm();
            signin.Show();
            this.Hide();
        }
        private void DashboardButton_Click(object sender, EventArgs e)
        {
            if (profile == null)
            {
                profile = new ViewProfile();
                profile.FormClosed += profile_FormClosed;
                profile.MdiParent = this;
                profile.Show();
            }
            else
            {
                profile.Activate();
            }
        }
        private void profile_FormClosed(object sender, FormClosedEventArgs e)
        {
            profile = null;
        }
        private void feedbackButton_Click(object sender, EventArgs e)
        {
            if (feedback == null)
            {
                feedback = new ViewFeedbackForm();
                feedback.FormClosed += feedback_FormClosed;
                feedback.MdiParent = this;
                feedback.Show();
            }
            else
            {
                feedback.Activate();
            }
        }
        private void feedback_FormClosed(object sender, FormClosedEventArgs e)
        {
            feedback = null;
        }
        private void viewSalButton_Click(object sender, EventArgs e)
        {
            if (salary == null)
            {
                salary = new ViewSalaryForm();
                salary.FormClosed += salary_FormClosed;
                salary.MdiParent = this;
                salary.Show();
            }
            else
            {
                salary.Activate();
            }
        }
        private void salary_FormClosed(object sender, FormClosedEventArgs e)
        {
            salary = null;
        }
        private void viewAttendButton_Click(object sender, EventArgs e)
        {
            if (attendance == null)
            {
                attendance = new ViewAttendanceForm();
                attendance.FormClosed += attendance_FormClosed;
                attendance.MdiParent = this;
                attendance.Show();
            }
            else
            {
                attendance.Activate();
            }
        }
        private void attendance_FormClosed(object sender, FormClosedEventArgs e)
        {
            attendance = null;
        }
        
    }
}
