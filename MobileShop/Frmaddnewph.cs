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
    public partial class Frmaddnewph : Form
    {
        public Frmaddnewph()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string str = ConfigurationManager.ConnectionStrings["Sqlcon"].ToString();
                SqlConnection conn = new SqlConnection(str);
                conn.Open();
                string Company = txtcompany.Text;
                string ModelName = txtmodel.Text;
                string RAM = txtram.Text;
                string InternalStorage = txtinternalstorage.Text;
                string ExpandableMemory = txtexpandablem.Text;
                string Display = txtdisplay.Text;
                string RearCamera = txtrearcamera.Text;
                string FrontCamera = txtfrontcamera.Text;
                string SimType = txtsimtype.Text;
                string FingerprintSensor = txtfingerprint.Text;
                string NetworkType = txtnetworktype.Text;
                string Price = txtprice.Text;
                string query = "INSERT INTO Phone(Company, ModelName, RAM, InternalStorage, ExpandableMemory, Display, RearCamera, FrontCamera, SimType, FingerprintSensor, NetworkType, Price)VALUES('" + txtcompany.Text + "','" + txtmodel.Text + "','" + txtram.Text + "','" + txtinternalstorage.Text + "','" + txtexpandablem.Text + "','" + txtdisplay.Text + "','" + txtrearcamera.Text + "', '" + txtfrontcamera.Text + "','" + txtsimtype.Text + "','" + txtfingerprint.Text + "','" + txtnetworktype.Text + "','" + txtprice.Text + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Record Save Successfully!");
                }
                else
                {
                    MessageBox.Show("failed to save Record");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);

            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            try
            {
                // Clear all textboxes
                txtcompany.Clear();
                txtmodel.Clear();
                txtram.SelectedIndex = -1;             // ComboBox
                txtinternalstorage.SelectedIndex = -1; // ComboBox
                txtexpandablem.SelectedIndex = -1;     // ComboBox
                txtdisplay.SelectedIndex = -1;         // ComboBox
                txtrearcamera.SelectedIndex = -1;
                txtfrontcamera.SelectedIndex = -1;
                txtsimtype.SelectedIndex = -1;         // ComboBox
                txtfingerprint.SelectedIndex = -1;     // ComboBox
                txtnetworktype.SelectedIndex = -1;
                txtprice.Clear();

                // Optionally, set focus back to the first textbox
                txtcompany.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while resetting: " + ex.Message);
            }
        }

        private void txtcompany_TextChanged(object sender, EventArgs e)
        {

        }

        private void Frmaddnewph_Load(object sender, EventArgs e)
        {

        }

        private void btncut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    } 

    
}



    


