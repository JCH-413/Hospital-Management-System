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
    public partial class SigninForm : Form
    {
        OracleConnection con;
        public SigninForm()
        {
            InitializeComponent();
        }

        private void SigninForm_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);
        }

        private void signinButton_Click(object sender, EventArgs e)
        {
            con.Open();

            string query = "SELECT patient_id, password FROM PATIENT WHERE email = :email";
            string role = categoryBox.SelectedItem.ToString().ToUpper();


            if (role != "PATIENT")
            {
                query = "SELECT staff_id, password, role FROM STAFF WHERE email = :email";
            }

            using (OracleCommand command = new OracleCommand(query, con))
            {
                command.Parameters.Add(new OracleParameter("email", emailTxt.Text));
                try
                {
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            LoginDetails.id = reader.GetString(0);
                            string real_password = reader.GetString(1);
                            string real_role;

                            if (role != "PATIENT")
                            {
                                real_role = reader.GetString(2);
                                LoginDetails.isPatient = false;
                            }
                            else
                            {
                                real_role = "PATIENT";
                                LoginDetails.isPatient= true;
                            }

                           

                            if (real_password == passwordTxt.Text)
                            {
                                if (real_role == role)
                                {
                                    if (role == "PATIENT")
                                    {
                                        PatientForm obj = new PatientForm();
                                        obj.Show();
                                        this.Hide();
                                    }
                                    else if (role == "ADMIN")
                                    {
                                        AdminForm obj = new AdminForm();
                                        obj.Show();
                                        this.Hide();
                                    }
                                    else if (role == "DOCTOR/NURSE")
                                    {
                                        DoctorForm obj = new DoctorForm();
                                        obj.Show();
                                        this.Hide();
                                    }
                                    else if (role == "CUSTOMERSUPPORT")
                                    {
                                        CustomerSupportForm obj = new CustomerSupportForm();
                                        obj.Show();
                                        this.Hide();
                                    }
                                    else if (role == "RECEPTIONIST")
                                    {
                                        ReceptionistForm obj = new ReceptionistForm();
                                        obj.Show();
                                        this.Hide();
                                    }
                                }
                                else
                                {
                                    // Login failed
                                    MessageBox.Show("Wrong Role");
                                }
                            }
                            else
                            {
                                // Login failed
                                MessageBox.Show("Wrong Credentials");
                            }
                        }
                        else
                        {
                            // No User with this email found
                            MessageBox.Show("Wrong Email");
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("errr");
                }

            }

            con.Close();
        }

        private void signUp_Click(object sender, EventArgs e)
        {
            SignupForm obj = new SignupForm();
            obj.Show();
            this.Hide();
        }
    }
}
