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
    public partial class frmKambood : Office2007Form
    {
        public frmKambood()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        void Display()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and MojodiKol between '" + txtTedad1.Text + "' And '" + txtTedad2.Text + "' and Kala.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Kala");
            dgvKala.DataSource = ds.Tables["Kala"].DefaultView;
            con.Close();
        }
        void Display1()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and MojodiKol <= '" + lblTedadKala.Text + "' and Kala.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Kala");
            dgvKala.DataSource = ds.Tables["Kala"].DefaultView;
            con.Close();
        }

        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmKambood_Load(object sender, EventArgs e)
        {
            try
            {
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));


                cmd.Connection = con;
                cmd.CommandText = "select * from Tanzimat where id='" + IdClass.idF1 + "'";
                SqlDataReader dr;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblTedadKala.Text = dr["TedadKala"].ToString();
                    dr.Close();
                }
                con.Close();
                dr.Close();

                Display1();
                dgvKala.Columns[0].HeaderText = "کد کالا";
                dgvKala.Columns[1].HeaderText = "گروه کالا";
                dgvKala.Columns[2].HeaderText = "زیر گروه کالا";
                dgvKala.Columns[3].HeaderText = "آدرس گروه کالا";
                dgvKala.Columns[4].HeaderText = "نام کالا";
                dgvKala.Columns[5].Visible = false;
                dgvKala.Columns[6].Visible = false;
                dgvKala.Columns[7].HeaderText = "واحد";
                dgvKala.Columns[8].HeaderText = "موجودی اولیه";
                dgvKala.Columns[9].HeaderText = "ورودی";
                dgvKala.Columns[10].HeaderText = "خروجی";
                dgvKala.Columns[11].HeaderText = "موجودی فعلی";
                dgvKala.Columns[12].HeaderText = "آدرس کالا";
                //dgvKala.Columns[13].Visible = false;
                //dgvKala.Columns[14].Visible = false;
                dgvKala.Columns[0].Width = 80;
                dgvKala.Columns[7].Width = 80;
                dgvKala.Columns[9].Width = 65;
                dgvKala.Columns[10].Width = 65;
                dgvKala.Columns[8].Width = 125;
                dgvKala.Columns[4].Width = 125;
            }
            catch { }
        }

        private void btnControl_Click(object sender, EventArgs e)
        {
            Display();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTedad1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtTedad2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (txtTedad1.Text == "" || txtTedad2.Text == "")
            {
                MessageBox.Show("لطفا محدوده را مشخص کنید");
                return;
            }
            StiReport Report = new StiReport();
            Report.Load("Report/rptKambod.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tedad1"] = Convert.ToInt64(txtTedad1.Text);
            Report["Tedad2"] = Convert.ToInt64(txtTedad2.Text);
            Report.ShowWithRibbonGUI();
        }

        private void dgvKala_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex != this.dgvKala.NewRowIndex || e.ColumnIndex == 6 && e.RowIndex != this.dgvKala.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
  
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKambod" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport report = new StiReport();
            report.Load("Report/rptKambod.mrt");
            report.Dictionary.Databases.Clear();
            report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            report.Compile();
            report["Tedad1"] = Convert.ToInt64(txtTedad1.Text);
            report["Tedad2"] = Convert.ToInt64(txtTedad2.Text);
            report.Render(false);
            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "pdf";
            report.ExportDocument(StiExportFormat.Pdf, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKambod" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport report = new StiReport();
            report.Load("Report/rptKambod.mrt");
            report.Dictionary.Databases.Clear();
            report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            report.Compile();
            report["Tedad1"] = Convert.ToInt64(txtTedad1.Text);
            report["Tedad2"] = Convert.ToInt64(txtTedad2.Text);
            report.Render(false);
            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "xls";
            report.ExportDocument(StiExportFormat.Excel, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKambod" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport report = new StiReport();
            report.Load("Report/rptKambod.mrt");
            report.Dictionary.Databases.Clear();
            report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            report.Compile();
            report["Tedad1"] = Convert.ToInt64(txtTedad1.Text);
            report["Tedad2"] = Convert.ToInt64(txtTedad2.Text);
            report.Render(false);
            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "docx";
            report.ExportDocument(StiExportFormat.Word2007, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }
    }
}
