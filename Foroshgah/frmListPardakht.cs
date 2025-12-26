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
namespace Foroshgah
{
    public partial class frmListPardakht : Office2007Form
    {
        public frmListPardakht()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        void DisplayPT()
        {
            SqlDataAdapter da = new SqlDataAdapter("select idPardakht,NameHesab,PardakhtAzHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhPardakht,Tozih from PardakhtAzHesab,Moshtari where PardakhtAzHesab.idMoshtari=Moshtari.idMoshtari and TarikhPardakht between '" + mskSarResid1.Text + "' And '" + mskSarResid2.Text + "' and PardakhtAzHesab.id=Moshtari.id and PardakhtAzHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "PardakhtAzHesab");
            dgvPardakht.DataSource = ds.Tables["PardakhtAzHesab"].DefaultView;
            con.Close();
            dgvPardakht.Columns[0].HeaderText = "ردیف";
            dgvPardakht.Columns[1].HeaderText = "نام حساب";
            dgvPardakht.Columns[2].HeaderText = "کد مشتری";
            dgvPardakht.Columns[3].HeaderText = "نام مشتری";
            dgvPardakht.Columns[4].HeaderText = "مبلغ پرداختی";
            dgvPardakht.Columns[5].HeaderText = "تاریخ پرداخت";
            dgvPardakht.Columns[6].HeaderText = "توضیحات";

            dgvPardakht.Columns[6].Width = 350;
            dgvPardakht.Columns[3].Width = 200;
            dgvPardakht.Columns[1].Width = 200;
        }
        void DisplayAll()
        {
            SqlDataAdapter da = new SqlDataAdapter("select idPardakht,NameHesab,PardakhtAzHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhPardakht,Tozih from PardakhtAzHesab,Moshtari where PardakhtAzHesab.idMoshtari=Moshtari.idMoshtari and PardakhtAzHesab.id=Moshtari.id and PardakhtAzHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "PardakhtAzHesab");
            dgvPardakht.DataSource = ds.Tables["PardakhtAzHesab"].DefaultView;
            con.Close();
            dgvPardakht.Columns[0].HeaderText = "ردیف";
            dgvPardakht.Columns[1].HeaderText = "نام حساب";
            dgvPardakht.Columns[2].HeaderText = "کد مشتری";
            dgvPardakht.Columns[3].HeaderText = "نام مشتری";
            dgvPardakht.Columns[4].HeaderText = "مبلغ پرداختی";
            dgvPardakht.Columns[5].HeaderText = "تاریخ پرداخت";
            dgvPardakht.Columns[6].HeaderText = "توضیحات";

            dgvPardakht.Columns[6].Width = 350;
            dgvPardakht.Columns[3].Width = 200;
            dgvPardakht.Columns[1].Width = 200;
        }
        public void DisplayName()
        {
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameMoshtari from PardakhtAzHesab,Moshtari where PardakhtAzHesab.idMoshtari=Moshtari.idMoshtari and PardakhtAzHesab.id=Moshtari.id and PardakhtAzHesab.id='" + Convert.ToInt64(idForoshgah) + "' order by NameMoshtari asc", con);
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
        private void frmListPardakht_Load(object sender, EventArgs e)
        {
            //idFr();
            DisplayName();
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskSarResid1.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskSarResid2.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

            SqlDataAdapter da = new SqlDataAdapter("select idPardakht,NameHesab,PardakhtAzHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhPardakht,Tozih from PardakhtAzHesab,Moshtari where PardakhtAzHesab.idMoshtari=Moshtari.idMoshtari and PardakhtAzHesab.id=Moshtari.id and PardakhtAzHesab.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            da.Fill(dt);
            bs.DataSource = dt;
            dgvPardakht.DataSource = bs;

            dgvPardakht.Columns[0].HeaderText = "ردیف";
            dgvPardakht.Columns[1].HeaderText = "نام حساب";
            dgvPardakht.Columns[2].HeaderText = "کد مشتری";
            dgvPardakht.Columns[3].HeaderText = "نام مشتری";
            dgvPardakht.Columns[4].HeaderText = "مبلغ پرداختی";
            dgvPardakht.Columns[5].HeaderText = "تاریخ پرداخت";
            dgvPardakht.Columns[6].HeaderText = "توضیحات";
 
            dgvPardakht.Columns[6].Width = 150;
            dgvPardakht.Columns[6].Width = 350;
            dgvPardakht.Columns[3].Width = 200;
            dgvPardakht.Columns[1].Width = 200;
            //****************************
            if (AccessLevel.DLP == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPP == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;
            //****************************

        }

        private void mskSarResid1_TextChanged(object sender, EventArgs e)
        {
            DisplayPT();
        }

        private void mskSarResid2_TextChanged(object sender, EventArgs e)
        {
            DisplayPT();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (dgvPardakht.RowCount == 0)
                    {
                        MessageBox.Show("موردی برای حذف وجود ندارد");
                        return;
                    }
                    Int64 x = Convert.ToInt64(dgvPardakht.CurrentRow.Cells[0].Value);
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from PardakhtAzHesab Where idPardakht=@N";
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
            if (dgvPardakht.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            frmPardakht frm = new frmPardakht(dt, bs.Position);
            frm.txtIdPardakht.Text = dgvPardakht[0, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvPardakht[0, dgvPardakht.CurrentRow.Index].Value.ToString();

            frm.txtNameHesab.Text = dgvPardakht[1, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.txtIdMoshtari.Text = dgvPardakht[2, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.txtNameMoshtari.Text = dgvPardakht[3, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.txtMablagh.Text = dgvPardakht[4, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.mskTarikh.Text = dgvPardakht[5, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.txtTozih.Text = dgvPardakht[6, dgvPardakht.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = "پرداخت";
            frm.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DisplayPT();

            StiReport Report = new StiReport();
            Report.Load("Report/rptPardakht.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.ShowWithRibbonGUI();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            DisplayPT();
        }

        private void txtNameMoshtari_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select idPardakht,NameHesab,PardakhtAzHesab.IdMoshtari,NameMoshtari,Mablagh,TarikhPardakht,Tozih from PardakhtAzHesab,Moshtari where PardakhtAzHesab.idMoshtari=Moshtari.idMoshtari and NameMoshtari Like '%' + @S +'%' and PardakhtAzHesab.id=Moshtari.id and PardakhtAzHesab.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNameMoshtari.Text + "%");
            adp.Fill(ds, "PardakhtAzHesab");
            dgvPardakht.DataSource = ds;
            dgvPardakht.DataMember = "PardakhtAzHesab";

            dgvPardakht.Columns[0].HeaderText = "ردیف";
            dgvPardakht.Columns[1].HeaderText = "نام حساب";
            dgvPardakht.Columns[2].HeaderText = "کد مشتری";
            dgvPardakht.Columns[3].HeaderText = "نام مشتری";
            dgvPardakht.Columns[4].HeaderText = "مبلغ پرداختی";
            dgvPardakht.Columns[5].HeaderText = "تاریخ پرداخت";
            dgvPardakht.Columns[6].HeaderText = "توضیحات";

            dgvPardakht.Columns[6].Width = 150;
            dgvPardakht.Columns[6].Width = 350;
            dgvPardakht.Columns[3].Width = 200;
            dgvPardakht.Columns[1].Width = 200;
        }

        private void dgvPardakht_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex != this.dgvPardakht.NewRowIndex)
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListPardakht" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptPardakht.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListPardakht" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptPardakht.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListPardakht" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptPardakht.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "docx";
            Report.ExportDocument(StiExportFormat.Word2007, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }
    }
}
