using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.Collections;

namespace DB_PROJECT
{
    public partial class MngEmp : Form
    {
        OracleConnection con;
        public MngEmp()
        {
            InitializeComponent();
        }

        private void MngDoctor_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            name.Text = phone.Text = email.Text = cnic.Text = password.Text = "";

            string mode = comboBox1.SelectedItem.ToString();
            button.Text = mode;

            if (mode == "Edit" || mode == "Delete")
            {
                id.Visible = true;
                id_label.Visible = true;
            }
            else
            {
                id.Visible = false;
                id_label.Visible = false;
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            con.Open();

            try
            {
                string mode = comboBox1.SelectedItem.ToString();
                string query = "";

                if(mode == "Create")
                {
                    query = "INSERT INTO STAFF (name, email, password, phone, cnic, role) VALUES (:name, :email, :password, :phone, :cnic, :role)";
                }
                else if (mode == "Edit")
                {
                    query = "UPDATE STAFF SET name = :name, email = :email, password = :password, phone = :phone, cnic = :cnic, role = :role WHERE staff_id = :id";

                }
                else if (mode == "Delete")
                {
                    query = "DELETE FROM STAFF WHERE staff_id = :id";
                }

                using (OracleCommand command = new OracleCommand(query, con))
                {
                    if(mode == "Create" || mode == "Edit")
                    {
                        command.Parameters.Add(new OracleParameter("name", name.Text));
                        command.Parameters.Add(new OracleParameter("email", email.Text));
                        command.Parameters.Add(new OracleParameter("password", password.Text));
                        command.Parameters.Add(new OracleParameter("phone", phone.Text));
                        command.Parameters.Add(new OracleParameter("cnic", cnic.Text));
                        command.Parameters.Add(new OracleParameter("role", role.SelectedItem.ToString()));
                    }

                    if (mode == "Delete" || mode == "Edit")
                    {
                        command.Parameters.Add(new OracleParameter("id", id.Text));
                    }

                    

                    int i = command.ExecuteNonQuery();

                    if (i != 0)
                    {
                        MessageBox.Show("Successful!", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Failed", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void id_Leave(object sender, EventArgs e)
        {
            con.Open();

            string query = "SELECT name, email, password, phone_no, cnic, role FROM STAFF WHERE staff_id = :id";
            using (OracleCommand command = new OracleCommand(query, con))
            {
                command.Parameters.Add(new OracleParameter("id", id.Text));
                try
                {
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name.Text = reader.GetString(0);
                            email.Text = reader.GetString(1);
                            password.Text = reader.GetString(2);
                            phone.Text = reader.GetString(3);
                            cnic.Text = reader.GetString(4);
                            role.Text = reader.GetString(5);
                           
                        }
                        else
                        {
                            // No User with this email found
                            MessageBox.Show("No Record Found!");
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
    }
}
