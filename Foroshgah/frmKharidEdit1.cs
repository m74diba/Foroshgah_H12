using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using System.IO;
using DevComponents.DotNetBar;
namespace Foroshgah
{
    public partial class frmKharidEdit1 : Office2007Form
    {
        internal void LoadOrders(String Id)
        {
            txtCodeFactor.Text = Id;
        }
        public frmKharidEdit1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        public void GetKalaInfo(string Id, string name, string price, string Tedad, string Barcode)
        {
            txtNameKala.Text = name;
            txtGeymat.Text = price;
            txtIdKala.Text = Id;
            txtTedad.Text = "1";
            lblTedad.Text = Tedad;
            //txtBarCode.Text = Barcode;
        }
        public void GetMoshtari(string Idm, string namem, string Mobilem, string Bed, string Bes)
        {
            txtIdMoshtari.Text = Idm;
            txtNameMoshtari.Text = namem;
            txtMobile.Text = Mobilem;
            lblBed.Text = Bed;
            lblBes.Text = Bes;
        }

        DataSet Display(string CodeFactor)
        {
            SqlDataAdapter da = new SqlDataAdapter("select CodeFactor,TarikhFactor,FactorKharid.IdMoshtari,NameMoshtari,Mobile,MablaghFactor,MaliyatKharid,HazinehFactor,TakhfifFactor,JameFactor,Tozih,Darsad,PayWay,Paid,Mandeh  from FactorKharid,Moshtari where FactorKharid.idMoshtari=Moshtari.idMoshtari and FactorKharid.id=Moshtari.id and FactorKharid.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorKharid");
            con.Close();
            return ds;
        }

