using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using System.IO;
using DevComponents.DotNetBar;
using Tulpep.NotificationWindow;
namespace Foroshgah
{
    public partial class frmListDaryaft : Office2007Form
    {
        public frmListDaryaft()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        void Display()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IdVariz,NameHesab,VarizBeHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhVariz,Tozih from VarizBeHesab,Moshtari where VarizBeHesab.IdMoshtari=Moshtari.IdMoshtari and TarikhVariz between '" + mskSarResid1.Text + "' And '" + mskSarResid2.Text + "' and VarizBeHesab.id=Moshtari.id and VarizBeHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "VarizBeHesab");
            dgvVariz.DataSource = ds.Tables["VarizBeHesab"].DefaultView;
            con.Close();
            dgvVariz.Columns[0].HeaderText = "ردیف";
            dgvVariz.Columns[1].HeaderText = "نام حساب";
            dgvVariz.Columns[2].HeaderText = "کد مشتری";
            dgvVariz.Columns[3].HeaderText = "نام مشتری";
            dgvVariz.Columns[4].HeaderText = "مبلغ واریزی";
            dgvVariz.Columns[5].HeaderText = "تاریخ واریز";
            dgvVariz.Columns[6].HeaderText = "توضیحات";
            dgvVariz.Columns[6].Width = 350;
            dgvVariz.Columns[3].Width = 200;
            dgvVariz.Columns[1].Width = 200;

        }
        void DisplayAll()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IdVariz,NameHesab,VarizBeHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhVariz,Tozih from VarizBeHesab,Moshtari where VarizBeHesab.IdMoshtari=Moshtari.IdMoshtari and VarizBeHesab.id=Moshtari.id and VarizBeHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "VarizBeHesab");
            dgvVariz.DataSource = ds.Tables["VarizBeHesab"].DefaultView;
            con.Close();
            dgvVariz.Columns[0].HeaderText = "ردیف";
            dgvVariz.Columns[1].HeaderText = "نام حساب";
            dgvVariz.Columns[2].HeaderText = "کد مشتری";
            dgvVariz.Columns[3].HeaderText = "نام مشتری";
            dgvVariz.Columns[4].HeaderText = "مبلغ واریزی";
            dgvVariz.Columns[5].HeaderText = "تاریخ واریز";
            dgvVariz.Columns[6].HeaderText = "توضیحات";
            dgvVariz.Columns[6].Width = 350;
            dgvVariz.Columns[3].Width = 200;
            dgvVariz.Columns[1].Width = 200;
        }

        public void DisplayName()
        {
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameMoshtari from VarizBeHesab,Moshtari where VarizBeHesab.idMoshtari=Moshtari.idMoshtari and VarizBeHesab.id=Moshtari.id and VarizBeHesab.id='" + Convert.ToInt64(idForoshgah) + "' order by NameMoshtari asc", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    coll.Add(dt.Rows[i]["NameMoshtari"].ToString());
                }
            }
            else
            {
                //MessageBox.Show("No results found");
            }
            txtNameMoshtari.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtNameMoshtari.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNameMoshtari.AutoCompleteCustomSource = coll;
        }
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmListDaryaft_Load(object sender, EventArgs e)
        {
            //idFr();
            DisplayName();
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskSarResid1.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskSarResid2.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

            SqlDataAdapter da = new SqlDataAdapter("select IdVariz,NameHesab,VarizBeHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhVariz,Tozih from VarizBeHesab,Moshtari where VarizBeHesab.IdMoshtari=Moshtari.IdMoshtari and VarizBeHesab.id=Moshtari.id and VarizBeHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            da.Fill(dt);
            bs.DataSource = dt;
            dgvVariz.DataSource = bs;

            dgvVariz.Columns[0].HeaderText = "ردیف";
            dgvVariz.Columns[1].HeaderText = "نام حساب";
            dgvVariz.Columns[2].HeaderText = "کد مشتری";
            dgvVariz.Columns[3].HeaderText = "نام مشتری";
            dgvVariz.Columns[4].HeaderText = "مبلغ واریزی";
            dgvVariz.Columns[5].HeaderText = "تاریخ واریز";
            dgvVariz.Columns[6].HeaderText = "توضیحات";
            dgvVariz.Columns[6].Width = 350;
            dgvVariz.Columns[3].Width = 200;
            dgvVariz.Columns[1].Width = 200;
            //****************************
            if (AccessLevel.DLD == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPD == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;
            //****************************
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            Display();
        }

        private void mskSarResid1_TextChanged(object sender, EventArgs e)
        {
            Display();
        }

        private void mskSarResid2_TextChanged(object sender, EventArgs e)
        {
            Display();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (dgvVariz.RowCount == 0)
                    {
                        MessageBox.Show("موردی برای حذف وجود ندارد");
                        return;
                    }
                    Int64 x = Convert.ToInt64(dgvVariz.CurrentRow.Cells[0].Value);
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from VarizBeHesab Where IdVariz=@N";
                    cmd.Parameters.AddWithValue("@N", x);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    con.Close();
                    DisplayAll();
                    MessageBox.Show("حذف انجام انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvVariz.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            frmDaryaft frm = new frmDaryaft(dt, bs.Position);
            frm.txtIdVariz.Text = dgvVariz[0, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvVariz[0, dgvVariz.CurrentRow.Index].Value.ToString();

            frm.txtNameHesab.Text = dgvVariz[1, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.txtIdMoshtari.Text = dgvVariz[2, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.txtNameMoshtari.Text = dgvVariz[3, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.txtMablagh.Text = dgvVariz[4, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.mskTarikh.Text = dgvVariz[5, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.txtTozih.Text = dgvVariz[6, dgvVariz.CurrentRow.Index].Value.ToString();
            frm.lblej.Text = "واریز";
            frm.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Display();

            StiReport Report = new StiReport();
            Report.Load("Report/rptVariz.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.ShowWithRibbonGUI();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNameMoshtari_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdVariz,NameHesab,VarizBeHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhVariz,Tozih from VarizBeHesab,Moshtari where VarizBeHesab.IdMoshtari=Moshtari.IdMoshtari and NameMoshtari Like '%' + @S +'%' and VarizBeHesab.id=Moshtari.id and VarizBeHesab.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNameMoshtari.Text + "%");
            adp.Fill(ds, "VarizBeHesab");
            dgvVariz.DataSource = ds;
            dgvVariz.DataMember = "VarizBeHesab";

            dgvVariz.Columns[0].HeaderText = "ردیف";
            dgvVariz.Columns[1].HeaderText = "نام حساب";
            dgvVariz.Columns[2].HeaderText = "کد مشتری";
            dgvVariz.Columns[3].HeaderText = "نام مشتری";
            dgvVariz.Columns[4].HeaderText = "مبلغ واریزی";
            dgvVariz.Columns[5].HeaderText = "تاریخ واریز";
            dgvVariz.Columns[6].HeaderText = "توضیحات";
            dgvVariz.Columns[6].Width = 350;
            dgvVariz.Columns[3].Width = 200;
            dgvVariz.Columns[1].Width = 200;
        }

        private void dgvVariz_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex != this.dgvVariz.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListDaryaft" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptVariz.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "pdf";
            Report.ExportDocument(StiExportFormat.Pdf, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListDaryaft" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptVariz.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
            file += "xls";
            Report.ExportDocument(StiExportFormat.Excel, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListDaryaft" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptVariz.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "docx";
            Report.ExportDocument(StiExportFormat.Word2007, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void txtPath_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonX9_Click(object sender, EventArgs e)
        {

        }

        private void lblMF_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel4_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mskSarResid2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void mskSarResid1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void groupPanel3_Click(object sender, EventArgs e)
        {

        }

        private void dgvVariz_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
