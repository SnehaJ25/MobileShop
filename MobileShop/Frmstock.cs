using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace MobileShop
{
    public partial class Frmstock : Form
    {
        public Frmstock()
        {
            InitializeComponent();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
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

                    gunaDataGridView1.DataSource = dt;  // Show karto data in grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void gunaDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
    {
                DataGridViewRow row = gunaDataGridView1.Rows[e.RowIndex];

                txtCn.Text = row.Cells[1].Value.ToString();
                txtModelName.Text = row.Cells[2].Value.ToString();
                txtRM.Text = row.Cells[3].Value.ToString();
                txtIS.Text = row.Cells[4].Value.ToString();
                txtEM.Text = row.Cells[5].Value.ToString();
                txtDy.Text = row.Cells[10].Value.ToString();
                txtRC.Text = row.Cells[6].Value.ToString();
                txtFC.Text = row.Cells[7].Value.ToString();
               txtST.Text = row.Cells[8].Value.ToString();
                txtFS.Text = row.Cells[9].Value.ToString();
                txtN.Text = row.Cells[11].Value.ToString();
                txtPP.Text = row.Cells[12].Value.ToString();
            }
        }
    }
}

