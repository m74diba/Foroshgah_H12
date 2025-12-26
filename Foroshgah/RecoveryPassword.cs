using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using DevComponents.DotNetBar;

namespace Foroshgah
{
    public partial class RecoveryPassword : Office2007Form
    {
        public RecoveryPassword()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
      
        private void RecoveryPassword_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void RecoveryPassword_Load(object sender, EventArgs e)
        {
            //idFr();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select Password From Karbar where CodeM=@S and id='" + Convert.ToInt64(idForoshgah) + "'";
            cmd.Parameters.AddWithValue("@S", txtCodeM.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblPass.Text = dr["Password"].ToString();
            }
            else
            {
                MessageBox.Show("اطلاعاتی برای کد ملی وارد شده پیدا نشد");
                txtCodeM.Text = "";
                lblPass.Text = "0";
                txtCodeM.Focus();
            }
            con.Close();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
