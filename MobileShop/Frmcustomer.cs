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

namespace MobileShop
{
    public partial class Frmcustomer : Form
    {

        public Frmcustomer()
        {
            InitializeComponent();
        }

        private void Frmcustomer_Load(object sender, EventArgs e)
        {

        }

        //private void gunaComboBox1_Enter(object sender, EventArgs e)
        //{
        //}





        private void txtcompany_Dropdown_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnpurchesiteam_Click(object sender, EventArgs e)
        {
           
            // 1️⃣ Check validation (all fields must be filled)
            if (string.IsNullOrWhiteSpace(txtname.Text) ||
                string.IsNullOrWhiteSpace(txtgender.Text) ||
                string.IsNullOrWhiteSpace(txtMobileN.Text) ||
                string.IsNullOrWhiteSpace(txtAdd.Text) ||
                string.IsNullOrWhiteSpace(txtcompany.Text) ||
                string.IsNullOrWhiteSpace(txtmodel.Text) ||
                string.IsNullOrWhiteSpace(txtPricE.Text) ||
                string.IsNullOrWhiteSpace(txtRam.Text) ||
                string.IsNullOrWhiteSpace(txtInternalS.Text) ||
                string.IsNullOrWhiteSpace(txtExpandableS.Text) ||
                string.IsNullOrWhiteSpace(txtRearC.Text) ||
                string.IsNullOrWhiteSpace(txtFrontC.Text) ||
                string.IsNullOrWhiteSpace(txtFingerP.Text))
            {
                MessageBox.Show("⚠ Please fill all fields before purchasing!");
                return;
            }

            try
            {
                string str = ConfigurationManager.ConnectionStrings["Sqlcon"].ToString();
                SqlConnection conn = new SqlConnection(str);
                conn.Open();
                string Name = txtname.Text;
                string Gender = txtgender.Text;
                string MobileNo = txtMobileN.Text;
                string Address = txtAdd.Text;
                string Company = txtcompany.Text;
                string ModelName = txtmodel.Text;
                string Price = txtPricE.Text;
                string RAM = txtRam.Text;
                string InternalStorage = txtInternalS.Text;
                string ExpandableMemory = txtExpandableS.Text;
                string RearCamera = txtRearC.Text;
                string FrontCamera = txtFrontC.Text;

                string FingerprintSensor = txtFingerP.Text;


                string query = "INSERT INTO CustomerPurchase(Name, Gender, MobileNo, Address, Company, Model, Price, Ram, RearCamera, FrontCamera, InternalStorage, ExpandableStorage, FingerprintSensor)VALUES('" + txtname.Text + "','" + txtgender.Text + "','" + txtMobileN.Text + "','" + txtAdd.Text + "','" + txtcompany.Text + "','" + txtmodel.Text + "','" + txtPricE.Text + "', '" + txtRam.Text + "','" + txtRearC.Text + "','" + txtFrontC.Text + "','" + txtInternalS.Text + "','" + txtExpandableS.Text + "','" + txtFingerP.Text + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show(
    "✅ Purchase Successful!" +
    "\nCustomer: " + txtname.Text +
    "\nModel: " + txtmodel.Text +
    "\nPrice: ₹" + txtPricE.Text +
    "\nDate: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"),
    "Purchase Receipt"
);

                }
                else
                {
                    MessageBox.Show("fail");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }

        }
    }


    
}  
    