        //****************************************
        public DataTable dt_Kala;
        public DataTable createTable_Old()
        {
            dt_Kala = new DataTable();
            DataColumn idKala = new DataColumn("idKala", typeof(Int64));
            dt_Kala.Columns.Add(idKala);

            DataColumn NameKala = new DataColumn("NameKala", typeof(string));
            dt_Kala.Columns.Add(NameKala);

            DataColumn GeymatKharid = new DataColumn("GeymatKharid", typeof(Int64));
            dt_Kala.Columns.Add(GeymatKharid);

            DataColumn Tedad = new DataColumn("Tedad", typeof(Int64));
            dt_Kala.Columns.Add(Tedad);

            DataColumn GeymatKol = new DataColumn("GeymatKol", typeof(Int64));
            dt_Kala.Columns.Add(GeymatKol);

            DataColumn Bargashti = new DataColumn("Bargashti", typeof(Int64));
            dt_Kala.Columns.Add(Bargashti);

            return dt_Kala;
        }
        DataSet DisplayKala_Old(string CodeFactor)
        {
            if (dt_Kala == null)
            {
                createTable_Old();
            }
            dt_Kala.Rows.Clear();
            SqlDataAdapter da = new SqlDataAdapter("select FactorKharidSub.IdKala,NameKala,FactorKharidSub.GeymatKharid,FactorKharidSub.Tedad,GeymatKol,Bargashti  from FactorKharidSub,Kala where FactorKharidSub.idKala=Kala.idKala and FactorKharidSub.id=Kala.id and FactorKharidSub.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds1 = new DataSet();
            da.Fill(ds1, "FactorKharidSub");
            //------------------------------------
            DataTable dt = new DataTable();

            if (ds1.Tables["FactorKharidSub"].Rows.Count == 0)
            {
                return null;
            }
            for (int i = 0; i < ds1.Tables["FactorKharidSub"].Rows.Count; i++)
            {
                DataRow dr1 = dt_Kala.NewRow();
                dr1["IdKala"] = ds1.Tables["FactorKharidSub"].Rows[i][0];
                dr1["NameKala"] = ds1.Tables["FactorKharidSub"].Rows[i][1].ToString();
                dr1["GeymatKharid"] = ds1.Tables["FactorKharidSub"].Rows[i][2];
                dr1["Tedad"] = ds1.Tables["FactorKharidSub"].Rows[i][3];
                dr1["GeymatKol"] = ds1.Tables["FactorKharidSub"].Rows[i][4];
                dr1["Bargashti"] = ds1.Tables["FactorKharidSub"].Rows[i][5];

                dt_Kala.Rows.Add(dr1);
            }
            dgvFactor_Old.DataSource = null;
            dgvFactor_Old.DataSource = dt_Kala.DefaultView;
            con.Close();
            return ds1;
        }
        //****************************************
        public DataTable dt_order_purch;
        public DataTable createTable()
        {

            dt_order_purch = new DataTable();
            DataColumn idKala = new DataColumn("idKala", typeof(Int64));
            dt_order_purch.Columns.Add(idKala);

            DataColumn NameKala = new DataColumn("NameKala", typeof(string));
            dt_order_purch.Columns.Add(NameKala);

            DataColumn GeymatKharid = new DataColumn("GeymatKharid", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatKharid);

            DataColumn Tedad = new DataColumn("Tedad", typeof(Int64));
            dt_order_purch.Columns.Add(Tedad);

            DataColumn GeymatKol = new DataColumn("GeymatKol", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatKol);

            DataColumn Bargashti = new DataColumn("Bargashti", typeof(Int64));
            dt_order_purch.Columns.Add(Bargashti);

            return dt_order_purch;
        }
        DataSet DisplayKala(string CodeFactor)
        {

            if (dt_order_purch == null)
            {
                createTable();

            }

            dt_order_purch.Rows.Clear();
            //dgv.Rows.Clear();
            SqlDataAdapter da = new SqlDataAdapter("select FactorKharidSub.IdKala,NameKala,FactorKharidSub.GeymatKharid,FactorKharidSub.Tedad,GeymatKol,Bargashti  from FactorKharidSub,Kala where FactorKharidSub.idKala=Kala.idKala and FactorKharidSub.id=Kala.id and FactorKharidSub.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorKharidSub");
            //------------------------------------
            DataTable dt = new DataTable();

            if (ds.Tables["FactorKharidSub"].Rows.Count == 0)
            {
                return null;
            }
            for (int i = 0; i < ds.Tables["FactorKharidSub"].Rows.Count; i++)
            {
                DataRow dr = dt_order_purch.NewRow();
                dr["IdKala"] = ds.Tables["FactorKharidSub"].Rows[i][0];
                dr["NameKala"] = ds.Tables["FactorKharidSub"].Rows[i][1].ToString();
                dr["GeymatKharid"] = ds.Tables["FactorKharidSub"].Rows[i][2];
                dr["Tedad"] = ds.Tables["FactorKharidSub"].Rows[i][3];
                dr["GeymatKol"] = ds.Tables["FactorKharidSub"].Rows[i][4];
                dr["Bargashti"] = ds.Tables["FactorKharidSub"].Rows[i][5];

                dt_order_purch.Rows.Add(dr);
            }
            dgvFactor.DataSource = null;
            dgvFactor.DataSource = dt_order_purch.DefaultView;
            con.Close();
            return ds;
        }
        void Header()
        {
            dgvFactor.Columns[0].HeaderText = "کد کالا";
            dgvFactor.Columns[1].HeaderText = "نام کالا";
            dgvFactor.Columns[2].HeaderText = "قیمت خرید";
            dgvFactor.Columns[3].HeaderText = "تعداد";
            dgvFactor.Columns[4].HeaderText = "قیمت کل خرید";
            dgvFactor.Columns[5].HeaderText = "برگشتی";
            dgvFactor.Columns[1].Width = 200;
            dgvFactor.Columns[4].Width = 120;
            dgvFactor.Columns[3].Width = 80;
            dgvFactor.Columns[0].Width = 80;
        }

        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmKharidEdit1_Load(object sender, EventArgs e)
        {
            try
            {
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));

                dblKharid.MaxValue = 100;

                var ds = Display(txtCodeFactor.Text);
                txtCodeFactor.Text = ds.Tables[0].Rows[0]["CodeFactor"].ToString();
                mskTarikh.Text = ds.Tables[0].Rows[0]["TarikhFactor"].ToString();
                txtIdMoshtari.Text = ds.Tables[0].Rows[0]["IdMoshtari"].ToString();
                txtNameMoshtari.Text = ds.Tables[0].Rows[0]["NameMoshtari"].ToString();
                txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                txtJameFactor.Text = ds.Tables[0].Rows[0]["MablaghFactor"].ToString();
                txtMaliyat.Text = ds.Tables[0].Rows[0]["MaliyatKharid"].ToString();
                txtHazineh.Text = ds.Tables[0].Rows[0]["HazinehFactor"].ToString();
                txtTakhfif.Text = ds.Tables[0].Rows[0]["TakhfifFactor"].ToString();
                txtJameKol.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                dblKharid.Text = ds.Tables[0].Rows[0]["Darsad"].ToString();
                txtTozih.Text = ds.Tables[0].Rows[0]["Tozih"].ToString();

                cmbPayWay.Text = ds.Tables[0].Rows[0]["PayWay"].ToString();
                txtPaid.Text = ds.Tables[0].Rows[0]["Paid"].ToString();
                txtMandeh.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
                txtMandehOld.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
                txtJameKolCash.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                txtJameKolDebit.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                //************************************************

                if (cmbPayWay.Text == "نقد")
                {
                    superTabControl1.SelectedTab = superTabItem1;
                    btnSanad.Enabled = false;
                }
                if (cmbPayWay.Text == "نسیه")
                {
                    superTabItem1.Visible = false;
                    superTabControl1.SelectedTab = superTabItem2;
                }

            }
            catch (Exception)
            {

            }
            if (AccessLevel.ADFKH == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        private void txtCodeFactor_ValueChanged(object sender, EventArgs e)
        {
            dgvFactor.Columns.Clear();
            if (dt_order_purch == null)
            {
                DataTable table = createTable();
            }
            DisplayKala(txtCodeFactor.Text);
            Header();
            //**************************
            dgvFactor_Old.Columns.Clear();
            if (dt_Kala == null)
            {
                DataTable table = createTable_Old();
            }
            DisplayKala_Old(txtCodeFactor.Text);
            Header();
        }
        void Add()
        {
            if (txtIdKala.Text == "")
            {
                MessageBox.Show("کد کالا وارد نشده است");
                return;
            }
            SqlDataReader drKala;
            cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select * from Kala where IdKala=@S";
            cmd.Parameters.AddWithValue("@S", txtIdKala.Text);
            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            drKala = cmd.ExecuteReader();
            if (drKala.Read()) { drKala.Close(); }
            else
            {
                txtIdKala.Focus();
                MessageBox.Show("کالایی با این کد در انبار وجود ندارد.");
                drKala.Close(); return;
            }
            con.Close(); drKala.Close();
            //*************************
            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                if (dgvFactor.Rows[i].Cells[0].Value.ToString() == txtIdKala.Text)
                {
                    MessageBox.Show("این کالا قبلا افزوده شده است");
                    return;
                }
            }
            if (txtTedad.Text == "")
            {
                MessageBox.Show("تعداد کالا وارد نشده است");
                return;
            }
            if (txtGeymat.Text == "")
            {
                MessageBox.Show("قیمت کالا وارد نشده است");
                return;
            }

            if (txtNameKala.Text == "")
            {
                MessageBox.Show("نام کالا وارد نشده است");
                return;
            }
            if (txtHazineh.Text == "")
            {
                txtHazineh.Text = "0";
            }
            if (txtTakhfif.Text == "")
            {
                txtTakhfif.Text = "0";
            }
            if (txtMaliyat.Text == "")
            {
                txtMaliyat.Text = "0";
            }

            if (dt_order_purch == null)
            {
                createTable();
            }
            DataRow dr = dt_order_purch.NewRow();

            dr["IdKala"] = txtIdKala.Text;
            dr["NameKala"] = txtNameKala.Text;
            dr["GeymatKharid"] = txtGeymat.Text.Replace(",", "");
            dr["Tedad"] = txtTedad.Text;

            Int64 GeymatKol = Convert.ToInt64(txtGeymat.Text.Replace(",", "")) * Convert.ToInt64(txtTedad.Text);
            dr["GeymatKol"] = GeymatKol;
            dr["Bargashti"] = 0;

            dt_order_purch.Rows.Add(dr);
            dgvFactor.DataSource = dt_order_purch.DefaultView;
            //******************************
            txtIdKala.Text = "";
            txtNameKala.Text = "";
            txtGeymat.Text = "0";
            txtTedad.Text = "1";
            lblTedad.Text = "0";
            txtBarCode.Text = "";

            Int64 JameKolfactor = 0;
            Int64 JameKalaha = 0;
            Int64 Maliyat = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                JameKalaha += (Convert.ToInt64(dgvFactor.Rows[i].Cells[2].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value));
            }
            txtJameFactor.Text = JameKalaha.ToString();
            Maliyat = Convert.ToInt64(JameKalaha * dblKharid.Value) / 100;
            txtMaliyat.Text = Convert.ToString(Maliyat);

