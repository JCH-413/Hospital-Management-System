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
using System.Windows.Input;

namespace DB_PROJECT
{
    public partial class MngApp : Form
    {
        OracleConnection con;
        public MngApp()
        {
            InitializeComponent();
        }

        private void MngApp_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);
        }

      

        private void button_Click(object sender, EventArgs e)
        {
            con.Open();

            try
            {

                string query = "INSERT INTO APPOINTMENTS (AppTime, Status, DoctorID) VALUES (:time, :status, :doctor_id)";
                using (OracleCommand command = new OracleCommand(query, con))
                {
                    
                    command.Parameters.Add("time", OracleDbType.TimeStamp).Value = new DateTime(date.Value.Year, date.Value.Month, date.Value.Day, time.Value.Hour, time.Value.Minute, time.Value.Second); ;
                    command.Parameters.Add(new OracleParameter("status", "AVAILABLE"));
                    command.Parameters.Add(new OracleParameter("doctor_id", Convert.ToInt32(LoginDetails.id)));

                    int i = command.ExecuteNonQuery();

                    if (i != 0)
                    {
                        MessageBox.Show("Appointment Addition Successful!", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Appointment Addition Failed", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

    }
}
