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
    public partial class frmOrder : Office2007Form
    {
        public frmOrder()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        void MaxId()
        {

            try
            {
                string MaxF;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlcmd = new SqlCommand("select MAX(OrderId) from tblOrder", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdCHKP.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdCHKP.Text = b.ToString();
                }
                con.Close();
            }
            catch (Exception)
            {
            }
        }
        private void frmOrder_Load(object sender, EventArgs e)
        {
            if (lblFlag.Text == "0")
            {
                MaxId();
                btnSave.Enabled = true;
                btnEdit.Enabled = false;
            }
            else
            {
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
            }
        }
        public void GetKalaInfo(string Id, string name)
        {
            txtNameKala.Text = name;
            txtIdKala.Text = Id;
            txtTedad.Text = "1";
        }
        private void txtIdKala_DoubleClick(object sender, EventArgs e)
        {
            frmListKala frm = new frmListKala();
            frm.label1.Text = "سفارش";
            frm.ShowDialog();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            MaxId();
            txtIdKala.Text = txtNameKala.Text = txtColor.Text = "";
            txtTedad.Text = "1";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "update tblOrder set IdKala='" + txtIdKala.Text + "',Tedad='" + txtTedad.Text + "',Color=N'" + txtColor.Text + "' where OrderId = " + txtIdCHKP.Text;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            MessageBox.Show("عملیات انجام شد");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "insert into tblOrder(OrderId,IdKala,Tedad,Color,CodeM,OrderState)values(@OrderId,@IdKala,@Tedad,@Color,@CodeM,@OrderState)";
            cmd.Parameters.AddWithValue("@OrderId", txtIdCHKP.Text);
            cmd.Parameters.AddWithValue("@IdKala", txtIdKala.Text);
            cmd.Parameters.AddWithValue("@Tedad", txtTedad.Text);
            cmd.Parameters.AddWithValue("@Color", txtColor.Text);
            cmd.Parameters.AddWithValue("@CodeM",AccessLevel.CodeM );
            cmd.Parameters.AddWithValue("@OrderState", "در انتظار عملیات");
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("عملیات انجام شد");
        }

        private void frmOrder_FormClosed(object sender, FormClosedEventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
