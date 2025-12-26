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
    public partial class frmListKharid : Office2007Form
    {
        frmKharidEdit1 ownerForm = null;
        public frmListKharid(frmKharidEdit1 ownerForm)
        {
            InitializeComponent();
            this.ownerForm = ownerForm;
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        public int Index;
        public String TextCommand;

        public DataTable select_search()
        {
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            string Query = "";
            if (Index == 0)
            {
                Query = "select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor Like N'{0}'";
            }
            else if (Index == 1)
            {
                Query = "select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "' and NameMoshtari Like N'%{0}%'";
            }
            else if (Index == 2)
            {
                Query = "select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "' and PayWay Like N'%{0}%'";
            }

            Query = string.Format(Query, TextCommand + "%");

            SqlDataAdapter da = new SqlDataAdapter(Query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            return dt;
        }
        void Display()
        {
            SqlDataAdapter da = new SqlDataAdapter("select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "' and TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorKharid");
            dgvFactor.DataSource = ds.Tables["FactorKharid"].DefaultView;
            con.Close();

            dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
            dgvFactor.Columns[1].HeaderText = "تاریخ ثبت";
            dgvFactor.Columns[2].HeaderText = "نام مشتری";
            dgvFactor.Columns[3].Visible = false;
            dgvFactor.Columns[4].Visible = false;
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[6].Visible = false;
            dgvFactor.Columns[2].Width = 150;
        }
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);

        private void frmListKharid_Load(object sender, EventArgs e)
        {
            try
            {
                //idFr();
                System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
                mskTarikh1.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
                mskTarikh2.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
                mskTarikh.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

                Display();
            }
            catch { }

            //****************************
            if (AccessLevel.DLFKH == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPFKH == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;
        }

        private void mskTarikh1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mskTarikh1_TextChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                try
                {
                    Display();
                }
                catch (Exception)
                {
                    MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
                }
            }
        }

        private void mskTarikh2_TextChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                try
                {
                    Display();
                }
                catch (Exception)
                {
                    MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("موردی برای حذف وجود ندارد");
                return;
            }
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {

                    Int64 x = Convert.ToInt64(dgvFactor.CurrentRow.Cells[0].Value);
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from FactorKharid where CodeFactor =@s";
                    cmd.Parameters.AddWithValue("@s", x);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    //**************************
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from FactorKharidSub where CodeFactor =@s";
                    cmd.Parameters.AddWithValue("@s", x);
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    con.Close();
                    DisplayAll();
                    MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }

            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Int64 MablaghKol = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                MablaghKol += Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value);//کل مبلغ فاکتور
            }

            if (txtFilter.Text != "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Search");
                dt.Columns.Add("Filter");
                dt.Columns.Add("MablaghKol");

                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), cmbSearch.Text, txtFilter.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidFilter.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Show();
            }
            if (radioButton1.Checked)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Tarikh1");
                dt.Columns.Add("MablaghKol");
                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), mskTarikh.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidTarikh.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Show();
            }
            if (radioButton2.Checked)
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
                Report["strTarikh1"] = mskTarikh1.Text;
                Report["strTarikh2"] = mskTarikh2.Text;
                Report.ShowWithRibbonGUI();
            }


        }

        private void txtFilterMoshtari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand();
                adp.SelectCommand.Connection = con;
                adp.SelectCommand.CommandText = "SELECT CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and NameMoshtari Like '%' + @S +'%'";
                adp.SelectCommand.Parameters.AddWithValue("@S", txtFilterMoshtari.Text + "%");
                adp.Fill(ds, "Moshtari");
                dgvFactor.DataSource = ds;
                dgvFactor.DataMember = "Moshtari";

                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "تاریخ فاکتور";
                dgvFactor.Columns[2].HeaderText = "نام مشتری";
                dgvFactor.Columns[3].HeaderText = "نام کالا";
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[7].Visible = false;
                dgvFactor.Columns[8].Visible = false;
                dgvFactor.Columns[9].Visible = false;
                dgvFactor.Columns[10].Visible = false;

                if (txtFilterMoshtari.Text == "")
                {
                    Display();
                }

            }
            catch (Exception)
            {

            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            if (txtCodeFactor.Text == "")
            {
                MessageBox.Show("کد فاکتور وارد نشده است");
                return;
            }
            //***********************
            con.Close();
            SqlDataReader dr;
            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select CodeFactor From FactorKharid where CodeFactor=@S";
            cmd.Parameters.AddWithValue("@S", txtCodeFactor.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                dr.Close();
                //int Id = getCodeMoshtari(txtCodeFactor.Text);
                StiReport Report = new StiReport();
                Report.Load("Report/rptFactorKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
                Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                Report.ShowWithRibbonGUI();
                con.Close();
            }
            else
            {
                MessageBox.Show("این کد ثبت نشده است");
                con.Close();
                return;
            }
            con.Close();
        }
        void DisplayAll()
        {
            try
            {
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                txtFilter.Text = "";

                SqlDataAdapter da = new SqlDataAdapter("select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                DataSet ds = new DataSet();
                da.Fill(ds, "FactorKharid");
                dgvFactor.DataSource = ds.Tables["FactorKharid"].DefaultView;
                con.Close();
                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "تاریخ ثبت";
                dgvFactor.Columns[2].HeaderText = "نام مشتری";
                dgvFactor.Columns[3].Visible = false;
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[2].Width = 150;
            }
            catch (Exception)
            {
                MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
            }
        }
        private void buttonX4_Click(object sender, EventArgs e)
        {
            DisplayAll();
           
        }
        //public int getCodeMoshtari(string CodeFactor)
        //{
        //    try
        //    {
        //        SqlDataReader dr;
        //        cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandText = "select top(1) idMoshtari From FactorKharid where CodeFactor=" + CodeFactor + "";
        //        if (con.State != ConnectionState.Open)
        //        {
        //            con.Open();
        //        }
        //        dr = cmd.ExecuteReader();
        //        if (dr.Read())
        //        {
        //            return dr.GetInt64(0);
        //        }
        //        return 0;
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
        //        throw;
        //    }

        //}

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            if (txtCodeFactor.Text == "")
            {
                MessageBox.Show("لطفا کد فاکتور را وارد کنید");
                return;
            }
            frmKharidEdit1 OrdersForm = new frmKharidEdit1();
            OrdersForm.LoadOrders(txtCodeFactor.Text);
            OrdersForm.Show();
        }

        private void dgvFactor_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (dgvFactor.RowCount == 0)
                {
                    return;
                }
                txtCodeFactor.Text = dgvFactor[0, dgvFactor.CurrentRow.Index].Value.ToString();
            }
            catch (Exception)
            {
            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvFactor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 5 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 6 && e.RowIndex != this.dgvFactor.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            try
            {
                Display();
            }
            catch (Exception)
            {
                MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
            }
        }

        private void mskTarikh2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void buttonX6_Click(object sender, EventArgs e)
        {
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskTarikh.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

            txtFilter.Text = "";
            DisplayTarikh();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtFilter.Text = "";
                Display();
            }
            catch (Exception)
            {
                MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
            }
        }
        void DisplayTarikh()
        {
            SqlDataAdapter da = new SqlDataAdapter("select CodeFactor,TarikhFactor,NameMoshtari,JameFactor,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and TarikhFactor ='" + mskTarikh.Text + "' and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorKharid");
            dgvFactor.DataSource = ds.Tables["FactorKharid"].DefaultView;
            con.Close();

            dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
            dgvFactor.Columns[1].HeaderText = "تاریخ ثبت";
            dgvFactor.Columns[2].HeaderText = "نام مشتری";
            dgvFactor.Columns[3].Visible = false;
            dgvFactor.Columns[4].Visible = false;
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[6].Visible = false;

            dgvFactor.Columns[2].Width = 150;
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            DisplayTarikh();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            Index = cmbSearch.SelectedIndex;
            TextCommand = txtFilter.Text;
            dgvFactor.DataSource = select_search();

            dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
            dgvFactor.Columns[1].HeaderText = "تاریخ ثبت";
            dgvFactor.Columns[2].HeaderText = "نام مشتری";
            dgvFactor.Columns[3].Visible = false;
            dgvFactor.Columns[4].Visible = false;
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[6].Visible = false;
            dgvFactor.Columns[2].Width = 150;
        }

        private void mskTarikh_TextChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                txtFilter.Text = "";
                DisplayTarikh();
            }

        }

        private void txtFilter_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("موردی برای حذف وجود ندارد");
                return;
            }
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "delete from FactorKharid";
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    con.Close();
                    DisplayAll();
                    MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }

            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKharid" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            Int64 MablaghKol = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                MablaghKol += Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value);//کل مبلغ فاکتور
            }

            if (txtFilter.Text != "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Search");
                dt.Columns.Add("Filter");
                dt.Columns.Add("MablaghKol");

                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), cmbSearch.Text, txtFilter.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidFilter.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "pdf";
                Report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton1.Checked)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Tarikh1");
                dt.Columns.Add("MablaghKol");
                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), mskTarikh.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidTarikh.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "pdf";
                Report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton2.Checked)
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
                Report["strTarikh1"] = mskTarikh1.Text;
                Report["strTarikh2"] = mskTarikh2.Text;
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "pdf";
                Report.ExportDocument(StiExportFormat.Pdf, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKharid" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            Int64 MablaghKol = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                MablaghKol += Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value);//کل مبلغ فاکتور
            }

            if (txtFilter.Text != "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Search");
                dt.Columns.Add("Filter");
                dt.Columns.Add("MablaghKol");

                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), cmbSearch.Text, txtFilter.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidFilter.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "xls";
                Report.ExportDocument(StiExportFormat.Excel, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton1.Checked)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Tarikh1");
                dt.Columns.Add("MablaghKol");
                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), mskTarikh.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidTarikh.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "xls";
                Report.ExportDocument(StiExportFormat.Excel, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton2.Checked)
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
                Report["strTarikh1"] = mskTarikh1.Text;
                Report["strTarikh2"] = mskTarikh2.Text;
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "xls";
                Report.ExportDocument(StiExportFormat.Excel, file);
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListKharid" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            Int64 MablaghKol = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                MablaghKol += Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value);//کل مبلغ فاکتور
            }

            if (txtFilter.Text != "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Search");
                dt.Columns.Add("Filter");
                dt.Columns.Add("MablaghKol");

                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), cmbSearch.Text, txtFilter.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidFilter.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "docx";
                Report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton1.Checked)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CodeFactor");
                dt.Columns.Add("Tarikh");
                dt.Columns.Add("NameMoshtari");
                dt.Columns.Add("Mablagh");
                dt.Columns.Add("PayWay");
                dt.Columns.Add("Paid");
                dt.Columns.Add("Mandeh");
                dt.Columns.Add("Tarikh1");
                dt.Columns.Add("MablaghKol");
                for (int j = dgvFactor.Rows.Count - 1; j >= 0; j--)
                {
                    dt.Rows.Add(dgvFactor.Rows[j].Cells[0].Value, dgvFactor.Rows[j].Cells[1].Value, dgvFactor.Rows[j].Cells[2].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[3].Value), dgvFactor.Rows[j].Cells[4].Value, Convert.ToInt64(dgvFactor.Rows[j].Cells[5].Value), Convert.ToInt64(dgvFactor.Rows[j].Cells[6].Value), mskTarikh.Text, MablaghKol);
                }
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharidTarikh.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.RegData("DataSource1", dt);
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "docx";
                Report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
            if (radioButton2.Checked)
            {
                StiReport Report = new StiReport();
                Report.Load("Report/rptListKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile(); Report["id"] = Convert.ToInt64(idForoshgah);
                Report["strTarikh1"] = mskTarikh1.Text;
                Report["strTarikh2"] = mskTarikh2.Text;
                Report.Render(false);

                string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                file += "docx";
                Report.ExportDocument(StiExportFormat.Word2007, file);
                MessageBox.Show("با موفقیت ذخیره شد");
            }
        }
    }
}
