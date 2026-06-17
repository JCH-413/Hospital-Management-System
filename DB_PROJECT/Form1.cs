using DB_PROJECT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DatabaseProject
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            menuTransition.Start();
        }

        bool empExpand = false;
        private void timer1_Tick(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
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

        private void DashboardButton_Click(object sender, EventArgs e)
        {
            
        }
        private void formDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void medicalStaffButton_Click(object sender, EventArgs e)
        {
            
        }
        private void formMed_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void recepButton_Click(object sender, EventArgs e)
        {
            
        }
        private void recept_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void custSprtButton_Click(object sender, EventArgs e)
        {
            
        }
        private void customer_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void appointButton_Click(object sender, EventArgs e)
        {
            
        }
        private void appoint_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void feedbackButton_Click(object sender, EventArgs e)
        {
            
        }
        private void feedback_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        // Logout Button
        private void button1_Click(object sender, EventArgs e)
        {
            SigninForm signin = new SigninForm();
            signin.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
