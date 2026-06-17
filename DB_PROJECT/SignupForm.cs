using DatabaseProject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Numerics;

namespace DB_PROJECT
{
    public partial class SignupForm : Form
    {
        OracleConnection con;
        public SignupForm()
        {
            InitializeComponent();
        }

        private void SigninForm_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);
        }
        private void signUp_Click(object sender, EventArgs e)
        {
            con.Open();

            try
            {

                string query = "INSERT INTO PATIENT (name, email, password, phone, cnic) VALUES (:name, :email, :password, :phone, :cnic)";
                using (OracleCommand command = new OracleCommand(query, con))
                {

                    command.Parameters.Add(new OracleParameter("name", name.Text));
                    command.Parameters.Add(new OracleParameter("email", email.Text));
                    command.Parameters.Add(new OracleParameter("password", password.Text));
                    command.Parameters.Add(new OracleParameter("phone", phone.Text));
                    command.Parameters.Add(new OracleParameter("cnic", cnic.Text));

                    int i = command.ExecuteNonQuery();

                    if (i != 0)
                    {
                        MessageBox.Show("Patient Sign Up Successful!", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Patient Sign Up Failed", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            SigninForm obj = new SigninForm();
            obj.Show();
            this.Hide();
        }
    }
}
