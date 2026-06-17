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
    public partial class PatientForm : Form
    {
        ViewProfile profile;
        bookApp bookapp;
        viewApp viewapp;
        public PatientForm()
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

        private void bookAppointButton_Click(object sender, EventArgs e)
        {
            if (bookapp == null)
            {
                bookapp = new bookApp();
                bookapp.MdiParent = this;
                bookapp.Show();
            }
            else
            {
                bookapp.Activate();
            }
        }

        private void appointHistoryButton_Click(object sender, EventArgs e)
        {
            if (viewapp == null)
            {
                viewapp = new viewApp();
                viewapp.MdiParent = this;
                viewapp.Show();
            }
            else
            {
                viewapp.Activate();
            }
        }
    }
}
