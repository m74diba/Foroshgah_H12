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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        DataSet Display()
        {

            SqlDataAdapter da = new SqlDataAdapter("select * from Karbar where Password='" + txtPassword.Text + "' and UserName='" + txtUserName.Text + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Karbar");
            con.Close();
            return ds;
        }

        private void btnVrod_Click(object sender, EventArgs e)
        {
            int i = 0;
            cmd = new SqlCommand("select count(*) from karbar where UserName=@N And Password=@F", con);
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
                cmd.Parameters.Clear();
                cmd.Connection = con;
                cmd.CommandText = "select CodeM from Karbar where UserName='" + txtUserName.Text + "' and Password='" + txtPassword.Text + "'";
                SqlDataReader dr1;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr1 = cmd.ExecuteReader();
                if (dr1.Read())
                {
                    CodeM.Text = dr1["CodeM"].ToString();
                    dr1.Close();
                }
                dr1.Close();
                //----------------------
                var ds = Display();
                AccessLevel.CodeM = int.Parse(ds.Tables[0].Rows[0]["CodeM"].ToString());

                AccessLevel.ADU = int.Parse(ds.Tables[0].Rows[0]["ADU"].ToString());
                AccessLevel.DLU = int.Parse(ds.Tables[0].Rows[0]["DLU"].ToString());
                AccessLevel.UPU = int.Parse(ds.Tables[0].Rows[0]["UPU"].ToString());

                AccessLevel.ADK = int.Parse(ds.Tables[0].Rows[0]["ADK"].ToString());
                AccessLevel.DLK = int.Parse(ds.Tables[0].Rows[0]["DLK"].ToString());
                AccessLevel.UPK = int.Parse(ds.Tables[0].Rows[0]["UPK"].ToString());

                AccessLevel.ADM = int.Parse(ds.Tables[0].Rows[0]["ADM"].ToString());
                AccessLevel.DLM = int.Parse(ds.Tables[0].Rows[0]["DLM"].ToString());
                AccessLevel.UPM = int.Parse(ds.Tables[0].Rows[0]["UPM"].ToString());

                AccessLevel.ADFKH = int.Parse(ds.Tables[0].Rows[0]["ADFKH"].ToString());
                AccessLevel.DLFKH = int.Parse(ds.Tables[0].Rows[0]["DLFKH"].ToString());
                AccessLevel.UPFKH = int.Parse(ds.Tables[0].Rows[0]["UPFKH"].ToString());

                AccessLevel.ADFF = int.Parse(ds.Tables[0].Rows[0]["ADFF"].ToString());
                AccessLevel.DLFF = int.Parse(ds.Tables[0].Rows[0]["DLFF"].ToString());
                AccessLevel.UPFF = int.Parse(ds.Tables[0].Rows[0]["UPFF"].ToString());

                AccessLevel.ADCHKP = int.Parse(ds.Tables[0].Rows[0]["ADCHKP"].ToString());
                AccessLevel.DLCHKP = int.Parse(ds.Tables[0].Rows[0]["DLCHKP"].ToString());
                AccessLevel.UPCHKP = int.Parse(ds.Tables[0].Rows[0]["UPCHKP"].ToString());

                AccessLevel.ADCHKD = int.Parse(ds.Tables[0].Rows[0]["ADCHKD"].ToString());
                AccessLevel.DLCHKD = int.Parse(ds.Tables[0].Rows[0]["DLCHKD"].ToString());
                AccessLevel.UPCHKD = int.Parse(ds.Tables[0].Rows[0]["UPCHKD"].ToString());

                AccessLevel.ADD = int.Parse(ds.Tables[0].Rows[0]["ADDR"].ToString());
                AccessLevel.DLD = int.Parse(ds.Tables[0].Rows[0]["DLDR"].ToString());
                AccessLevel.UPD = int.Parse(ds.Tables[0].Rows[0]["UPDR"].ToString());

                AccessLevel.ADP = int.Parse(ds.Tables[0].Rows[0]["ADP"].ToString());
                AccessLevel.DLP = int.Parse(ds.Tables[0].Rows[0]["DLP"].ToString());
                AccessLevel.UPP = int.Parse(ds.Tables[0].Rows[0]["UPP"].ToString());

             
                AccessLevel.TN = int.Parse(ds.Tables[0].Rows[0]["TN"].ToString());
                AccessLevel.BK = int.Parse(ds.Tables[0].Rows[0]["BK"].ToString());
                AccessLevel.RS = int.Parse(ds.Tables[0].Rows[0]["RS"].ToString());

                this.Hide();
                Menu frm = new Menu();
                frm.lblUser.Text = "سلام  " + txtUserName.Text;
                frm.Password = txtPassword.Text;
                frm.CodeM = CodeM.Text;
                frm.ShowDialog();

            }
            else
            {
                MessageBox.Show("نام کاربری یا کلمه عبور صحیح نمی باشد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }

        }

        private void btnKhroj_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblFP_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RecoveryPassword frm = new RecoveryPassword();
            frm.ShowDialog();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        void CheckInfo1()
        {
            int i1 = 0;
            cmd.Parameters.Clear();
            cmd = new SqlCommand("select count(*) from Tanzimat", con);
            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            i1 = (int)cmd.ExecuteScalar();
            con.Close();
            if (i1 > 0) { }
            else
            {
                frmUser frm1 = new frmUser();
                frm1.lblCheck.Text = "1";
                frm1.ShowDialog();
            }
        }
        //void CheckUser()
        //{
        //    int i = 0;
        //    cmd.Parameters.Clear();
        //    cmd = new SqlCommand("select count(*) from Karbar", con);
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    i = (int)cmd.ExecuteScalar();
        //    con.Close();
        //    if (i > 0) { }
        //    else
        //    {
        //        new frmUser().ShowDialog();
        //    }
        //}
        private void login_Load(object sender, EventArgs e)
        {
            try
            {
                CheckInfo1();
            }
            catch (Exception) { }
        }

        private void groupPanel1_Click(object sender, EventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