            JameKolfactor = Convert.ToInt64((JameKalaha + Maliyat + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
            txtJameKol.Text = Convert.ToString(JameKolfactor);
            txtJameKolCash.Text = Convert.ToString(JameKolfactor);
            txtJameKolDebit.Text = Convert.ToString(JameKolfactor);

            Mandeh1();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add();
        }
        void Mandeh1()
        {
            if (txtJameKol.Text == "")
            {
                txtJameKol.Text = "0";
            }
            if (txtPaid.Text == "")
            {
                txtPaid.Text = "0";
            }

            Int64 Paid = 0;
            if (!string.IsNullOrEmpty(txtPaid.Text))
            {
                txtPaid.Text = string.Format("{0:n0}", Convert.ToInt64(txtPaid.Text.Replace(",", "")));
                txtPaid.Select(txtPaid.TextLength, 0);
                Paid = Convert.ToInt64(txtPaid.Text.Replace(",", ""));
            }
            //**************************************
            try
            {
                if (Convert.ToInt64(txtPaid.Text.Replace(",", "")) > Convert.ToInt64(txtJameKol.Text.Replace(",", "")))
                {
                    //MessageBox.Show("مبلغ پرداختی نمی تواند بیش از مبلغ فاکتور باشد");
                    txtPaid.Text = "0";
                    return;
                }
                Int64 JameKol = 0;
                JameKol = Convert.ToInt64(txtJameKol.Text.Replace(",", ""));
                Int64 Mandeh = JameKol - Paid;
                txtMandeh.Text = Convert.ToString(Mandeh);
            }
            catch { }
        }
        void Delete()
        {
            if (dgvFactor.Rows.Count == 0)
            {
                MessageBox.Show("کالایی انتخاب نشده است");
                return;
            }
            else
            {
                Int64 JameKalaha = 0;
                Int64 Maliyat = 0;

                JameKalaha = Convert.ToInt64(dgvFactor.CurrentRow.Cells[4].Value);
                txtJameFactor.Text = Convert.ToString(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) - JameKalaha);

                txtJameKol.Text = Convert.ToString(Convert.ToInt64(txtJameKol.Text.Replace(",", "")) - JameKalaha - Convert.ToInt64(txtMaliyat.Text.Replace(",", "")));

                Maliyat = Convert.ToInt64(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) * dblKharid.Value) / 100;
                txtMaliyat.Text = Convert.ToString(Maliyat);

                txtJameKol.Text = Convert.ToString((Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) + Convert.ToInt64(txtMaliyat.Text.Replace(",", "")) + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
                txtJameKolCash.Text = Convert.ToString((Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) + Convert.ToInt64(txtMaliyat.Text.Replace(",", "")) + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
                txtJameKolDebit.Text = Convert.ToString((Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) + Convert.ToInt64(txtMaliyat.Text.Replace(",", "")) + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));

                dgvFactor.Rows.RemoveAt(dgvFactor.CurrentRow.Index);
            }
            if (dgvFactor.Rows.Count == 0)
            {
                txtJameFactor.Text = "0";
                txtJameKol.Text = "0";
                txtJameKolCash.Text = "0";
                txtJameKolDebit.Text = "0";
                txtMaliyat.Text = "0";
                txtPaid.Text = "0";
                txtMandeh.Text = "0";
            }
            Mandeh1();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete();
        }
        void Print()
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
                StiReport Report = new StiReport();
                Report.Load("Report/rptFactorKharid.mrt");
                Report.Dictionary.Databases.Clear();
                Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                Report.Compile();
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
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Print();
        }

