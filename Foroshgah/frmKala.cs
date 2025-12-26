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
    public partial class frmKala : Office2007Form
    {
        public frmKala(DataTable dataTable, int rowIndex)
        {
            InitializeComponent();
            dt = dataTable;
            _rowIndex = rowIndex;
        }

        int _rowIndex;

        DataTable dt = new DataTable();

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
                SqlCommand sqlcmd = new SqlCommand("select MAX(IdKala) from Kala", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdKala.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdKala.Text = b.ToString();
                }
                con.Close();
            }
            catch (Exception)
            {
            }
        }
        string idForoshgah = Convert.ToString(IdClass.idF1);
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open))  { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        public void GetGroupInfo(string idGrooh, string Grooh, string Grooh1, string Grooh2)
        {
            lblIdGrooh.Text = idGrooh;
            cmbGrooh.Text = Grooh;
            txtGrooh1.Text = Grooh1;
            txtGrooh2.Text = Grooh2;
        }

        public void GetKalaInfo(string Id, string idGrooh, string NameGrooh, string NameGrooh1, string NameGrooh2, string name, string Vahed, string Barcode)
        {
            txtIdKala.Text = Id;
            lblIdGrooh.Text = idGrooh;
            cmbGrooh.Text = NameGrooh;
            txtGrooh1.Text = NameGrooh1;
            txtGrooh2.Text = NameGrooh2;
            txtNameKala.Text = name;
            txtVahed.Text = Vahed;
            txtBarCode.Text = Barcode;
        }

        private void frmKala_Load(object sender, EventArgs e)
        {
            //idFr();
            try
            {
           
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));

                //DataTable dt1 = new DataTable();
                //BindingSource bs1 = new BindingSource();
                //if (lblFlag.Text == "0")
                //{
                //    SqlDataAdapter da1 = new SqlDataAdapter("select NameGrooh from Grooh", con);
                //    da1.Fill(dt1);
                //    bs1.DataSource = dt1;
                //    cmbGrooh.DataSource = bs1;
                //    cmbGrooh.DisplayMember = "NameGrooh";
                //}
            }
            catch { }

            //****************************

            if (lblFlag.Text == "0")
            {
                MaxId();
                btnSave.Enabled = true;
                btnEdit.Enabled = false;
            }
            else
            {
                //txtTedad.Enabled = false;
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
            }

            if (AccessLevel.UPK == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;

            if (AccessLevel.ADK == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNameKala.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameKala, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (cmbGrooh.Text == string.Empty)
                {
                    errorProvider1.SetError(cmbGrooh, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                //if (txtGeymatFroosh.Text == string.Empty)
                //{
                //    errorProvider1.SetError(txtGeymatFroosh, "نمی تواند خالی باشد");
                //    return;
                //}
                //else
                //{
                //    errorProvider1.Clear();
                //}

                //if (txtGeymatKharid.Text == string.Empty)
                //{
                //    errorProvider1.SetError(txtGeymatKharid, "نمی تواند خالی باشد");
                //    return;
                //}
                //else
                //{
                //    errorProvider1.Clear();
                //}

                if (txtTedad.Text == string.Empty)
                {
                    errorProvider1.SetError(txtTedad, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }
                if (txtIdKala.Text != "")
                {
                    SqlDataReader dr;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idKala From Kala where idKala=@S and id='" + IdClass.idF1 + "'";
                    cmd.Parameters.AddWithValue("@S", txtIdKala.Text);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        dr.Close();
                        MessageBox.Show("این کد کالا قبلا استفاده شده است");
                        return;
                    }
                    con.Close();
                    dr.Close();
                }
                if (txtBarCode.Text != "")
                {
                    SqlDataReader dr;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select BarCode From Kala where BarCode=@S and id='" + IdClass.idF1 + "'";
                    cmd.Parameters.AddWithValue("@S", txtBarCode.Text);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        dr.Close();
                        MessageBox.Show("این بارکد قبلا استفاده شده است");
                        return;
                    }
                    con.Close();
                    dr.Close();
                }
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into Kala(IdKala,idGrooh,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,CodeM,Date_r,id)values(@IdKala,@a,@b,@c,@d,@e,@f,@Vrod,@Khroj,@MojodiKol,@br,@CodeM,@Date_r,@id)";
                cmd.Parameters.AddWithValue("@IdKala", txtIdKala.Text);
                cmd.Parameters.AddWithValue("@a", lblIdGrooh.Text);
                cmd.Parameters.AddWithValue("@b", txtNameKala.Text);
                cmd.Parameters.AddWithValue("@c", Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@d", Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@e", txtVahed.Text);
                cmd.Parameters.AddWithValue("@f", txtTedad.Text);
                cmd.Parameters.AddWithValue("@Vrod", 0);
                cmd.Parameters.AddWithValue("@Khroj", 0);
                cmd.Parameters.AddWithValue("@MojodiKol", txtTedad.Text);
                cmd.Parameters.AddWithValue("@br", txtBarCode.Text);
                cmd.Parameters.AddWithValue("@CodeM", Convert.ToString(AccessLevel.CodeM));
                System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
                string Date_r = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");
                cmd.Parameters.AddWithValue("@Date_r", Date_r);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                txtNameKala.Text = "";
                txtNameKala.Text = "";
                txtGeymatKharid.Text = "0";
                txtGeymatFroosh.Text = "0";
                txtTedad.Text = "0";
                txtVahed.Text = "";
                txtBarCode.Text = "";
                MaxId();
                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            new frmListKala().ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNameKala.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameKala, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (cmbGrooh.Text == string.Empty)
                {
                    errorProvider1.SetError(cmbGrooh, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                //if (txtGeymatFroosh.Text == string.Empty)
                //{
                //    errorProvider1.SetError(txtGeymatFroosh, "نمی تواند خالی باشد");
                //    return;
                //}
                //else
                //{
                //    errorProvider1.Clear();
                //}

                //if (txtGeymatKharid.Text == string.Empty)
                //{
                //    errorProvider1.SetError(txtGeymatKharid, "نمی تواند خالی باشد");
                //    return;
                //}
                //else
                //{
                //    errorProvider1.Clear();
                //}

                if (txtTedad.Text == string.Empty)
                {
                    errorProvider1.SetError(txtTedad, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "update Kala set idGrooh='" + lblIdGrooh.Text + "',NameKala=N'" + txtNameKala.Text + "',GeymatKharid='" + Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")) + "',GeymatFroosh='" + Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")) + "',Tedad='" + txtTedad.Text + "',Vahed=N'" + txtVahed.Text + "',BarCode='" + txtBarCode.Text + "' where IdKala = " + txtIdKala.Text;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                //***********
                SqlCommand cmdMAval = new SqlCommand("select Tedad from Kala where idKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
                SqlCommand cmdVrod = new SqlCommand("select Vrod from Kala where idKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
                SqlCommand cmdKhroj = new SqlCommand("select Khroj from Kala where idKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);

                string MAval = Convert.ToString(cmdMAval.ExecuteScalar());//موجودی اولیه
                string Vrod = Convert.ToString(cmdVrod.ExecuteScalar());//ورودی فعلی در انبار
                string Khroj = Convert.ToString(cmdKhroj.ExecuteScalar());//خروجی فعلی در انبار

                Int64 MojodiNew = (Int64.Parse(MAval) + Int64.Parse(Vrod)) - Int64.Parse(Khroj);//موجودی جدید

                string updatequery = "update Kala set MojodiKol ='" + MojodiNew + "' where idKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
                SqlCommand com = new SqlCommand(updatequery, con);
                com.ExecuteNonQuery();
                con.Close();
                //***********
                con.Close();
                dt.Rows[_rowIndex][0] = txtIdKala.Text;
                dt.Rows[_rowIndex][1] = cmbGrooh.Text;
                dt.Rows[_rowIndex][2] = txtGrooh1.Text;
                dt.Rows[_rowIndex][3] = txtGrooh2.Text;
                dt.Rows[_rowIndex][4] = txtNameKala.Text;
                dt.Rows[_rowIndex][5] = Convert.ToInt64(txtGeymatKharid.Text.Replace(",", ""));
                dt.Rows[_rowIndex][6] = Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", ""));
                dt.Rows[_rowIndex][7] = txtVahed.Text;
                dt.Rows[_rowIndex][8] = txtTedad.Text;
                dt.Rows[_rowIndex][11] = MojodiNew;
                dt.Rows[_rowIndex][12] = txtBarCode.Text;
                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            new frmKambood().ShowDialog();
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonX4_Click(object sender, EventArgs e)
        {
            frmGroup frm = new frmGroup();
            frm.lblFlag.Text = "1";
            frm.ShowDialog();
        }

        private void cmbGrooh_SelectedIndexChanged(object sender, EventArgs e)
        {
            //SqlDataReader dr;

            //cmd = new SqlCommand();
            //cmd.Parameters.Clear();
            //cmd.Connection = con;
            //cmd.CommandText = "select * From Grooh where NameGrooh=N'" + txtIdGrooh.Text + "'";
            //if (!(con.State == ConnectionState.Open))
            //{
            //    con.Open();
            //}
            //dr = cmd.ExecuteReader();

            //if (dr.Read())
            //{
            //    txtIdGrooh.Text = dr["idGrooh"].ToString();
            //    txtGrooh1.Text = dr["NameGrooh1"].ToString();
            //    txtGrooh2.Text = dr["NameGrooh2"].ToString();
            //    dr.Close();
            //}
            //else
            //{
            //}
            //con.Close();
            //dr.Close();
        }

        private void txtGeymatKharid_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(txtGeymatKharid.Text))
            //{
            //    txtGeymatKharid.Text = string.Format("{0:n0}", Convert.ToInt64(txtGeymatKharid.Text.Replace(",0", "")));
            //    txtGeymatKharid.Select(txtGeymatKharid.TextLength, 0);
            //}
        }

        private void txtGeymatFroosh_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeymatFroosh.Text))
            {
                txtGeymatFroosh.Text = string.Format("{0:n0}", Convert.ToInt64(txtGeymatFroosh.Text.Replace(",0", "")));
                txtGeymatFroosh.Select(txtGeymatFroosh.TextLength, 0);
            }
        }

        private void txtGeymatKharid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtGeymatFroosh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void buttonX5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtIdKala_DoubleClick(object sender, EventArgs e)
        {
            frmListKala frm = new frmListKala();
            frm.ShowDialog();
        }

        private void buttonX6_Click(object sender, EventArgs e)
        {
   
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
