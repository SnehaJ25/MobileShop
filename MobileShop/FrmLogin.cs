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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MobileShop
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtuser.Text) || string.IsNullOrWhiteSpace(txtpass.Text))
    {
        MessageBox.Show("⚠ Please enter both Username and Password", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }
            
            gunaWinCircleProgressIndicator1.Visible = true; // show rotating loader

            Task.Run(() =>
            
            {
                try
                {
                    string str = ConfigurationManager.ConnectionStrings["Sqlcon"].ToString();
                    using (SqlConnection conn = new SqlConnection(str))
                    {
                        conn.Open();

                        string query = "SELECT COUNT(*) FROM CustomerRegistration WHERE UserName = @UserName AND Password = @Password";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@UserName", txtuser.Text);
                        cmd.Parameters.AddWithValue("@Password", txtpass.Text);

                        int count = (int)cmd.ExecuteScalar();

                        this.Invoke(new Action(() =>
                        {
                            gunaWinCircleProgressIndicator1.Visible = false; // hide after checking

                            if (count > 0)
                            {
                                MessageBox.Show("✅ Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Frmmobile main = new Frmmobile();
                                main.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("❌ Invalid Username or Password!\nPlease Register Again.");
                                Frmregistration re = new Frmregistration();
                                re.Show();
                                this.Hide();
                            }
                        }));
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                    {
                        gunaWinCircleProgressIndicator1.Visible = false;
                        MessageBox.Show("Error: " + ex.Message);
                    }));
                }
            });
        }

        
           

       
            
            






        private void btncancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //FrmForgotPassword frm = new FrmForgotPassword();
            //frm.ShowDialog();
        }

        

        

        
    }
}

