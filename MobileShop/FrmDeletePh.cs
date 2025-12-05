using Guna.UI.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MobileShop
{
    public partial class FrmDeletePh : Form
    {
        
        public FrmDeletePh()
        {
            InitializeComponent();
        }

        private void gunaDataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gunaAdvenceButton1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ToString()))
                {
                    con.Open();


                    string query = "SELECT * FROM Phone";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataGridView1DP.DataSource = dt;  // Show karto data in grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                string str = ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString;

                SqlConnection conn = new SqlConnection(str);

                conn.Open();

                string Id = txtI.Text;


                string query = "DELETE FROM Phone WHERE PhoneID = " + Id;
                SqlCommand cmd = new SqlCommand(query, conn);
                Clear();

                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Record deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }

        }
        private void Clear()
        {
            txtI.Clear();
            
        }

    }
}
