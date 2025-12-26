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
    public partial class frmCHKP : Office2007Form
    {
        public frmCHKP(DataTable dataTable, int rowIndex)
        {
            InitializeComponent();
            dt = dataTable;
            _rowindex = rowIndex;
        }
        int _rowindex;

        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        void MaxId()
        {

            try
            {
                string MaxF;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlcmd = new SqlCommand("select MAX(IdCHKP) from CHKP", con);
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
        string idForoshgah = Convert.ToString(IdClass.idF1);

   
        private void frmCHKP_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));

            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskSarResid.Text = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskTarikh.Text = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");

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

            if (AccessLevel.UPCHKP == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;

            if (AccessLevel.ADCHKP == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        public void GetMoshtari(string idM, string NameM, string Mablagh)
        {
            txtIdMoshtari.Text = idM;
            txtNameMoshtari.Text = NameM;
            txtMablagh.Text = Mablagh;
        }

        private void txtNameMoshtari_MouseClick(object sender, MouseEventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "چک پرداختی";
            frm.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbVaziyat.Text == string.Empty)
            {
                errorProvider1.SetError(cmbVaziyat, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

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

            if (mskSarResid.Text == string.Empty)
            {
                errorProvider1.SetError(mskSarResid, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            con.Close();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "insert into CHKP (IdCHKP,ShSanad,NameBank,Mablagh,Tarikh,SarResid,idMoshtari,Vaziyat,Tozih,CodeM,Date_r,id)values(@IdCHKP,@d,@e,@f,@g,@h,@i,@k,@l,@CodeM,@Date_r,@id)";
            cmd.Parameters.AddWithValue("@IdCHKP", txtIdCHKP.Text);
            cmd.Parameters.AddWithValue("@d", txtShomareSanad.Text);
            cmd.Parameters.AddWithValue("@e", cmbBank.Text);
            cmd.Parameters.AddWithValue("@f", Convert.ToInt64(txtMablagh.Text.Replace(",", "")));
            cmd.Parameters.AddWithValue("@g", mskTarikh.Text);
            cmd.Parameters.AddWithValue("@h", mskSarResid.Text);
            cmd.Parameters.AddWithValue("@i", txtIdMoshtari.Text);
            cmd.Parameters.AddWithValue("@k", cmbVaziyat.Text);
            cmd.Parameters.AddWithValue("@l", txtTozih.Text);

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
            MessageBox.Show("چک با موفقیت ثبت شد");

            btnSave.Enabled = false;

            Int64 MablaghVariz = Convert.ToInt64(txtMablagh.Text.Replace(",", ""));//مبلغ واریزی
            //***************************************
            if (lblState.Text == "1")
            {
                if (!(con.State == ConnectionState.Open)) {con.Open();}
                string Mandeh;
                string Paid;

                SqlCommand cmdMandeh = new SqlCommand("select Mandeh from FactorKharid where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
                SqlCommand cmdPaid = new SqlCommand("select Paid from FactorKharid where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
                Mandeh = Convert.ToString(cmdMandeh.ExecuteScalar());//مانده
                Paid = Convert.ToString(cmdPaid.ExecuteScalar());//پرداختی
                Int64 MandehNew = Int64.Parse(Mandeh) - MablaghVariz;
                Int64 PaidNew = Int64.Parse(Paid) + MablaghVariz;
                string updateFactor = "update FactorKharid set Mandeh ='" + MandehNew + "', Paid ='" + PaidNew + "' where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'";
                SqlCommand comF = new SqlCommand(updateFactor, con);
                comF.ExecuteNonQuery();
                //*******************************
                frmKharid moshtari = (frmKharid)Application.OpenForms["frmKharid"];
                moshtari.GetMandeh(Convert.ToString(PaidNew), Convert.ToString(MandehNew));
            }

            if (lblState.Text == "2")
            {
                if (!(con.State == ConnectionState.Open)) { con.Open(); }
                string Mandeh;
                string Paid;

                SqlCommand cmdMandeh = new SqlCommand("select Mandeh from FactorKharid where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
                SqlCommand cmdPaid = new SqlCommand("select Paid from FactorKharid where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
                Mandeh = Convert.ToString(cmdMandeh.ExecuteScalar());//مانده
                Paid = Convert.ToString(cmdPaid.ExecuteScalar());//پرداختی
                Int64 MandehNew = Int64.Parse(Mandeh) - MablaghVariz;
                Int64 PaidNew = Int64.Parse(Paid) + MablaghVariz;
                string updateFactor = "update FactorKharid set Mandeh ='" + MandehNew + "', Paid ='" + PaidNew + "' where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'";
                SqlCommand comF = new SqlCommand(updateFactor, con);
                comF.ExecuteNonQuery();      
                //*******************************
                frmKharidEdit1 moshtari = (frmKharidEdit1)Application.OpenForms["frmKharidEdit1"];
                moshtari.GetMandeh(Convert.ToString(PaidNew), Convert.ToString(MandehNew));
            }
            string Bedehkar;
            string Bestankar;

            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری
           //*********محاسبات بستانکاری**************
            if (Convert.ToInt64(Bestankar) == 0 && Convert.ToInt64(Bedehkar) == 0)
            {
                string updateBestankar = "update Moshtari set Bedehkar ='" + MablaghVariz + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                //MessageBox.Show("0اطلاعات ذخیره شد");
                return;
            }
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = Int64.Parse(Bestankar) - MablaghVariz;
                string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                 return;
            }
            if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BedehkarNew = MablaghVariz - Int64.Parse(Bestankar);
                string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "',Bestankar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBedehkar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                 return;
            }
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar) || Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BedehkarNew = Int64.Parse(Bedehkar) + MablaghVariz;
                string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBedehkar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                 return;
            }
      
        }

        private void btnEdit_Click(object sender, EventArgs e)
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

            if (mskSarResid.Text == string.Empty)
            {
                errorProvider1.SetError(mskSarResid, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "Update CHKP set ShSanad='" + txtShomareSanad.Text + "',NameBank=N'" + cmbBank.Text + "',Mablagh='" + Convert.ToInt64(txtMablagh.Text.Replace(",", "")) + "',Tarikh='" + mskTarikh.Text + "',SarResid='" + mskSarResid.Text + "',idMoshtari='" + txtIdMoshtari.Text + "',Vaziyat=N'" + cmbVaziyat.Text + "',Tozih='" + txtTozih.Text + "' where IdCHKP=" + txtIdCHKP.Text;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("اطلاعات با موفقیت ثبت شد");

            dt.Rows[_rowindex][1] = txtShomareSanad.Text;
            dt.Rows[_rowindex][2] = cmbBank.Text;
            dt.Rows[_rowindex][3] = Convert.ToInt64(txtMablagh.Text.Replace(",", ""));
            dt.Rows[_rowindex][4] = mskTarikh.Text;
            dt.Rows[_rowindex][5] = mskSarResid.Text;
            dt.Rows[_rowindex][6] = txtIdMoshtari.Text;
            dt.Rows[_rowindex][7] = txtNameMoshtari.Text;
            dt.Rows[_rowindex][8] = cmbVaziyat.Text;
            dt.Rows[_rowindex][9] = txtTozih.Text;


            cmbBank.Text = "";
            txtMablagh.Text = "";
            txtIdMoshtari.Text = "";
            txtNameMoshtari.Text = "";
            txtTozih.Text = "";
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            new frmListCHKP().ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNameMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "چک پرداختی";
            frm.ShowDialog();
        }

    

        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void txtIdMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "چک پرداختی";
            frm.ShowDialog();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            MaxId();
            txtShomareSanad.Text = txtNameMoshtari.Text = txtIdMoshtari.Text = txtMablagh.Text = txtTozih.Text = "";
        }



        private void buttonX1_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * From Moshtari where IdMoshtari=@S";
            cmd.Parameters.AddWithValue("@S", txtIdMoshtari.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtIdMoshtari.Text = dr["IdMoshtari"].ToString();
                txtNameMoshtari.Text = dr["NameMoshtari"].ToString();

            }
            else
            {
                MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
                txtIdMoshtari.Text = "";
                txtIdMoshtari.Focus();
            }
            con.Close();
        }
    }
}
