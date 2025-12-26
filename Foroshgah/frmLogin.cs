using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
namespace Foroshgah
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        //void Conn()
        //{
        //    StreamReader str = new StreamReader(Application.StartupPath + "\\Connection.txt");
        //    string srvName = str.ReadLine();
        //    str.Close();
        //    con = new SqlConnection("" + srvName + "");
        //}
        DataSet Display()
        {
            //Conn();
            SqlDataAdapter da = new SqlDataAdapter("select * from karbarAnbar where Password=" + txtPassword.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "karbarAnbar");
            con.Close();
            return ds;
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            //try
            //{  
            //Conn();
            int i = 0;
            cmd = new SqlCommand("select count(*) from karbarAnbar where UserName=@N And Password=@F", con);
            cmd.Parameters.AddWithValue("@N", txtUserName.Text);
            cmd.Parameters.AddWithValue("@F", txtPassword.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            i = (int)cmd.ExecuteScalar();
            con.Close();

            if (i > 0)
            {
                //Menu frm = new Menu();
                //frm.flag = 1;
                //this.Hide();

                Menu moshtari = (Menu)Application.OpenForms["Menu"];
                moshtari.flag= 1;
                this.Close();
            }
            else
            {
                MessageBox.Show("نام کاربری یا کلمه عبور صحیح نمی باشد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }

            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("دیتابیس وصل نیست", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //}
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                buttonX1_Click(sender, e);
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                buttonX1_Click(sender, e);
        }

        private void groupPanel1_Click(object sender, EventArgs e)
        {

        }

        private void mskTarikh_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblSecound_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tmrCalTime_Tick(object sender, EventArgs e)
        {

        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            RecoveryPassword frm = new RecoveryPassword();
   
            frm.Show();
        }
    }
}
