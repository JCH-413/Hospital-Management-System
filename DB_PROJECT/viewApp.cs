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

namespace DB_PROJECT
{
    public partial class viewApp : Form
    {
        OracleConnection con;
        public viewApp()
        {
            InitializeComponent();
        }

        private void bookApp_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE=localhost:1521/XE;TNS_ADMIN=""C:\Users\My Computer\Oracle\network\admin"";PERSIST SECURITY INFO=True;USER ID=DBPROJECT;PASSWORD=qwerty";
            con = new OracleConnection(conStr);

            updateGrid();
        }

        private void updateGrid()
        {
            con.Open();
            OracleCommand getEmps = con.CreateCommand();
            getEmps.CommandText = "SELECT * FROM APPOINTMENTS WHERE status = 'BOOKED' AND patientid = " + LoginDetails.id;
            getEmps.CommandType = CommandType.Text;
            OracleDataReader empDR = getEmps.ExecuteReader();
            DataTable empDT = new DataTable();
            empDT.Load(empDR);
            dataGridView1.DataSource = empDT;
            con.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;
        }

        private void button_Click(object sender, EventArgs e)
        {
            con.Open();

            try
            {

                string query = "UPDATE APPOINTMENTS SET patientid = :patientid, status = 'BOOKED' WHERE appid = ";
                string id_str = dataGridView1.SelectedRows[0].Cells["APPID"].Value.ToString();

                query += id_str;
                using (OracleCommand command = new OracleCommand(query, con))
                {
                   
                    command.Parameters.Add(new OracleParameter("patientid", Convert.ToInt32(LoginDetails.id)));

                    int i = command.ExecuteNonQuery();

                    if (i != 0)
                    {
                        MessageBox.Show("Appointment Booking Successful!", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Appointment Booking Failed", "Captions", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            updateGrid();
        }
    }
}
