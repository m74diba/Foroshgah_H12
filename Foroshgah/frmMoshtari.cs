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
    public partial class frmMoshtari : Office2007Form
    {
        public frmMoshtari()
        {
            InitializeComponent();
        }
        public frmMoshtari(DataTable dataTable, int rowIndex)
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
                SqlCommand sqlcmd = new SqlCommand("select MAX(idMoshtari) from Moshtari", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdMoshtari.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtIdMoshtari.Text = b.ToString();
                }
                con.Close();
            }
            catch (Exception)
            {
            }
        }
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmMoshtari_Load(object sender, EventArgs e)
        {
            try
            {
                //idFr();
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));

            }
            catch { }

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

            if (AccessLevel.UPM == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;

            if (AccessLevel.ADM == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //try
            //{
            if (txtNameMoshtari.Text == string.Empty)
            {
                errorProvider1.SetError(txtNameMoshtari, "نمی تواند خالی باشد");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (txtBedehkar.Text == "")
            {
                txtBedehkar.Text = "0";
            }
            if (txtBestankar.Text == "")
            {
                txtBestankar.Text = "0";
            }
            if (Convert.ToInt64(txtBestankar.Text.Replace(",", "")) > 0 && Convert.ToInt64(txtBestankar.Text.Replace(",", "")) > 0)
            {
                MessageBox.Show("مشتری نمی تواند همزمان هم بدهکار باشد هم بستانکار");
                return;
            }
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "insert into Moshtari (idMoshtari,NameMoshtari,NooMoshtari,Tel,Mobile,Bedehkar,Bestankar,CodeM,Date_r,id)values (@idMoshtari,@a,@b,@c,@d,@e,@f,@CodeM,@Date_r,@id)";
            cmd.Parameters.AddWithValue("@idMoshtari", txtIdMoshtari.Text);
            cmd.Parameters.AddWithValue("@a", txtNameMoshtari.Text);
            cmd.Parameters.AddWithValue("@b", txtNooMoshtari.Text);
            cmd.Parameters.AddWithValue("@c", txtTel.Text);
            cmd.Parameters.AddWithValue("@d", txtMobile.Text);
            cmd.Parameters.AddWithValue("@e", Convert.ToInt64(txtBedehkar.Text.Replace(",", "")));
            cmd.Parameters.AddWithValue("@f", Convert.ToInt64(txtBestankar.Text.Replace(",", "")));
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
            txtBedehkar.Text = "";
            txtNameMoshtari.Text = "";
            txtNooMoshtari.Text = "";
            txtTel.Text = "";
            txtMobile.Text = "";
            txtBestankar.Text = "";
            MaxId();
            MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //}

        }

        private void btnList_Click(object sender, EventArgs e)
        {
            new frmListMoshtari().ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtNameMoshtari.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNameMoshtari, "نمی تواند خالی باشد");
                    return;
                }
                else
                {
                    errorProvider1.Clear();
                }

                if (txtBedehkar.Text == "")
                {
                    txtBedehkar.Text = "0";
                }
                if (txtBestankar.Text == "")
                {
                    txtBestankar.Text = "0";
                }

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "Update Moshtari set NameMoshtari=N'" + txtNameMoshtari.Text + "',NooMoshtari=N'" + txtNooMoshtari.Text + "',Tel='" + txtTel.Text + "',Mobile='" + txtMobile.Text + "',Bedehkar='" + Convert.ToInt64(txtBedehkar.Text.Replace(",", "")) + "',Bestankar='" + Convert.ToInt64(txtBestankar.Text.Replace(",", "")) + "' where IdMoshtari=" + lblId.Text;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();

                dt.Rows[_rowIndex][0] = txtIdMoshtari.Text;
                dt.Rows[_rowIndex][1] = txtNameMoshtari.Text;
                dt.Rows[_rowIndex][2] = txtNooMoshtari.Text;
                dt.Rows[_rowIndex][3] = txtTel.Text;
                dt.Rows[_rowIndex][4] = txtMobile.Text;
                dt.Rows[_rowIndex][5] = Convert.ToInt64(txtBedehkar.Text.Replace(",", ""));
                dt.Rows[_rowIndex][6] = Convert.ToInt64(txtBestankar.Text.Replace(",", ""));

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptMoshtari.mrt");
                Report.Compile();
                Report.ShowWithRibbonGUI();
            }
            catch { }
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

        private void txtIdMoshtari_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtBedehkar_TextChanged(object sender, EventArgs e)
        {
            if (txtBedehkar.Text == "")
            {
                txtBedehkar.Text = "0";
                return;
            }
            if (Convert.ToInt64(txtBedehkar.Text.Replace(",", "")) < 0)
            {
                Int64 Mandeh = Convert.ToInt64(txtBedehkar.Text.Replace(",", ""));
                txtBedehkar.Text = Convert.ToString(Mandeh.ToString("###,###,###,###"));
            }
            else
            {
                if (!string.IsNullOrEmpty(txtBedehkar.Text))
                {
                    txtBedehkar.Text = string.Format("{0:n0}", Convert.ToInt64(txtBedehkar.Text.Replace(",", "")));
                    txtBedehkar.Select(txtBedehkar.TextLength, 0);
                }
            }

        }

        private void txtBestankar_TextChanged(object sender, EventArgs e)
        {
            if (txtBestankar.Text == "")
            {
                txtBestankar.Text = "0";
                return;
            }
            if (Convert.ToInt64(txtBestankar.Text.Replace(",", "")) < 0)
            {
                Int64 Mandeh = Convert.ToInt64(txtBestankar.Text.Replace(",", ""));
                txtBestankar.Text = Convert.ToString(Mandeh.ToString("###,###,###,###"));
            }
            else
            {
                if (!string.IsNullOrEmpty(txtBestankar.Text))
                {
                    txtBestankar.Text = string.Format("{0:n0}", Convert.ToInt64(txtBestankar.Text.Replace(",", "")));
                    txtBestankar.Select(txtBestankar.TextLength, 0);
                }
            }


        }

        private void txtBedehkar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtBestankar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }
    }
}
