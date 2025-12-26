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
using System.Globalization;

namespace Foroshgah
{
    public partial class frmListKala : Office2007Form
    {
        public frmListKala()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        //SqlConnection con = new SqlConnection();
        //SqlCommand cmd = new SqlCommand();
        //void Conn()
        //{
        //    StreamReader str = new StreamReader(Application.StartupPath + "\\Connection.txt");
        //    string srvName = str.ReadLine();
        //    str.Close();
        //    con = new SqlConnection("" + srvName + "");
        //}

        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();


        string idForoshgah=Convert.ToString(IdClass.idF1);
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //    label2.Text = idForoshgah;
        //}
        void Display()
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.idGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and  kala.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "Kala");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Kala";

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
            dgvKala.Columns[0].Width = 80;
            dgvKala.Columns[7].Width = 80;
            dgvKala.Columns[9].Width = 65;
            dgvKala.Columns[10].Width = 65;
            dgvKala.Columns[8].Width = 115;
            dgvKala.Columns[11].Width = 115;
            dgvKala.Columns[4].Width = 120;
            dgvKala.Columns[13].Visible = false;
            //dgvKala.Columns[14].Visible = false;
        }
        public void DisplayNameKala()
        {
            //Conn();
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameKala from Kala where kala.id='" + Convert.ToInt64(idForoshgah) + "' order by NameKala asc", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    coll.Add(dt.Rows[i]["NameKala"].ToString());
                }
            }
            else
            {
                //MessageBox.Show("No results found");
            }
            txtnameKala.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtnameKala.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtnameKala.AutoCompleteCustomSource = coll;
        }

        public void DisplayGroupKala()
        {
            //Conn();
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and kala.id='" + Convert.ToInt64(idForoshgah) + "' order by NameGrooh asc", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    coll.Add(dt.Rows[i]["NameGrooh"].ToString());
                }
            }
            else
            {
                //MessageBox.Show("No results found");
            }
            txtNameGrooh.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtNameGrooh.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNameGrooh.AutoCompleteCustomSource = coll;
        }
        private void frmListKala_Load(object sender, EventArgs e)
        {
            //idFr();
            DisplayGroupKala();
            DisplayNameKala();
            try
            {
                //Conn();
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
                SqlDataAdapter da = new SqlDataAdapter("select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.idGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and  kala.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                da.Fill(dt);
                bs.DataSource = dt;
                dgvKala.DataSource = bs;

                dgvKala.Columns[0].HeaderText = "کد کالا";
                dgvKala.Columns[1].HeaderText = "گروه کالا";
                dgvKala.Columns[2].HeaderText = "زیر گروه ";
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
                dgvKala.Columns[0].Width = 80;
                dgvKala.Columns[7].Width = 80;
                dgvKala.Columns[9].Width = 65;
                dgvKala.Columns[10].Width = 65;
                dgvKala.Columns[8].Width = 115;
                dgvKala.Columns[11].Width = 115;
                dgvKala.Columns[4].Width = 120;
                dgvKala.Columns[13].Visible = false;
                //dgvKala.Columns[14].Visible = false;

            }
            catch { }
            //****************************
            for (int i = 0; i < dgvKala.Rows.Count; i++)
            {
                {
                    if (Convert.ToInt32(dgvKala.Rows[i].Cells[11].Value) <=5)
                    {
                        dgvKala.Rows[i].DefaultCellStyle.BackColor = Color.Orange;
                    }
                }
            }

            //****************************
            if (AccessLevel.DLK == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPK == 1)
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
                    if (dgvKala.RowCount == 0)
                    {
                        MessageBox.Show("موردی برای حذف وجود ندارد");
                        return;
                    }
                    Int64 x = Convert.ToInt64(dgvKala.CurrentRow.Cells[0].Value);
                    //***********************
                    SqlDataReader drKharid;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idKala From FactorKharidSub where idKala='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drKharid = cmd.ExecuteReader();
                    if (drKharid.Read())
                    {
                        MessageBox.Show("برای این کالا فاکتور خرید ثبت شده است. امکان حذف وجود ندارد");
                        drKharid.Close();
                        return;
                    }
                    drKharid.Close();
                    //*********************
                    SqlDataReader drForosh;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idKala From FactorFrooshSub where idKala='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drForosh = cmd.ExecuteReader();
                    if (drForosh.Read())
                    {
                        MessageBox.Show("برای این کالا فاکتور فروش ثبت شده است. امکان حذف وجود ندارد");
                        drForosh.Close();
                        return;
                    }
                    drForosh.Close();
                    //*************************
                    SqlDataReader drPishForosh;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idKala From PishFactorFrooshSub where idKala='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drPishForosh = cmd.ExecuteReader();
                    if (drPishForosh.Read())
                    {
                        MessageBox.Show("برای این کالا پیش فاکتور ثبت شده است. امکان حذف وجود ندارد");
                        drPishForosh.Close();
                        return;
                    }
                    drPishForosh.Close();
                    //***********************
                    SqlDataReader drTamir;
                    cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "select idKala From TamirSub where idKala='" + x + "'";
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }
                    drTamir = cmd.ExecuteReader();
                    if (drTamir.Read())
                    {
                        MessageBox.Show("برای این کالا فاکتور تعمیرات ثبت شده است. امکان حذف وجود ندارد");
                        drTamir.Close();
                        return;
                    }
                    drTamir.Close();
                    //*************************
                    cmd.Parameters.Clear();
                    cmd.Connection = con;
                    cmd.CommandText = "delete from kala where IdKala=@N";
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

        private void txtnameKala_TextChanged(object sender, EventArgs e)
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.idGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and NameKala Like '%' + @S +'%' and  kala.id='" + idForoshgah + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtnameKala.Text + "%");
            adp.Fill(ds, "Kala");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Kala";

            dgvKala.Columns[0].HeaderText = "کد کالا";
            dgvKala.Columns[1].HeaderText = "گروه کالا";
            dgvKala.Columns[2].HeaderText = "زیر گروه ";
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
            dgvKala.Columns[0].Width = 80;
            dgvKala.Columns[7].Width = 80;
            dgvKala.Columns[9].Width = 65;
            dgvKala.Columns[10].Width = 65;
            dgvKala.Columns[8].Width = 115;
            dgvKala.Columns[11].Width = 115;
            dgvKala.Columns[4].Width = 120;
            dgvKala.Columns[13].Visible = false;
            //dgvKala.Columns[14].Visible = false;
        }

        private void txtNameGrooh_TextChanged(object sender, EventArgs e)
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.idGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and NameGrooh Like '%' + @S +'%' and  kala.id='" + idForoshgah + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNameGrooh.Text + "%");
            adp.Fill(ds, "Kala");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Kala";

            dgvKala.Columns[0].HeaderText = "کد کالا";
            dgvKala.Columns[1].HeaderText = "گروه کالا";
            dgvKala.Columns[2].HeaderText = "زیر گروه ";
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
            dgvKala.Columns[0].Width = 80;
            dgvKala.Columns[7].Width = 80;
            dgvKala.Columns[9].Width = 65;
            dgvKala.Columns[10].Width = 65;
            dgvKala.Columns[8].Width = 115;
            dgvKala.Columns[11].Width = 115;
            dgvKala.Columns[4].Width = 120;
            dgvKala.Columns[13].Visible = false;
            //dgvKala.Columns[14].Visible = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKala.RowCount == 0)
                {
                    MessageBox.Show("موردی برای ویرایش وجود ندارد");
                    return;
                }
                frmKala frm = new frmKala(dt, bs.Position);
                frm.txtIdKala.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
                frm.lblFlag.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
                frm.cmbGrooh.Text = dgvKala[1, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtGrooh1.Text = dgvKala[2, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtGrooh2.Text = dgvKala[3, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtNameKala.Text = dgvKala[4, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtGeymatKharid.Text = dgvKala[5, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtGeymatFroosh.Text = dgvKala[6, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtVahed.Text = dgvKala[7, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtTedad.Text = dgvKala[8, dgvKala.CurrentRow.Index].Value.ToString();
                frm.txtBarCode.Text = dgvKala[12, dgvKala.CurrentRow.Index].Value.ToString();
                frm.lblIdGrooh.Text = dgvKala[13, dgvKala.CurrentRow.Index].Value.ToString();

                frm.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //StreamReader str = new StreamReader(Application.StartupPath + "\\Connection.txt");
            //string srvName = str.ReadLine();
            //str.Close();

            StiReport Report = new StiReport();
            Report.Load("Report/rptKala.mrt");

            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));

            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report.ShowWithRibbonGUI();
        }

        private void dgvKala_DoubleClick(object sender, EventArgs e)
        {
            //try
            //{

            if (label1.Text == "خرید")
            {
                frmKharid ffactor = (frmKharid)Application.OpenForms["frmKharid"];
                ffactor.GetKalaInfo(dgvKala.CurrentRow.Cells[0].Value.ToString(), dgvKala.CurrentRow.Cells[4].Value.ToString(), dgvKala.CurrentRow.Cells[5].Value.ToString(), dgvKala.CurrentRow.Cells[11].Value.ToString(), dgvKala.CurrentRow.Cells[12].Value.ToString());
                this.Close();
            }

            if (label1.Text == "فروش")
            {
                frmFroosh ffactor = (frmFroosh)Application.OpenForms["frmFroosh"];
                ffactor.GetKalaInfo(dgvKala.CurrentRow.Cells[0].Value.ToString(), dgvKala.CurrentRow.Cells[4].Value.ToString(), dgvKala.CurrentRow.Cells[5].Value.ToString(), dgvKala.CurrentRow.Cells[6].Value.ToString(), dgvKala.CurrentRow.Cells[11].Value.ToString(), dgvKala.CurrentRow.Cells[12].Value.ToString());
                this.Close();
            }
    
            if (label1.Text == "ویرایش فاکتور فروش")
            {
                frmFrooshEdit ffactor = (frmFrooshEdit)Application.OpenForms["frmFrooshEdit"];
                ffactor.GetKalaInfo(dgvKala.CurrentRow.Cells[0].Value.ToString(), dgvKala.CurrentRow.Cells[4].Value.ToString(), dgvKala.CurrentRow.Cells[5].Value.ToString(), dgvKala.CurrentRow.Cells[6].Value.ToString(), dgvKala.CurrentRow.Cells[11].Value.ToString(), dgvKala.CurrentRow.Cells[12].Value.ToString());
                this.Close();
            }
            if (label1.Text == "ویرایش فاکتور خرید")
            {
                frmKharidEdit1 ffactor = (frmKharidEdit1)Application.OpenForms["frmKharidEdit1"];
                ffactor.GetKalaInfo(dgvKala.CurrentRow.Cells[0].Value.ToString(), dgvKala.CurrentRow.Cells[4].Value.ToString(), dgvKala.CurrentRow.Cells[5].Value.ToString(), dgvKala.CurrentRow.Cells[11].Value.ToString(), dgvKala.CurrentRow.Cells[12].Value.ToString());
                this.Close();
            }
            if (label1.Text == "سفارش")
            {
                frmOrder ffactor = (frmOrder)Application.OpenForms["frmOrder"];
                ffactor.GetKalaInfo(dgvKala.CurrentRow.Cells[0].Value.ToString(), dgvKala.CurrentRow.Cells[4].Value.ToString());
                this.Close();
            }
            //catch (Exception)
            //{

            //}
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            new frmKambood().ShowDialog();
        }

    
        private void buttonX1_Click(object sender, EventArgs e)
        {
            StiReport Report = new StiReport();
            Report.Load("Report/AllBarcode.mrt");
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["BarCode"] = dgvKala.CurrentRow.Cells[12].Value.ToString();
            Report.ShowWithRibbonGUI();
            //frmBarCode frm = new frmBarCode();
            //frm.textBox1.Text = dgvKala.CurrentRow.Cells[12].Value.ToString();
            //frm.ShowDialog();
        }

        private void dgvKala_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex != this.dgvKala.NewRowIndex || e.ColumnIndex == 6 && e.RowIndex != this.dgvKala.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }

        }

        private void txtBarCode_TextChanged(object sender, EventArgs e)
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.IdGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and BarCode Like '%' + @S +'%' and  kala.id='" + idForoshgah + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtBarCode.Text.Replace(" ", "") + "%");
            adp.Fill(ds, "Kala");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Kala";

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
            dgvKala.Columns[0].Width = 80;
            dgvKala.Columns[7].Width = 80;
            dgvKala.Columns[9].Width = 65;
            dgvKala.Columns[10].Width = 65;
            dgvKala.Columns[8].Width = 115;
            dgvKala.Columns[11].Width = 115;
            dgvKala.Columns[4].Width = 120;
            dgvKala.Columns[13].Visible = false;
            //dgvKala.Columns[14].Visible = false;
        }

        private void txtTedad_TextChanged(object sender, EventArgs e)
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdKala,NameGrooh,NameGrooh1,NameGrooh2,NameKala,GeymatKharid,GeymatFroosh,Vahed,Tedad,Vrod,Khroj,MojodiKol,BarCode,Kala.IdGrooh from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and MojodiKol='" + txtTedad.Text + "' and  kala.id='" + idForoshgah + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtTedad.Text + "%");
            adp.Fill(ds, "Kala");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Kala";

            dgvKala.Columns[0].HeaderText = "کد کالا";
            dgvKala.Columns[1].HeaderText = "گروه کالا";
            dgvKala.Columns[2].HeaderText = "زیر گروه ";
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
            dgvKala.Columns[0].Width = 80;
            dgvKala.Columns[7].Width = 80;
            dgvKala.Columns[9].Width = 65;
            dgvKala.Columns[10].Width = 65;
            dgvKala.Columns[8].Width = 115;
            dgvKala.Columns[11].Width = 115;
            dgvKala.Columns[4].Width = 120;
            dgvKala.Columns[13].Visible = false;
            //dgvKala.Columns[14].Visible = false;

            if (txtTedad.Text == "")
            {
                Display();
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListKala" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");
                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }
            StiReport Report = new StiReport();
            Report.Load("Report/rptKala.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListKala" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptKala.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListKala" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptKala.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
            file += "docx";
            Report.ExportDocument(StiExportFormat.Word2007, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void buttonItem1_Click(object sender, EventArgs e)
        {
            StiReport Report = new StiReport();
            Report.Load("Report/rptBarCode.mrt");
            Report.Compile();
            Report["BarCode"] = dgvKala.CurrentRow.Cells[12].Value.ToString();
            Report.ShowWithRibbonGUI();
        }

        private void buttonItem2_Click(object sender, EventArgs e)
        {
            StiReport Report = new StiReport();
            Report.Load("Report/AllBarcode.mrt");
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["BarCode"] = dgvKala.CurrentRow.Cells[12].Value.ToString();
            Report.ShowWithRibbonGUI();
        }
    }
}
