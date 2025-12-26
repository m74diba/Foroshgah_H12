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
    public partial class frmDaryaft : Office2007Form
    {
        public frmDaryaft(DataTable dataTable, int rowIndex)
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
                SqlCommand sqlcmd = new SqlCommand("select MAX(IdVariz) from VarizBeHesab", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdVariz.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdVariz.Text = b.ToString();
                }
                con.Close();
            }
            catch (Exception)
            {
            }
        }
        string idForoshgah = Convert.ToString(IdClass.idF1);

       
        private void frmDaryaft_Load(object sender, EventArgs e)
        {

   
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskTarikh.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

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

            if (AccessLevel.UPD == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;

            if (AccessLevel.ADD == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //try
            //{

            //if (!(con.State == ConnectionState.Open))
            //{
            //    con.Open();
            //}
            //SqlCommand Count = new SqlCommand("select Count(*) from VarizBeHesab ", con);
            //int c = Convert.ToInt64(Count.ExecuteScalar());
            //if (c >= 20)
            //{
            //    MessageBox.Show("You are using the trial version.Please purchase the original version");
            //    return;
            //}

            if (txtIdMoshtari.Text == string.Empty)
            {
                errorProvider1.SetError(txtIdMoshtari, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (txtMablagh.Text == string.Empty)
            {
                errorProvider1.SetError(txtMablagh, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }


            string Bedehkar;
            string Bestankar;
            Int64 MablaghVariz;
            if (con.State != ConnectionState.Open) { con.Open();};
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری
            MablaghVariz = Convert.ToInt64(txtMablagh.Text.Replace(",", ""));//مبلغ واریزی

            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "insert into VarizBeHesab (IdVariz,NameHesab,IdMoshtari,Mablagh,TarikhVariz,Tozih,CodeM,Date_r,id)values (@IdVariz,@a,@b,@d,@e,@f,@CodeM,@Date_r,@id)";
            cmd.Parameters.AddWithValue("@IdVariz", txtIdVariz.Text);
            cmd.Parameters.AddWithValue("@a", txtNameHesab.Text);
            cmd.Parameters.AddWithValue("@b", txtIdMoshtari.Text);
            cmd.Parameters.AddWithValue("@d", Convert.ToInt64(txtMablagh.Text.Replace(",", "")));
            cmd.Parameters.AddWithValue("@e", mskTarikh.Text);
            cmd.Parameters.AddWithValue("@f", txtTozih.Text);

            cmd.Parameters.AddWithValue("@CodeM", Convert.ToString(AccessLevel.CodeM));
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            string Date_r = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            cmd.Parameters.AddWithValue("@Date_r", Date_r);
            cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            };
            cmd.ExecuteNonQuery();

            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(Bestankar) == 0 && Convert.ToInt64(Bedehkar) == 0)
            {
                string updateBestankar = "update Moshtari set Bestankar ='" + MablaghVariz + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ذخیره شد");
                MaxId();
                txtNameHesab.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
                return;
            }
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BedehkarNew = Int64.Parse(Bedehkar) - MablaghVariz;
                string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBedehkar, con);
                com1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ذخیره شد");
                MaxId();
                txtNameHesab.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
                return;
            }
           if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BestankarNew = MablaghVariz - Int64.Parse(Bedehkar);
                string updateBedehkar = "update Moshtari set Bedehkar ='" + 0 + "',Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBedehkar, con);
                com1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ذخیره شد");
                MaxId();
                txtNameHesab.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
                return;
            }
            //*********محاسبات بستانکاری**************
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
                string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                com1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ذخیره شد");
                MaxId();
                txtNameHesab.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
                return;
            }
     
           if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = MablaghVariz + Int64.Parse(Bestankar);
                string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                com1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات ذخیره شد");
                MaxId();
                txtNameHesab.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
                return;
            }
         
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtIdMoshtari.Text == string.Empty)
                {
                    errorProvider1.SetError(txtIdMoshtari, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (txtMablagh.Text == string.Empty)
                {
                    errorProvider1.SetError(txtMablagh, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "Update VarizBeHesab set NameHesab=N'" + txtNameHesab.Text + "',Mablagh='" + Convert.ToInt64(txtMablagh.Text.Replace(",", "")) + "',TarikhVariz='" + mskTarikh.Text + "',Tozih='" + txtTozih.Text + "',IdMoshtari='" + txtIdMoshtari.Text + "' where IdVariz=" + txtIdVariz.Text;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                dt.Rows[_rowIndex][0] = txtIdVariz.Text;
                dt.Rows[_rowIndex][1] = txtNameHesab.Text;
                dt.Rows[_rowIndex][2] = txtIdMoshtari.Text;
                dt.Rows[_rowIndex][3] = txtNameMoshtari.Text;
                dt.Rows[_rowIndex][4] = Convert.ToInt64(txtMablagh.Text.Replace(",", ""));
                dt.Rows[_rowIndex][5] = mskTarikh.Text;
                dt.Rows[_rowIndex][6] = txtTozih.Text;

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            new frmListDaryaft().ShowDialog();
        }

        private void btnSM_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;
            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from Moshtari where IdMoshtari=@S";
            cmd.Parameters.AddWithValue("@S", txtIdMoshtari.Text);
            if (!(con.State == ConnectionState.Open)){con.Open();}
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtIdMoshtari.Text = dr["IdMoshtari"].ToString();
                txtNameMoshtari.Text = dr["NameMoshtari"].ToString();
                txtMablagh.Text = dr["Bedehkar"].ToString();
            }
            else
            {
                txtIdMoshtari.Text = "";
                txtIdMoshtari.Focus();
                MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
            }
            con.Close();
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void GetMoshtari(string idM, string NameM, string mablagh)
        {
            txtIdMoshtari.Text = idM;
            txtNameMoshtari.Text = NameM;
            txtMablagh.Text = mablagh;
        }
        private void txtIdMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "دریافت";
            frm.ShowDialog();
        }

        private void txtMablagh_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMablagh.Text))
            {
                txtMablagh.Text = string.Format("{0:n0}", Convert.ToInt64(txtMablagh.Text.Replace(",", "")));
                txtMablagh.Select(txtMablagh.TextLength, 0);
            }
        }

        private void txtMablagh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {

        }
    }
}
