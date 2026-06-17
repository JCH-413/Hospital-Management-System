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

namespace DB_PROJECT
{
    public partial class ViewProfile : Form
    {
        OracleConnection con;
        public ViewProfile()
        {
            InitializeComponent();
        }

        private void ViewProfile_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);

            loadData();
        }

        private void loadData() 
        {
            con.Open();

            string query; 

            if (LoginDetails.isPatient)
            {
                query = "SELECT name, email, phone, cnic FROM PATIENT WHERE patient_id = :id";

            }
            else
            {
                query = "SELECT name, email, phone, cnic FROM STAFF WHERE staff_id = :id";
            }


            using (OracleCommand command = new OracleCommand(query, con))
            {
                command.Parameters.Add(new OracleParameter("id", LoginDetails.id));
                try
                {
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name.Text = reader.GetString(0);
                            email.Text = reader.GetString(1);
                            phone.Text = reader.GetString(2);
                            cnic.Text = reader.GetString(3);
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

        private void email_Click(object sender, EventArgs e)
        {

        }

        private void name_Click(object sender, EventArgs e)
        {

        }

        private void cnic_Click(object sender, EventArgs e)
        {

        }

        private void phone_Click(object sender, EventArgs e)
        {

        }
    }
}
