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
using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using System.IO;
namespace Foroshgah
{
    public partial class frmInfo : Office2007Form
    {
        public frmInfo()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        private void frmInfo_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));

            if (lblCheck.Text == "0")
            {
                cmd.Connection = con;
                cmd.CommandText = "select * from Tanzimat";
                SqlDataReader dr;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtId.Text = dr["id"].ToString();
                    lblid.Text = dr["id"].ToString();
                    txtNameFroshgah.Text = dr["NameFroshgah"].ToString();
                    txtTel.Text = dr["Tel"].ToString();
                    txtMobile.Text = dr["Mobile"].ToString();
                    cmbVahed.Text = dr["Vahed"].ToString();
                    txtTedad.Text = dr["TedadKala"].ToString();
                    txtAddress.Text = dr["Address"].ToString();

                    dr.Close();
                }
                con.Close();
                dr.Close();
            }
            if (lblCheck.Text == "1")
            {
                MaxId();
            }
        }
        void MaxId()
        {
            try
            {
                string MaxF;
                if (con.State != ConnectionState.Open) { con.Open(); };
                SqlCommand sqlcmd = new SqlCommand("select MAX(id) from Tanzimat", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtId.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtId.Text = b.ToString();
                }
                con.Close();
            }
            catch (Exception)
            {
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtId.Text == string.Empty)
                {
                    errorProvider1.SetError(txtId, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (txtId.Text == string.Empty)
                {
                    errorProvider1.SetError(txtId, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (txtNameFroshgah.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameFroshgah, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }
                if (txtTedad.Text == "")
                {
                    txtTedad.Text = "0";
                }

                SqlDataReader dr;
                cmd = new SqlCommand();
                cmd.Parameters.Clear();
                cmd.Connection = con;
                cmd.CommandText = "select id From Tanzimat where id=@S";
                cmd.Parameters.AddWithValue("@S", txtId.Text);
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dr.Close();
                    cmd.Parameters.Clear();
                    cmd.Connection = con;
                    cmd.CommandText = "delete from Tanzimat where Id='" + txtId.Text + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
                dr.Close();
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into Tanzimat(id,NameFroshgah,Tel,Mobile,Vahed,TedadKala,Address)values(@id,@a,@b,@c,@Vahed,@TedadKala,@d)";
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                cmd.Parameters.AddWithValue("@a", txtNameFroshgah.Text);
                cmd.Parameters.AddWithValue("@b", txtTel.Text);
                cmd.Parameters.AddWithValue("@c", txtMobile.Text);
                cmd.Parameters.AddWithValue("@Vahed", cmbVahed.Text);
                cmd.Parameters.AddWithValue("@TedadKala", txtTedad.Text);
                cmd.Parameters.AddWithValue("@d", txtAddress.Text);

                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                btnSave.Enabled = false;
                btnEdit.Enabled = true;
                txtId.Enabled = false;

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
           
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;
            cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select id From Tanzimat where id=@S";
            cmd.Parameters.AddWithValue("@S", txtId.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                dr.Close();
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "update Tanzimat set NameFroshgah=N'" + txtNameFroshgah.Text + "',Tel='" + txtTel.Text + "',Vahed='" + cmbVahed.Text + "',TedadKala='" + txtTedad.Text + "',Mobile='" + txtMobile.Text + "',Address='" + txtAddress.Text + "' where Id= " + txtId.Text;

                if (!(con.State == ConnectionState.Open))  {  con.Open(); }
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ویرایش شد");
            }
            else
            {
                dr.Close();
                MessageBox.Show("این کد شعبه در سیستم وجود ندارد");
                con.Close();
                return;
            }
            dr.Close();
            con.Close();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            int i1 = 0;
            cmd.Parameters.Clear();
            cmd = new SqlCommand("select count(*) from Tanzimat", con);
            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            i1 = (int)cmd.ExecuteScalar();
            con.Close();
            if (i1 > 0)
            {
                if (lblCheck.Text == "1")
                {
                    MessageBox.Show("لطفا نرم افزار را مجدد راه اندازی کنید");
                    Application.Exit();
                }
            }
            else
            {
                MessageBox.Show("لطفا اطلاعات فروشگاه را وارد کرده و ثبت کنید");
                return;

            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }
    }
}