        private void txtIdMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "ویرایش فاکتور خرید";
            frm.ShowDialog();
        }

        private void txtIdKala_DoubleClick(object sender, EventArgs e)
        {
            frmListKala frm = new frmListKala();
            frm.label1.Text = "ویرایش فاکتور خرید";
            frm.ShowDialog();
        }

        private void dgvFactor_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                txtIdKala.Text = dgvFactor[0, dgvFactor.CurrentRow.Index].Value.ToString();
                txtNameKala.Text = dgvFactor[1, dgvFactor.CurrentRow.Index].Value.ToString();
                txtGeymat.Text = dgvFactor[2, dgvFactor.CurrentRow.Index].Value.ToString();
                txtTedad.Text = dgvFactor[3, dgvFactor.CurrentRow.Index].Value.ToString();
            }
            catch (Exception)
            {

            }
        }

        private void btnEditKala_Click(object sender, EventArgs e)
        {
            dgvFactor.CurrentRow.Cells[0].Value = txtIdKala.Text;
            dgvFactor.CurrentRow.Cells[1].Value = txtNameKala.Text;
            dgvFactor.CurrentRow.Cells[2].Value = txtGeymat.Text.Replace(",", "");
            dgvFactor.CurrentRow.Cells[3].Value = txtTedad.Text;
            Int64 GeymatKol = Convert.ToInt64(txtGeymat.Text.Replace(",", "")) * Convert.ToInt64(txtTedad.Text);
            dgvFactor.CurrentRow.Cells[4].Value = GeymatKol.ToString();

            Int64 JameKolfactor = 0;
            Int64 JameKalaha = 0;
            Int64 Maliyat = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                JameKalaha += (Convert.ToInt64(dgvFactor.Rows[i].Cells[2].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value));
            }
            txtJameFactor.Text = JameKalaha.ToString();
            Maliyat = Convert.ToInt64(JameKalaha * dblKharid.Value) / 100;
            txtMaliyat.Text = Convert.ToString(Maliyat);

            JameKolfactor = Convert.ToInt64((JameKalaha + Maliyat + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
            txtJameKol.Text = Convert.ToString(JameKolfactor);
            txtJameKolCash.Text = Convert.ToString(JameKolfactor);
            txtJameKolDebit.Text = Convert.ToString(JameKolfactor);

            Mandeh1();
        }

        private void dgvFactor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 4 && e.RowIndex != this.dgvFactor.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void frmKharidEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                if (txtNameMoshtari.Text == "")
                {
                    MessageBox.Show("مشتری انتخاب نشده است");
                    return;
                }
                if (dgvFactor.RowCount == 1)
                {
                    MessageBox.Show("کالایی به فاکتور افزوده نشده است");
                    return;
                }
                Save();
            }
            if (e.KeyCode == Keys.F4)
            {
                Sanad();
            }
            if (e.KeyCode == Keys.F5)
            {
                //  MohasebeNahayi();
            }
            if (e.KeyCode == Keys.F9)
            {
                Delete();
            }
            if (e.KeyCode == Keys.F10)
            {
                Print();
            }
            if (e.KeyCode == Keys.F12)
            {
                //Clear();
            }
            if (e.KeyCode == Keys.Enter)
            {
                Add();
            }
        }
        void Sanad()
        {
            try
            {
                if (cmbPayWay.SelectedIndex == 0)
                {
                    frmCHKP frm = new frmCHKP(dt, bs.Position);
                    frm.txtTozih.Text = "پرداخت  مبلغ فاکتور خرید به صورت چک به شماره فاکتور" + txtCodeFactor.Text;
                    frm.txtIdMoshtari.Text = txtIdMoshtari.Text;
                    frm.txtNameMoshtari.Text = txtNameMoshtari.Text;
                    frm.txtMablagh.Text = txtJameKol.Text;
                    frm.mskTarikh.Text = mskTarikh.Text;
                    frm.txtCodeFactor.Text = txtCodeFactor.Text;
                    frm.lblState.Text = "2";
                    frm.ShowDialog();
                }
                if (cmbPayWay.SelectedIndex == 1)
                {
                    frmCHKP frm = new frmCHKP(dt, bs.Position);
                    frm.txtTozih.Text = "پرداخت مانده مبلغ فاکتور خرید به صورت چک به شماره فاکتور" + txtCodeFactor.Text;
                    frm.txtIdMoshtari.Text = txtIdMoshtari.Text;
                    frm.txtNameMoshtari.Text = txtNameMoshtari.Text;
                    frm.txtMablagh.Text = txtMandeh.Text;
                    frm.mskTarikh.Text = mskTarikh.Text;
                    frm.txtCodeFactor.Text = txtCodeFactor.Text;
                    frm.lblState.Text = "2";
                    frm.ShowDialog();
                }
            }
            catch (Exception)
            {

            }
        }
        public void GetMandeh(string NewPaid, string NewMandeh)
        {
            txtPaid.Text = NewPaid;
            txtMandeh.Text = NewMandeh;
            try
            {
                if (txtMandeh.Text == "0")
                    btnSanad.Enabled = false;
                if (txtMandeh.Text != "0")
                    btnSanad.Enabled = true;
            }
            catch { }
        }
        private void btnSanad_Click(object sender, EventArgs e)
        {
            Sanad();
        }

        private void buttonX5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void Save()
        {
            SqlDataReader drMoshtari;
            cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select * from Moshtari where idMoshtari=@S";
            cmd.Parameters.AddWithValue("@S", txtIdMoshtari.Text);
            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            drMoshtari = cmd.ExecuteReader();
            if (drMoshtari.Read()) { drMoshtari.Close(); }
            else
            {
                txtIdMoshtari.Focus();
                MessageBox.Show("مشتری با این کد در لیست اشخاص وجود ندارد. امکان ویرایش فاکتور وجود ندارد");
                drMoshtari.Close(); return;
            }
            con.Close(); drMoshtari.Close();
            //***************************************
            if (txtCodeFactor.Text == "")
            {
                MessageBox.Show("کد فاکتور وارد نشده است");
                return;
            }
            con.Close();

            string DeleteFactorKharid = "delete [FactorKharid]  where  codefactor=" + txtCodeFactor.Text;
            SqlCommand com2 = new SqlCommand(DeleteFactorKharid, con);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            com2.ExecuteNonQuery();
            con.Close();

            string DeleteSub = "delete [FactorKharidSub]  where  codefactor=" + txtCodeFactor.Text;
            SqlCommand comSub = new SqlCommand(DeleteSub, con);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            comSub.ExecuteNonQuery();
            con.Close();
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
                MessageBox.Show("این کد فاکتور قبلا استفاده شده است");
                con.Close();
                return;
            }
            con.Close();

            try
            {
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into FactorKharid (CodeFactor,TarikhFactor,IdMoshtari,MablaghFactor,MaliyatKharid,HazinehFactor,TakhfifFactor,JameFactor,Tozih,Darsad,PayWay,Paid,Mandeh,id) values (@CodeFactor,@TarikhFactor,@IdMoshtari,@MablaghFactor,@MaliyatKharid,@HazinehFactor,@TakhfifFactor,@JameFactor,@Tozih,@Darsad,@PayWay,@Paid,@Mandeh,@id)";
                cmd.Parameters.AddWithValue("@CodeFactor", txtCodeFactor.Text);
                cmd.Parameters.AddWithValue("@TarikhFactor", mskTarikh.Text);
                cmd.Parameters.AddWithValue("@IdMoshtari", txtIdMoshtari.Text);
                cmd.Parameters.AddWithValue("@MablaghFactor", Convert.ToInt64(txtJameFactor.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@MaliyatKharid", Convert.ToInt64(txtMaliyat.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@HazinehFactor", Convert.ToInt64(txtHazineh.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@TakhfifFactor", Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@JameFactor", Convert.ToInt64(txtJameKol.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@Tozih", txtTozih.Text);
                cmd.Parameters.AddWithValue("@Darsad", dblKharid.Text);
                cmd.Parameters.AddWithValue("@PayWay", cmbPayWay.Text);
                if (cmbPayWay.SelectedIndex == 0)//Chash
                {
                    btnSanad.Enabled = false;
                    cmd.Parameters.AddWithValue("@Paid", 0);
                    cmd.Parameters.AddWithValue("@Mandeh", 0);
                }
                if (cmbPayWay.SelectedIndex == 1)//Debit
                {
                    btnSanad.Enabled = true;
                    if (txtMandeh.Text == "") { txtMandeh.Text = "0"; }
                    if (txtPaid.Text == "") { txtPaid.Text = "0"; }
                    cmd.Parameters.AddWithValue("@Paid", Convert.ToInt64(txtPaid.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Mandeh", Convert.ToInt64(txtMandeh.Text.Replace(",", "")));
                }
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));

                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                //****************بازگشت انبار به حالت قبل از ثبت فاکتور***************
                for (int j = 0; j < dgvFactor_Old.Rows.Count; j++)
                {
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }

                    SqlCommand sqlcmd_Old = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'", con);
                    string TedadKala_Old = Convert.ToString(sqlcmd_Old.ExecuteScalar());//موجودی کل
                    Int64 Kharid_Old = Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[3].Value);//تعداد خرید
                    Int64 MojodiNew_Old = Int64.Parse(TedadKala_Old) - Kharid_Old;//موجودی جدید

                    SqlCommand cmdVrod_Old = new SqlCommand("select Vrod from Kala where idKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'", con);
                    string Vrod_Old = Convert.ToString(cmdVrod_Old.ExecuteScalar());//ورودی فعلی در انبار
                    Int64 VrodiJadid_Old = Int64.Parse(Vrod_Old) - Kharid_Old;//تعداد ورودی کل جدید

                    string updatequery_Old = "update Kala set MojodiKol ='" + MojodiNew_Old + "',Vrod='" + VrodiJadid_Old + "' where IdKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'";
                    SqlCommand com_Old = new SqlCommand(updatequery_Old, con);
                    com_Old.ExecuteNonQuery();
                }

                for (int i = 0; i < dgvFactor.Rows.Count; i++)
                {
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "insert into FactorKharidSub (CodeFactor,IdKala,GeymatKharid,Tedad,GeymatKol,Bargashti,id) values (@CodeFactor,@IdKala,@GeymatKharid,@Tedad,@GeymatKol,@Bargashti,@id)";
                    cmd.Parameters.AddWithValue("@CodeFactor", txtCodeFactor.Text);
                    cmd.Parameters.AddWithValue("@IdKala", Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value));
                    cmd.Parameters.AddWithValue("@GeymatKharid", Convert.ToInt64(dgvFactor.Rows[i].Cells[2].Value));
                    cmd.Parameters.AddWithValue("@Tedad", Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value));
                    cmd.Parameters.AddWithValue("@GeymatKol", Convert.ToInt64(dgvFactor.Rows[i].Cells[4].Value));
                    if (dgvFactor.Rows[i].Cells[5].Value.ToString() == "")
                        cmd.Parameters.AddWithValue("@Bargashti", 0);
                    else
                        cmd.Parameters.AddWithValue("@Bargashti", Convert.ToInt64(dgvFactor.Rows[i].Cells[5].Value));

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();

                    SqlCommand sqlcmd = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'", con);
                    string TedadKala = Convert.ToString(sqlcmd.ExecuteScalar());//موجودی کل
                    Int64 Kharid = Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value);//تعداد خرید
                    Int64 MojodiNew = Int64.Parse(TedadKala) + Kharid;//موجودی جدید

                    SqlCommand cmdVrod = new SqlCommand("select Vrod from Kala where idKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'", con);
                    string Vrod = Convert.ToString(cmdVrod.ExecuteScalar());//ورودی فعلی در انبار
                    Int64 VrodiJadid = Int64.Parse(Vrod) + Kharid;//تعداد ورودی کل جدید

                    string updatequery = "update Kala set MojodiKol ='" + MojodiNew + "',Vrod='" + VrodiJadid + "' where IdKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'";
                    SqlCommand com = new SqlCommand(updatequery, con);
                    com.ExecuteNonQuery();
                    con.Close();
                }

                var ds = Display(txtCodeFactor.Text);
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
                txtCodeFactor.Text = ds.Tables[0].Rows[0]["CodeFactor"].ToString();
                mskTarikh.Text = ds.Tables[0].Rows[0]["TarikhFactor"].ToString();
                txtIdMoshtari.Text = ds.Tables[0].Rows[0]["IdMoshtari"].ToString();
                txtNameMoshtari.Text = ds.Tables[0].Rows[0]["NameMoshtari"].ToString();
                txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                txtJameFactor.Text = ds.Tables[0].Rows[0]["MablaghFactor"].ToString();
                txtMaliyat.Text = ds.Tables[0].Rows[0]["MaliyatKharid"].ToString();
                txtHazineh.Text = ds.Tables[0].Rows[0]["HazinehFactor"].ToString();
                txtTakhfif.Text = ds.Tables[0].Rows[0]["TakhfifFactor"].ToString();
                txtJameKol.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                dblKharid.Text = ds.Tables[0].Rows[0]["Darsad"].ToString();
                txtTozih.Text = ds.Tables[0].Rows[0]["Tozih"].ToString();

                cmbPayWay.Text = ds.Tables[0].Rows[0]["PayWay"].ToString();
                txtPaid.Text = ds.Tables[0].Rows[0]["Paid"].ToString();
                txtMandeh.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlPayWay = new SqlCommand("select PayWay from FactorKharid where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
                string PayWay = Convert.ToString(sqlPayWay.ExecuteScalar());

                Int64 MandehOld = Convert.ToInt64(txtMandehOld.Text.Replace(",", ""));//مانده قبلی
                Int64 MandehNew = Convert.ToInt64(txtMandeh.Text.Replace(",", ""));//مانده جدید

                if (PayWay == "نسیه")
                {
                    if (MandehOld > MandehNew)
                        DebitDelete();

                    if (MandehOld < MandehNew)
                        DebitAdd();
                }
                txtMandehOld.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
                txtJameKolCash.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                txtJameKolDebit.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();

                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                btnSave.Enabled = false;
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("کالایی به فاکتور افزوده نشده است");
                return;
            }
            Save();

            txtIdKala.Text = "";
            txtNameKala.Text = "";
            txtGeymat.Text = "0";
            txtTedad.Text = "1";
            lblTedad.Text = "0";
            txtBarCode.Text = "";
        }

        void DebitDelete()
        {
            //try
            //{
            string Bedehkar;
            string Bestankar;
            Int64 MandehOld = 0;
            Int64 MandehNew = 0;
            Int64 MablaghVariz = 0;
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            };
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری

            MandehOld = Convert.ToInt64(txtMandehOld.Text.Replace(",", ""));
            MandehNew = Convert.ToInt64(txtMandeh.Text.Replace(",", ""));

            if (MandehOld > MandehNew)
                MablaghVariz = MandehOld - MandehNew;

            if (MandehOld < MandehNew)
                MablaghVariz = MandehNew - MandehOld;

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
                // MessageBox.Show("1اطلاعات ذخیره شد");
                return;
            }
            else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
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
                // MessageBox.Show("اطلاعات ذخیره شد2");
                return;
            }
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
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
                //MessageBox.Show("3اطلاعات ذخیره شد");
                return;
            }
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BedehkarNew = MablaghVariz + Int64.Parse(Bedehkar);
                string updateBestankar = "update Moshtari set Bestankar ='" + 0 + "',Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                //MessageBox.Show("اطلاعات ذخیره شد4");
                return;
            }
        }
        void DebitAdd()
        {
            //try
            //{
            string Bedehkar;
            string Bestankar;
            Int64 MablaghVariz;
            Int64 MandehOld;
            Int64 MandehNew;
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            };
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری

            MandehOld = Convert.ToInt64(txtMandehOld.Text.Replace(",", ""));
            MandehNew = Convert.ToInt64(txtMandeh.Text.Replace(",", ""));

            MablaghVariz = MandehNew - MandehOld;

            //*********محاسبات بستانکاری**************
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
                return;
            }
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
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
            else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = MablaghVariz + Int64.Parse(Bestankar);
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
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BedehkarNew = Int64.Parse(Bedehkar) - MablaghVariz;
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
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BestankarNew = MablaghVariz - Int64.Parse(Bedehkar);
                string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "',Bedehkar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBestankar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                return;
            }
        }

        private void txtGeymat_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeymat.Text))
            {
                txtGeymat.Text = string.Format("{0:n0}", Convert.ToInt64(txtGeymat.Text.Replace(",", "")));
                txtGeymat.Select(txtGeymat.TextLength, 0);
            }
        }

        private void txtJameFactor_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameFactor.Text))
            {
                txtJameFactor.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameFactor.Text.Replace(",", "")));
                txtJameFactor.Select(txtJameFactor.TextLength, 0);
            }
        }

        private void dblKharid_ValueChanged(object sender, EventArgs e)
        {
            Int64 Maliyat = 0;
            Maliyat = Convert.ToInt64(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) * dblKharid.Value) / 100;
            txtMaliyat.Text = Convert.ToString(Maliyat);
        }

        private void txtMaliyat_TextChanged(object sender, EventArgs e)
        {
            if (txtJameFactor.Text == "")
            {
                txtJameFactor.Text = "0";
            }
            if (txtMaliyat.Text == "")
            {
                txtMaliyat.Text = "0";
            }
            if (txtTakhfif.Text == "")
            {
                txtTakhfif.Text = "0";
            }
            if (txtHazineh.Text == "")
            {
                txtHazineh.Text = "0";
            }

            Int64 Maliyat = 0;
            if (!string.IsNullOrEmpty(txtMaliyat.Text))
            {
                txtMaliyat.Text = string.Format("{0:n0}", Convert.ToInt64(txtMaliyat.Text.Replace(",", "")));
                txtMaliyat.Select(txtMaliyat.TextLength, 0);

                Maliyat = Convert.ToInt64(txtMaliyat.Text.Replace(",", ""));
            }
            //**************************************
            try
            {
                Int64 JameFactor = 0;
                Int64 Takhfif = 0;
                Int64 Hazineh = 0;

                JameFactor = Convert.ToInt64(txtJameFactor.Text.Replace(",", ""));
                Takhfif = Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));
                Hazineh = Convert.ToInt64(txtHazineh.Text.Replace(",", ""));

                Int64 JameKolfactor = (JameFactor + Maliyat + Hazineh) - Takhfif;
                txtJameKol.Text = Convert.ToString(JameKolfactor);
                txtJameKolCash.Text = Convert.ToString(JameKolfactor);
                txtJameKolDebit.Text = Convert.ToString(JameKolfactor);
            }
            catch { }

            Mandeh1();
        }

        private void txtHazineh_TextChanged(object sender, EventArgs e)
        {
            if (txtJameFactor.Text == "")
            {
                txtJameFactor.Text = "0";
            }
            if (txtMaliyat.Text == "")
            {
                txtMaliyat.Text = "0";
            }
            if (txtTakhfif.Text == "")
            {
                txtTakhfif.Text = "0";
            }
            if (txtHazineh.Text == "")
            {
                txtHazineh.Text = "0";
            }

            Int64 Hazineh = 0;
            if (!string.IsNullOrEmpty(txtHazineh.Text))
            {
                txtHazineh.Text = string.Format("{0:n0}", Convert.ToInt64(txtHazineh.Text.Replace(",", "")));
                txtHazineh.Select(txtHazineh.TextLength, 0);

                Hazineh = Convert.ToInt64(txtHazineh.Text.Replace(",", ""));
            }
            //**************************************
            try
            {
                Int64 JameFactor = 0;
                Int64 Maliyat = 0;
                Int64 Takhfif = 0;

                JameFactor = Convert.ToInt64(txtJameFactor.Text.Replace(",", ""));
                Maliyat = Convert.ToInt64(txtMaliyat.Text.Replace(",", ""));
                Takhfif = Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));

                Int64 JameKolfactor = (JameFactor + Maliyat + Hazineh) - Takhfif;
                txtJameKol.Text = Convert.ToString(JameKolfactor);
                txtJameKolCash.Text = Convert.ToString(JameKolfactor);
                txtJameKolDebit.Text = Convert.ToString(JameKolfactor);
            }
            catch { }

            Mandeh1();
        }

        private void txtTakhfif_TextChanged(object sender, EventArgs e)
        {
            if (txtJameFactor.Text == "")
            {
                txtJameFactor.Text = "0";
            }
            if (txtMaliyat.Text == "")
            {
                txtMaliyat.Text = "0";
            }
            if (txtTakhfif.Text == "")
            {
                txtTakhfif.Text = "0";
            }
            if (txtHazineh.Text == "")
            {
                txtHazineh.Text = "0";
            }

            Int64 Takhfif = 0;
            if (!string.IsNullOrEmpty(txtTakhfif.Text))
            {
                txtTakhfif.Text = string.Format("{0:n0}", Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
                txtTakhfif.Select(txtTakhfif.TextLength, 0);

                Takhfif = Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));
            }
            //**************************************
            try
            {
                if (Convert.ToInt64(txtTakhfif.Text.Replace(",", "")) > Convert.ToInt64(txtJameKol.Text.Replace(",", "")))
                {
                    txtTakhfif.Text = "0";
                    return;
                }

                Int64 JameFactor = 0;
                Int64 Maliyat = 0;
                Int64 Hazineh = 0;

                JameFactor = Convert.ToInt64(txtJameFactor.Text.Replace(",", ""));
                Maliyat = Convert.ToInt64(txtMaliyat.Text.Replace(",", ""));
                Hazineh = Convert.ToInt64(txtHazineh.Text.Replace(",", ""));

                Int64 JameKolfactor = (JameFactor + Maliyat + Hazineh) - Takhfif;
                txtJameKol.Text = Convert.ToString(JameKolfactor);
                txtJameKolCash.Text = Convert.ToString(JameKolfactor);
                txtJameKolDebit.Text = Convert.ToString(JameKolfactor);
            }
            catch { }

            Mandeh1();
        }

        private void txtJameKol_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKol.Text))
            {
                txtJameKol.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKol.Text.Replace(",", "")));
                txtJameKol.Select(txtJameKol.TextLength, 0);
            }
        }

        private void cmbPayWay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPayWay.SelectedIndex == 0)
            {
                superTabControl1.SelectedTab = superTabItem1;
            }
            if (cmbPayWay.SelectedIndex == 1)
            {
                superTabControl1.SelectedTab = superTabItem2;
            }
        }

        private void txtJameKolCash_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKolCash.Text))
            {
                txtJameKolCash.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKolCash.Text.Replace(",", "")));
                txtJameKolCash.Select(txtJameKolCash.TextLength, 0);
            }
        }

        private void txtJameKolDebit_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKolDebit.Text))
            {
                txtJameKolDebit.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKolDebit.Text.Replace(",", "")));
                txtJameKolDebit.Select(txtJameKolDebit.TextLength, 0);
            }
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            Mandeh1();
        }

        private void txtMandeh_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt64(txtMandeh.Text.Replace(",", "")) < 0)
            {
                Int64 Mandeh = Convert.ToInt64(txtMandeh.Text.Replace(",", ""));
                txtMandeh.Text = Convert.ToString(Mandeh.ToString("###,###,###,###,###,###"));
            }
            else
            {
                if (!string.IsNullOrEmpty(txtMandeh.Text))
                {
                    txtMandeh.Text = string.Format("{0:n0}", Convert.ToInt64(txtMandeh.Text.Replace(",", "")));
                    txtMandeh.Select(txtMandeh.TextLength, 0);
                }
            }

        }

        private void txtGeymat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtHazineh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtTakhfif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtPaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void buttonX3_Click(object sender, EventArgs e)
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
                txtMobile.Text = dr["Mobile"].ToString();
                lblBed.Text = dr["Bedehkar"].ToString();
                lblBes.Text = dr["Bestankar"].ToString();
            }
            else
            {
                MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
                txtIdMoshtari.Text = "";
                txtIdMoshtari.Focus();
            }
            con.Close();
            dr.Close();
        }

        private void btnSK_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select * from Kala where IdKala=@S";
            cmd.Parameters.AddWithValue("@S", txtIdKala.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtIdKala.Text = dr["IdKala"].ToString();
                txtNameKala.Text = dr["NameKala"].ToString();
                //txtTedad.Text = dr["MojodiKol"].ToString();
                lblTedad.Text = dr["MojodiKol"].ToString();
                txtGeymat.Text = dr["GeymatKharid"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
            }
            else
            {
                txtIdKala.Text = "";
                txtIdKala.Focus();
                MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
            }
            con.Close();
            dr.Close();
        }

        private void txtBarCode_TextChanged(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from Kala where BarCode=@S";
            cmd.Parameters.AddWithValue("@S", txtBarCode.Text.Replace(" ", ""));
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtIdKala.Text = dr["IdKala"].ToString();
                txtNameKala.Text = dr["NameKala"].ToString();
                //txtTedad.Text = dr["MojodiKol"].ToString();
                lblTedad.Text = dr["MojodiKol"].ToString();
                txtGeymat.Text = dr["GeymatKharid"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
            }
            else
            {
                dr.Close();
            }
            con.Close();
            dr.Close();


            if (txtBarCode.Text == "")
            {
                txtIdKala.Text = "";
                txtNameKala.Text = "";
                txtTedad.Text = "1";
                txtGeymat.Text = "0";
                lblTedad.Text = "0";
                txtBarCode.Text = "";
            }
        }

        private void buttonX4_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from Kala where BarCode=@S";
            cmd.Parameters.AddWithValue("@S", txtBarCode.Text.Replace(" ", ""));
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtIdKala.Text = dr["IdKala"].ToString();
                txtNameKala.Text = dr["NameKala"].ToString();
                //txtTedad.Text = dr["MojodiKol"].ToString();
                lblTedad.Text = dr["MojodiKol"].ToString();
                txtGeymat.Text = dr["GeymatKharid"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
            }
            else
            {
                txtBarCode.Text = "";
                txtBarCode.Focus();
                MessageBox.Show("اطلاعاتی برای بار کد وارد شده پیدا نشد");
            }
            con.Close();
            dr.Close();
        }

        private void txtIdKala_ValueChanged(object sender, EventArgs e)
        {

        }

        private void superTabControl1_SelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e)
        {
            if (superTabControl1.SelectedTab == superTabItem1)
            {
                cmbPayWay.SelectedIndex = 0;
            }
            if (superTabControl1.SelectedTab == superTabItem2)
            {
                cmbPayWay.SelectedIndex = 1;
            }
        }
    }
}
