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
    public partial class frmContact : Office2007Form
    {
        public frmContact()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        void Display()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Contact";
            adp.Fill(ds, "Contact");
            dgvContact.DataSource = ds;
            dgvContact.DataMember = "Contact";
            dgvContact.Columns[0].HeaderText = "کد";
            dgvContact.Columns[1].HeaderText = "نام و نام خانوادگی";
            dgvContact.Columns[2].HeaderText = "نوع مخاطب";
            dgvContact.Columns[3].HeaderText = "تلفن ثابت";
            dgvContact.Columns[4].HeaderText = "تلفن همراه1";
            dgvContact.Columns[5].HeaderText = "تلفن همراه2";
            dgvContact.Columns[6].HeaderText = "تلفن همراه3";
            dgvContact.Columns[7].HeaderText = "آدرس";
            dgvContact.Columns[8].HeaderText = "تصویر";
            dgvContact.Columns[7].Width = 150;
            dgvContact.Columns[1].Width = 130;
            dgvContact.Columns[9].Visible = false;
            dgvContact.Columns[10].Visible = false;
            dgvContact.Columns[11].Visible = false;
        }
        string idForoshgah = Convert.ToString(IdClass.idF1);
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        private void frmContact_Load(object sender, EventArgs e)
        {
            try
            {
                //idFr();
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
                Display();

            }
            catch { }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (pictureBox1.Image == null)
                {
                    pictureBox1.ImageLocation = "image\\k.jpg";
                }
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                byte[] ar = File.ReadAllBytes(pictureBox1.ImageLocation);
                SqlCommand cmd = new SqlCommand("insert into Contact (NameNameKh,Noo,Tel,Mobile,Mobile2,Mobile3,Address,Pic,CodeM,Date_r,id)values(@a,@Noo,@b,@c,@d,@e,@f,@Pic,@CodeM,@Date_r,@id)", con);

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@a", txtName.Text);
                cmd.Parameters.AddWithValue("@Noo", cmbNoo.Text);
                cmd.Parameters.AddWithValue("@b", txtTel.Text);
                cmd.Parameters.AddWithValue("@c", txtMobile.Text);
                cmd.Parameters.AddWithValue("@d", txtMobile2.Text);
                cmd.Parameters.AddWithValue("@e", txtMobile3.Text);
                cmd.Parameters.AddWithValue("@f", txtAddress.Text);
                cmd.Parameters.Add("@Pic", SqlDbType.VarBinary).Value = ar;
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
                Display();
                txtId.Text = "";
                txtName.Text = "";
                txtTel.Text = "";
                txtMobile.Text = "";
                txtMobile2.Text = "";
                txtMobile3.Text = "";
                txtAddress.Text = "";

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void txtFilterName_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Contact where NameNameKh Like '%' + @S +'%'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtFilterName.Text + "%");
            adp.Fill(ds, "Contact");
            dgvContact.DataSource = ds;
            dgvContact.DataMember = "Contact";

            dgvContact.Columns[0].HeaderText = "کد";
            dgvContact.Columns[1].HeaderText = "نام و نام خانوادگی";
            dgvContact.Columns[2].HeaderText = "نوع مخاطب";
            dgvContact.Columns[3].HeaderText = "تلفن ثابت";
            dgvContact.Columns[4].HeaderText = "1تلفن همراه";
            dgvContact.Columns[5].HeaderText = "تلفن همراه2";
            dgvContact.Columns[6].HeaderText = "تلفن همراه3";
            dgvContact.Columns[7].HeaderText = "آدرس";
            dgvContact.Columns[8].HeaderText = "تصویر";
            dgvContact.Columns[7].Width = 150;
            dgvContact.Columns[1].Width = 130;
            dgvContact.Columns[9].Visible = false;
            dgvContact.Columns[10].Visible = false;
            dgvContact.Columns[11].Visible = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvContact.RowCount == 0)
                {
                    MessageBox.Show("موردی برای حذف وجود ندارد");
                    return;
                }
                Int64 x = Convert.ToInt64(dgvContact.CurrentRow.Cells[0].Value);
                cmd.Parameters.Clear();
                cmd.Connection = con;
                cmd.CommandText = "delete from Contact where Idc=@N";
                cmd.Parameters.AddWithValue("@N", x);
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvContact.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            MemoryStream ms = new MemoryStream();
            try
            {
                pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
            }
            catch (Exception)
            {

            }
            byte[] ar = ms.GetBuffer();
            ms.Close();

            if (pictureBox1.Image == null)
            {
                // MessageBox.Show("لطفا تصویری انتخاب کنید");
                pictureBox1.ImageLocation = "image\\k.jpg";
                //       return;
            }

            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "update Contact set NameNamekh=N'" + txtName.Text + "',Noo=N'" + cmbNoo.Text + "',Tel='" + txtTel.Text + "',Mobile='" + txtMobile.Text + "',Mobile2='" + txtMobile2.Text + "',Mobile3='" + txtMobile3.Text + "',Address='" + txtAddress.Text + "',Pic=@Pic where Idc= " + txtId.Text;
            cmd.Parameters.AddWithValue("@Pic", ar);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("اطلاعات ویرایش شد");
            Display();
        }

        private void dgvContact_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                txtId.Text = dgvContact[0, dgvContact.CurrentRow.Index].Value.ToString();
                txtName.Text = dgvContact[1, dgvContact.CurrentRow.Index].Value.ToString();
                cmbNoo.Text = dgvContact[2, dgvContact.CurrentRow.Index].Value.ToString();
                txtTel.Text = dgvContact[3, dgvContact.CurrentRow.Index].Value.ToString();
                txtMobile.Text = dgvContact[4, dgvContact.CurrentRow.Index].Value.ToString();
                txtMobile2.Text = dgvContact[5, dgvContact.CurrentRow.Index].Value.ToString();
                txtMobile3.Text = dgvContact[6, dgvContact.CurrentRow.Index].Value.ToString();
                txtAddress.Text = dgvContact[7, dgvContact.CurrentRow.Index].Value.ToString();
                con.Close();
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd = new SqlCommand("select pic from Contact where idc=@q", con);
                cmd.Parameters.Add("@q", SqlDbType.Int).Value = (int)dgvContact.CurrentRow.Cells[0].Value;
                byte[] ar = (byte[])cmd.ExecuteScalar();
                MemoryStream ms = new MemoryStream(ar);
                pictureBox1.Image = Image.FromStream(ms);
                con.Close();
            }
            catch (Exception)
            {

            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Contact where Noo Like '%' + @S +'%'";
            adp.SelectCommand.Parameters.AddWithValue("@S", textBoxX1.Text + "%");
            adp.Fill(ds, "Contact");
            dgvContact.DataSource = ds;
            dgvContact.DataMember = "Contact";

            dgvContact.Columns[0].HeaderText = "کد";
            dgvContact.Columns[1].HeaderText = "نام و نام خانوادگی";
            dgvContact.Columns[2].HeaderText = "نوع مخاطب";
            dgvContact.Columns[3].HeaderText = "تلفن ثابت";
            dgvContact.Columns[4].HeaderText = "1تلفن همراه";
            dgvContact.Columns[5].HeaderText = "تلفن همراه2";
            dgvContact.Columns[6].HeaderText = "تلفن همراه3";
            dgvContact.Columns[7].HeaderText = "آدرس";
            dgvContact.Columns[8].HeaderText = "تصویر";
            dgvContact.Columns[7].Width = 150;
            dgvContact.Columns[1].Width = 130;
            dgvContact.Columns[9].Visible = false;
            dgvContact.Columns[10].Visible = false;
            dgvContact.Columns[11].Visible = false;
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog op = new OpenFileDialog();
                op.Filter = "ALL Pictures (*.*) | *.jpg;*.bmp;*.png;*.gif;*.ico";
                op.ShowDialog();
                pictureBox1.ImageLocation = op.FileName;
            }
            catch (Exception)
            {

            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Convert.ToString(AccessLevel.CodeM));
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
 
        }

        private void groupPanel4_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel3_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel2_Click(object sender, EventArgs e)
        {

        }
    }
}
