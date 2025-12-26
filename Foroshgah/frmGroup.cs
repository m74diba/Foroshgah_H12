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
    public partial class frmGroup : Office2007Form
    {
        public frmGroup()
        {
            InitializeComponent();
        }
        // SqlConnection con2 = new SqlConnection();
        //void Conn()
        //{
        //    StreamReader str = new StreamReader(Application.StartupPath + "\\Connection.txt");
        //    string srvName = str.ReadLine();
        //    str.Close();
        //    con2 = new SqlConnection("" + srvName + "");
        //}

        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();


 
        void Display()
        {
            //con1 c = new con1();
            //c.con3();
            //SqlConnection con = new SqlConnection(c.con3());

            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Grooh";
            adp.Fill(ds, "Grooh");
            dgvGrooh.DataSource = ds;
            dgvGrooh.DataMember = "Grooh";
            dgvGrooh.Columns[0].HeaderText = "کد گروه کالا";
            dgvGrooh.Columns[1].HeaderText = "نام گروه کالا";
            dgvGrooh.Columns[2].HeaderText = "زیر گروه اول";
            dgvGrooh.Columns[3].HeaderText = "آدرس گروه کالا";
            dgvGrooh.Columns[1].Width = 150;
            dgvGrooh.Columns[4].Visible = false;
            dgvGrooh.Columns[5].Visible = false;
            dgvGrooh.Columns[6].Visible = false;
        }
        void MaxId()
        {

            try
            {
                string MaxF;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlcmd = new SqlCommand("select MAX(idGrooh) from Grooh", con);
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


        private void frmGroup_Load(object sender, EventArgs e)
        {
            try
            {
               
                MaxId();
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
                Display();

            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtId.Text == string.Empty)
                {
                    MessageBox.Show("کد وارد نشده است");
                    return;
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "select * From Grooh where idGrooh='" + txtId.Text + "'";
                SqlDataReader drm;
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
                drm = cmd.ExecuteReader();
                if (drm.Read())
                {
                    drm.Close();
                    MessageBox.Show(" این شماره گروه قبلا ثبت شده است ");
                    return;
                }
                drm.Close();
                con.Close();
                //*********************
                if (txtNameGrooh.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameGrooh, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }
                //cmd.Connection = con;
                //cmd.Parameters.Clear();
                //cmd.CommandText = "select * From Grooh where NameGrooh=N'" + txtNameGrooh.Text + "'";
                //SqlDataReader dr;
                //if (con.State != ConnectionState.Open)
                //{
                //    con.Open();
                //}
                //dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    dr.Close();
                //    MessageBox.Show(" این نام گروه قبلا ثبت شده است ");
                //    return;
                //}
                //dr.Close();
                //con.Close();
                //*******************
      
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into Grooh (idGrooh,NameGrooh,NameGrooh1,NameGrooh2,CodeM,Date_r,id)values(@idGrooh,@a,@b,@c,@CodeM,@Date_r,@id)";
                cmd.Parameters.AddWithValue("@idGrooh", txtId.Text);
                cmd.Parameters.AddWithValue("@a", txtNameGrooh.Text);
                cmd.Parameters.AddWithValue("@b", txtGrooh1.Text);
                cmd.Parameters.AddWithValue("@c", txtGrooh2.Text);
                cmd.Parameters.AddWithValue("@CodeM", Convert.ToString(AccessLevel.CodeM));
                System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
                string Date_r = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");
                cmd.Parameters.AddWithValue("@Date_r", Date_r);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(0));

                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                Display();
                MaxId();
                txtNameGrooh.Text = "";
                txtGrooh1.Text = "";
                txtGrooh2.Text = "";

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (dgvGrooh.RowCount == 0)
                    {
                        MessageBox.Show("موردی برای حذف وجود ندارد");
                        return;
                    }
                    if (txtId.Text == string.Empty)
                    {
                        MessageBox.Show("موردی برای حذف انتخاب نشده است");
                        return;
                    }
                    Int64 x = Convert.ToInt64(dgvGrooh.CurrentRow.Cells[0].Value);
                    SqlDataReader drTamir;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select IdGrooh From Kala where IdGrooh='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drTamir = cmd.ExecuteReader();
                    if (drTamir.Read())
                    {
                        MessageBox.Show("این کد گروه در بخش کالا ها استفاده شده است. امکان حذف وجود ندارد");
                        drTamir.Close();
                        return;
                    }
                    drTamir.Close();
                    //*************************
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from Grooh where IdGrooh = @N";
                    cmd.Parameters.AddWithValue("@N", txtId.Text);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    con.Close();
                    Display();
                    MaxId();
                    MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
            }
        }

        private void dgvGrooh_MouseUp(object sender, MouseEventArgs e)
        {
            if (dgvGrooh.RowCount == 0)
            {
                return;
            }
            txtId.Text = dgvGrooh[0, dgvGrooh.CurrentRow.Index].Value.ToString();
            txtNameGrooh.Text = dgvGrooh[1, dgvGrooh.CurrentRow.Index].Value.ToString();
            txtGrooh1.Text = dgvGrooh[2, dgvGrooh.CurrentRow.Index].Value.ToString();
            txtGrooh2.Text = dgvGrooh[3, dgvGrooh.CurrentRow.Index].Value.ToString();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGrooh.RowCount == 0)
                {
                    MessageBox.Show("موردی برای ویرایش وجود ندارد");
                    return;
                }
                if (txtId.Text == string.Empty)
                {
                    MessageBox.Show("موردی برای ویرایش انتخاب نشده است");
                    return;
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "select * From Grooh where idGrooh='" + txtId.Text + "'";
                SqlDataReader drm;
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
                drm = cmd.ExecuteReader();
                if (drm.Read())
                {

                }
                else
                {
                    drm.Close();
                    MessageBox.Show(" این شماره گروه در بانک اطلاعاتی موجود نمی باشد ");
                    return;
                    con.Close();
                }
                drm.Close();
                con.Close();


                if (txtNameGrooh.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameGrooh, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "update Grooh set NameGrooh=N'" + txtNameGrooh.Text + "',NameGrooh1=N'" + txtGrooh1.Text + "',NameGrooh2=N'" + txtGrooh2.Text + "' where idGrooh = " + txtId.Text;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                Display();
                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void buttonX7_Click(object sender, EventArgs e)
        {
            MaxId();
            txtNameGrooh.Text = "";
            txtGrooh1.Text = "";
            txtGrooh2.Text = "";
        }

        private void dgvGrooh_DoubleClick(object sender, EventArgs e)
        {
            if (lblFlag.Text=="1")
            {
                frmKala f = (frmKala)Application.OpenForms["frmKala"];
                f.GetGroupInfo(dgvGrooh.CurrentRow.Cells[0].Value.ToString(),dgvGrooh.CurrentRow.Cells[1].Value.ToString(), dgvGrooh.CurrentRow.Cells[2].Value.ToString(), dgvGrooh.CurrentRow.Cells[3].Value.ToString());
                this.Close();
            }
        }
    }
}
