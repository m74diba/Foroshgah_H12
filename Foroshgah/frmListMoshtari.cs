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
    public partial class frmListMoshtari : Office2007Form
    {
        public frmListMoshtari()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();
        void Header()
        {
            dgvMoshtari.Columns[0].HeaderText = "کد مشتری";
            dgvMoshtari.Columns[1].HeaderText = "نام مشتری";
            dgvMoshtari.Columns[2].HeaderText = "نوع مشتری";
            dgvMoshtari.Columns[3].HeaderText = "تلفن ثابت";
            dgvMoshtari.Columns[4].HeaderText = "موبایل";
            dgvMoshtari.Columns[5].Visible = false;
            dgvMoshtari.Columns[6].Visible = false;
            dgvMoshtari.Columns[7].Visible = false;
            dgvMoshtari.Columns[8].Visible = false;
            dgvMoshtari.Columns[9].Visible = false;
            dgvMoshtari.Columns[0].Width = 160;
            dgvMoshtari.Columns[1].Width = 160;
            dgvMoshtari.Columns[2].Width = 160;
            dgvMoshtari.Columns[3].Width = 160;
            dgvMoshtari.Columns[4].Width = 160;
            dgvMoshtari.Columns[5].Width = 160;
            dgvMoshtari.Columns[6].Width = 160;
        }
        void Display()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();

        }
        public void DisplayName()
        {
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameMoshtari from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "' order by NameMoshtari asc", con);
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
        public void DisplayNoo()
        {
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NooMoshtari from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "'order by NooMoshtari asc", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    coll.Add(dt.Rows[i]["NooMoshtari"].ToString());
                }
            }
            else
            {
                //MessageBox.Show("No results found");
            }
            txtNooMoshtari.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtNooMoshtari.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNooMoshtari.AutoCompleteCustomSource = coll;
        }
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);

        private void frmListMoshtari_Load(object sender, EventArgs e)
        {
            //idFr();
            DisplayNoo();
            DisplayName();
            try
            {
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
                SqlDataAdapter da = new SqlDataAdapter("select * from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "'", con);
                da.Fill(dt);
                bs.DataSource = dt;
                dgvMoshtari.DataSource = bs;
                Header();
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            //****************************
            if (AccessLevel.DLM == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPM == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;
            //****************************
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (dgvMoshtari.RowCount == 0)
                    {
                        MessageBox.Show("موردی برای حذف وجود ندارد");
                        return;
                    }

                    Int64 x = Convert.ToInt64(dgvMoshtari.CurrentRow.Cells[0].Value);
                    //***********************
                    SqlDataReader drKharid;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idMoshtari From FactorKharid where idMoshtari='" + x + "'";
                    if (!(con.State == ConnectionState.Open)){con.Open();}
                    drKharid = cmd.ExecuteReader();
                    if (drKharid.Read())
                    {
                        MessageBox.Show("برای این مشتری فاکتور خرید ثبت شده است. امکان حذف وجود ندارد");
                        drKharid.Close();
                        return;
                    }
                    drKharid.Close();
                    //*********************
                    SqlDataReader drForosh;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idMoshtari From FactorFroosh where idMoshtari='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drForosh = cmd.ExecuteReader();
                    if (drForosh.Read())
                    {
                        MessageBox.Show("برای این مشتری فاکتور فروش ثبت شده است. امکان حذف وجود ندارد");
                        drForosh.Close();
                        return;
                    }
                    drForosh.Close();
                    //*************************
                    SqlDataReader drPishForosh;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idMoshtari From PishFactorFroosh where idMoshtari='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drPishForosh = cmd.ExecuteReader();
                    if (drPishForosh.Read())
                    {
                        MessageBox.Show("برای این مشتری پیش فاکتور ثبت شده است. امکان حذف وجود ندارد");
                        drPishForosh.Close();
                        return;
                    }
                    drPishForosh.Close();
                    //***********************
                    SqlDataReader drTamir;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idMoshtari From Tamir where idMoshtari='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drTamir = cmd.ExecuteReader();
                    if (drTamir.Read())
                    {
                        MessageBox.Show("برای این مشتری فاکتور تعمیرات ثبت شده است. امکان حذف وجود ندارد");
                        drTamir.Close();
                        return;
                    }
                    drTamir.Close();
                    //*************************
                    cmd.Parameters.Clear();
                    cmd.Connection = con;
                    cmd.CommandText = "delete from Moshtari where idMoshtari=@N";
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

        }

        private void txtNameMoshtari_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where NameMoshtari Like '%' + @S +'%' and id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNameMoshtari.Text + "%");
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();
        }

        private void txtNooMoshtari_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where NooMoshtari Like '%' + @S +'%' and id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNooMoshtari.Text + "%");
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMoshtari.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            frmMoshtari frm = new frmMoshtari(dt, bs.Position);
            frm.txtIdMoshtari.Text = dgvMoshtari[0, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvMoshtari[0, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.lblId.Text = dgvMoshtari[0, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtNameMoshtari.Text = dgvMoshtari[1, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtNooMoshtari.Text = dgvMoshtari[2, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtTel.Text = dgvMoshtari[3, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtMobile.Text = dgvMoshtari[4, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtBedehkar.Text = dgvMoshtari[5, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.txtBestankar.Text = dgvMoshtari[6, dgvMoshtari.CurrentRow.Index].Value.ToString();
            frm.ShowDialog();
        }


        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where IdMoshtari Like '%' + @S +'%' and id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", textBoxX1.Text + "%");
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (rdAll.Checked)
                {
                    StiReport Report = new StiReport();
                    Report.Load("Report/rptMoshtari.mrt");
                    Report.Dictionary.Databases.Clear();
                    Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                    Report.Compile();
                    Report["id"] = Convert.ToInt64(idForoshgah);
                    Report.ShowWithRibbonGUI();
                }
                if (rdBedehkar.Checked)
                {
                    StiReport Report = new StiReport();
                    Report.Load("Report/rptMoshtariBed.mrt");
                    Report.Dictionary.Databases.Clear();
                    Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                    Report.Compile();
                    Report["id"] = Convert.ToInt64(idForoshgah);
                    Report.ShowWithRibbonGUI();
                }
                if (rdBestankar.Checked)
                {
                    StiReport Report = new StiReport();
                    Report.Load("Report/rptMoshtariBes.mrt");
                    Report.Dictionary.Databases.Clear();
                    Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                    Report.Compile();
                    Report["id"] = Convert.ToInt64(idForoshgah);
                    Report.ShowWithRibbonGUI();
                }
            }
            catch { }

        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            try
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptNooMoshtari.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile();
                Report["id"] = Convert.ToInt64(idForoshgah);
                Report["NooMoshtari"] = Convert.ToString(txtNooMoshtari.Text);
                Report.ShowWithRibbonGUI();
            }
            catch { }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void groupPanel1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {



        }

        private void dgvMoshtari_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (label1.Text == "چک پرداختی")
                {
                    frmCHKP moshtari = (frmCHKP)Application.OpenForms["frmCHKP"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }
                if (label1.Text == "چک دریافتی")
                {
                    frmCHKD moshtari = (frmCHKD)Application.OpenForms["frmCHKD"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString());
                    this.Close();
                }
                if (label1.Text == "خرید")
                {
                    frmKharid moshtari = (frmKharid)Application.OpenForms["frmKharid"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[4].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }
                if (label1.Text == "فروش")
                {
                    frmFroosh moshtari = (frmFroosh)Application.OpenForms["frmFroosh"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[4].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }

                if (label1.Text == "ویرایش فاکتور فروش")
                {
                    frmFrooshEdit moshtari = (frmFrooshEdit)Application.OpenForms["frmFrooshEdit"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[4].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }
  
                if (label1.Text == "دریافت")
                {
                    frmDaryaft moshtari = (frmDaryaft)Application.OpenForms["frmDaryaft"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString());
                    this.Close();
                }
                if (label1.Text == "پرداخت")
                {
                    frmPardakht moshtari = (frmPardakht)Application.OpenForms["frmPardakht"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }

      
        

                if (label1.Text == "ویرایش فاکتور خرید")
                {
                    frmKharidEdit1 moshtari = (frmKharidEdit1)Application.OpenForms["frmKharidEdit1"];
                    moshtari.GetMoshtari(dgvMoshtari.CurrentRow.Cells[0].Value.ToString(), dgvMoshtari.CurrentRow.Cells[1].Value.ToString(), dgvMoshtari.CurrentRow.Cells[4].Value.ToString(), dgvMoshtari.CurrentRow.Cells[5].Value.ToString(), dgvMoshtari.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }

            }
            catch
            {

            }
        }

        private void dgvMoshtari_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex != this.dgvMoshtari.NewRowIndex || e.ColumnIndex == 6 && e.RowIndex != this.dgvMoshtari.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void rdAll_CheckedChanged(object sender, EventArgs e)
        {
            Display();
        }

        private void rdBestankar_CheckedChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where Bestankar > 0  and id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();
        }

        private void rdBedehkar_CheckedChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select * from Moshtari where Bedehkar > 0  and id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "Moshtari");
            dgvMoshtari.DataSource = ds;
            dgvMoshtari.DataMember = "Moshtari";
            Header();
        }

 
    
        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListMoshtari" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }
            if (rdAll.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtari.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "pdf";
                report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (rdBedehkar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBed.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "pdf";
                report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }

            if (rdBestankar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBes.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "pdf";
                report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
        }

        private void buttonX9_Click(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListMoshtari" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }
            if (rdAll.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtari.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "xls";
                report.ExportDocument(StiExportFormat.Excel, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (rdBedehkar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBed.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "xls";
                report.ExportDocument(StiExportFormat.Excel, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }

            if (rdBestankar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBes.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "xls";
                report.ExportDocument(StiExportFormat.Excel, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListMoshtari" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }
            if (rdAll.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtari.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "docx";
                report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (rdBedehkar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBed.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "docx";
                report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }

            if (rdBestankar.Checked)
            {
                StiReport report = new StiReport();
                report.Load("Report/rptMoshtariBes.mrt");
                report.Dictionary.Databases.Clear();
                report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

                file += "docx";
                report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
        }
    }
}
