using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace MobileShop
{
    public partial class Frmregistration : Form
    {
        public Frmregistration()
        {
            InitializeComponent();
        }

        private void Frmregistration_Load(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtfullname.Text))
            {
                MessageBox.Show("Full Name is required!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtmobile.Text) || txtmobile.Text.Length != 10)
            {
                MessageBox.Show("Enter a valid 10-digit Mobile Number!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtemail.Text) || !txtemail.Text.Contains("@"))
            {
                MessageBox.Show("Enter a valid Email ID!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtusername.Text))
            {
                MessageBox.Show("Username is required!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtpassword.Text) || txtpassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!");
                return;
            }

            try
            {
                string str = ConfigurationManager.ConnectionStrings["Sqlcon"].ToString();
                SqlConnection conn = new SqlConnection(str);
                conn.Open();
                string FullName = txtfullname.Text;
                string MobileNo = txtmobile.Text;
                string EmailId = txtemail.Text;
                string City = txtcity.Text;
                string Gender = txtGender.Text;
                string UserName = txtusername.Text;
                string Password = txtpassword.Text;

                string query = "INSERT INTO CustomerRegistration (FullName, MobileNo, EmailID, City, Gender, UserName, Password) VALUES ('" + txtfullname.Text + "','" + txtmobile.Text + "','" + txtemail.Text + "','" + txtcity.Text + "','" + txtGender.Text + "','" + txtusername.Text + "','" + txtpassword.Text + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                {
                    MessageBox.Show("Record Save Successfully!");
                    Clear();
                }

                else
                {
                    MessageBox.Show("Failed to save record.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
                throw;
            }
        }




        private void btnback_Click(object sender, EventArgs e)
        {
            Frmmobile mainForm = new Frmmobile();
            mainForm.Show();

            // Close current Registration form
            this.Close();
        }

        private void txtGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void Clear()
        {
            txtfullname.Clear();
            txtmobile.Clear();
            txtemail.Clear();
            txtcity.Clear();

            txtusername.Clear();
            txtpassword.Clear();
        }
    }
    

    }

