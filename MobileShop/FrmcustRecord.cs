using Guna.UI.WinForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MobileShop
{
    public partial class FrmcustRecord : Form
    {
        public FrmcustRecord()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (txtSearchBy.SelectedItem.ToString() == "Name")
            {
                txtCM.Text = "Enter Name:";  // lbl or txt for placeholder
            }
            else if (txtSearchBy.SelectedItem.ToString() == "Mobile No")
            {
                txtCM.Text = "Enter Mobile No:";
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ToString()))
                {
                    con.Open();

                    
                    string query = $"SELECT * FROM CustomerPurchase where name like'%{@txtCMsearch.Text.ToLower().ToString().Trim()}%'";
                    
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataGridView1CR.DataSource = dt;  // Show karto data in grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }
        







private void DataGridView1CR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

    }
}





    



