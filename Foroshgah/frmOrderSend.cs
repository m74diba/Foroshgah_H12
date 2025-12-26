using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.Data.SqlClient;
namespace Foroshgah
{
    public partial class frmOrderSend : Office2007Form
    {
        public frmOrderSend()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        private void frmOrderSend_Load(object sender, EventArgs e)
        {              
            DataTable dt1 = new DataTable();
            BindingSource bs1 = new BindingSource();

            SqlDataAdapter da1 = new SqlDataAdapter("select NameK from Karbar", con);
            da1.Fill(dt1);
            bs1.DataSource = dt1;
            cmbUser.DataSource = bs1;
            cmbUser.DisplayMember = "NameK";

        }
        string _CodeM;
        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataReader dr;
            cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select CodeM From Karbar where NameK=N'" + cmbUser.Text + "'";
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                _CodeM= dr["CodeM"].ToString();
                dr.Close();
            }
            con.Close();
            dr.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "update tblOrder set OrderState=N'" + txtState.Text + "',CodeM='"+_CodeM+"' where OrderId = " + txtIdCHKP.Text;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            MessageBox.Show("عملیات انجام شد");
        }

        private void frmOrderSend_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
