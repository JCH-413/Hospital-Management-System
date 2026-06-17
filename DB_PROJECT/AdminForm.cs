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
    public partial class AdminForm : Form
    {
        ViewProfile profile;
        MngEmp doctor;
        ViewEmp cashier;
        MngCustomerSupport customerSupport;
        ViewFeedbackForm feedback;
        public AdminForm()
        {
            InitializeComponent();
        }

        bool empExpand = false;
        private void empTransition_Tick(object sender, EventArgs e)
        {
            if (!empExpand)
            {
                empPanel.Height += 10;
                if (empPanel.Height >= 212)
                {
                    empTransition.Stop();
                    empExpand = true;
                }
            }
            else
            {
                empPanel.Height -= 10;
                if (empPanel.Height <= 60)
                {
                    empTransition.Stop();
                    empExpand = false;
                }
            }
        }
        private void empButton_Click(object sender, EventArgs e)
        {
            empTransition.Start();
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
                panel2.Width = menuPanel.Width;
                empPanel.Width = menuPanel.Width;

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
                panel2.Width = menuPanel.Width;
                empPanel.Width = menuPanel.Width;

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

        private void medicalStaffButton_Click(object sender, EventArgs e)
        {
            if (doctor == null)
            {
                doctor = new MngEmp();
                doctor.FormClosed += doctor_FormClosed;
                doctor.MdiParent = this;
                doctor.Show();
            }
            else
            {
                doctor.Activate();
            }
        }
        private void doctor_FormClosed(object sender, FormClosedEventArgs e)
        {
            doctor = null;
        }
        private void recepButton_Click(object sender, EventArgs e)
        {
            if (cashier == null)
            {
                cashier = new ViewEmp();
                cashier.FormClosed += cashier_FormClosed;
                cashier.MdiParent = this;
                cashier.Show();
            }
            else
            {
                cashier.Activate();
            }
        }
        private void cashier_FormClosed(object sender, FormClosedEventArgs e)
        {
            cashier = null;
        }

        private void custSprtButton_Click(object sender, EventArgs e)
        {
            if (customerSupport == null)
            {
                customerSupport = new MngCustomerSupport();
                customerSupport.FormClosed += customerSupport_FormClosed;
                customerSupport.MdiParent = this;
                customerSupport.Show();
            }
            else
            {
                customerSupport.Activate();
            }
        }
        private void customerSupport_FormClosed(object sender, FormClosedEventArgs e)
        {
            customerSupport = null;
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

        private void appointButton_Click(object sender, EventArgs e)
        {

        }
    }
}
