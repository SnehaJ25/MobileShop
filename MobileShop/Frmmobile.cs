
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MobileShop
{
    public partial class Frmmobile : Form
    {
        public Frmmobile()
        {
            InitializeComponent();
        }
        private void LoadFormInPanel(Form form)
        {
            panelContainer.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContainer.Controls.Add(form);
            form.Show();
        }



        private void btnExist_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnminmize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    Frmaddnewph fr = new Frmaddnewph();
        //    fr.Show();
        //    this.Hide();
        //}

        private void btnsignup_Click(object sender, EventArgs e)
        {
            //Frmregistration fr=new Frmregistration();
            //fr.Show();
            //this.Hide();
            LoadFormInPanel(new Frmregistration());
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //FrmLogin fr = new FrmLogin();
            //fr.Show();
            //this.Hide();
            LoadFormInPanel(new FrmLogin());

        }

        

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void btncustomers_Click(object sender, EventArgs e)
        {

        }

        private void gunaAdvenceButton5_Click(object sender, EventArgs e)
        {
            //Frmaddnewph fr = new Frmaddnewph();
            //fr.Show();
            //this.Hide();
            LoadFormInPanel(new Frmaddnewph());
        }

        private void gunaAdvenceButton1_Click(object sender, EventArgs e)
        {
            //Frmcustomer fr = new Frmcustomer();
            //fr.Show();
            //this.Hide();
            LoadFormInPanel(new Frmcustomer());
        }

        private void panel_Paint(object sender, PaintEventArgs e)
        { }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

            
        }

        private void panelContainer_Paint_1(object sender, PaintEventArgs e)
        {


        }

        private void gunaAdvenceButton4_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new Frmstock());
        }

        private void btncustReport_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FrmcustRecord());
        }

        private void btnDeleteph_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FrmDeletePh());
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FrmLogin());
        }

        private void gunaButton2_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new Frmregistration());
        }
    }
    }


