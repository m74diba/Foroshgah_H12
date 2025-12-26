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
    public partial class frmFrooshEdit : Office2007Form
    {
        internal void LoadOrders(String Id)
        {
            txtCodeFactor.Text = Id;
        }
        public frmFrooshEdit()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        DataSet Display(string CodeFactor)
        {
            SqlDataAdapter da = new SqlDataAdapter("select CodeFactor,TarikhFactor,FactorFroosh.IdMoshtari,NameMoshtari,Mobile,MablaghFactor,MaliyatFactor,HazinehFactor,TakhfifFactor,JameFactor,Tozih,Darsad,PayWay,Paid,Mandeh  from FactorFroosh,Moshtari where FactorFroosh.idMoshtari=Moshtari.idMoshtari and FactorFroosh.id=Moshtari.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorFroosh");
            con.Close();
            return ds;
        }
        public void GetMoshtari(string Idm, string namem, string Mobilem, string Bed, string Bes)
        {
            txtIdMoshtari.Text = Idm;
            txtNameMoshtari.Text = namem;
            txtMobile.Text = Mobilem;
            lblBed.Text = Bed;
            lblBes.Text = Bes;
        }

        public void GetKalaInfo(string Id, string name, string price, string priceF, string Tedad, string Barcode)
        {
            txtNameKala.Text = name;
            txtGeymatKharid.Text = price;
            txtGeymatFroosh.Text = priceF;
            txtIdKala.Text = Id;
            txtTedad.Text = "1";
            lblTedad.Text = Tedad;
            //txtBarCode.Text = Barcode;
        }
        string idForoshgah = Convert.ToString(IdClass.idF1);
        //****************************************
        public DataTable dt_Kala;
        public DataTable createTable_Old()
        {
            dt_Kala = new DataTable();
            DataColumn idKala = new DataColumn("idKala", typeof(Int64));
            dt_Kala.Columns.Add(idKala);

            DataColumn NameKala = new DataColumn("NameKala", typeof(string));
            dt_Kala.Columns.Add(NameKala);

            DataColumn TarikhKala = new DataColumn("TarikhKala", typeof(string));
            dt_Kala.Columns.Add(TarikhKala);

            DataColumn GeymatFroosh = new DataColumn("GeymatFroosh", typeof(Int64));
            dt_Kala.Columns.Add(GeymatFroosh);

            DataColumn Discount = new DataColumn("Discount", typeof(Int64));
            dt_Kala.Columns.Add(Discount);

            DataColumn GeymatKharid = new DataColumn("GeymatKharid", typeof(Int64));
            dt_Kala.Columns.Add(GeymatKharid);

            DataColumn Tedad = new DataColumn("Tedad", typeof(Int64));
            dt_Kala.Columns.Add(Tedad);

            DataColumn GeymatKolFroosh = new DataColumn("GeymatKolFroosh", typeof(Int64));
            dt_Kala.Columns.Add(GeymatKolFroosh);

            DataColumn GeymatKolKharid = new DataColumn("GeymatKolKharid", typeof(Int64));
            dt_Kala.Columns.Add(GeymatKolKharid);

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
            SqlDataAdapter da = new SqlDataAdapter("select FactorFrooshSub.IdKala,NameKala,TarikhKala,FactorFrooshSub.GeymatFroosh,Discount,FactorFrooshSub.GeymatKharid,FactorFrooshSub.Tedad,GeymatKolFroosh,GeymatKolKharid,Bargashti  from FactorFrooshSub,Kala where FactorFrooshSub.idKala=Kala.idKala and FactorFrooshSub.id=Kala.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds1 = new DataSet();
            da.Fill(ds1, "FactorFrooshSub");
            //------------------------------------
            DataTable dt = new DataTable();

            if (ds1.Tables["FactorFrooshSub"].Rows.Count == 0)
            {
                return null;
            }
            for (int i = 0; i < ds1.Tables["FactorFrooshSub"].Rows.Count; i++)
            {
                DataRow dr1 = dt_Kala.NewRow();
                dr1["IdKala"] = ds1.Tables["FactorFrooshSub"].Rows[i][0];
                dr1["NameKala"] = ds1.Tables["FactorFrooshSub"].Rows[i][1].ToString();
                dr1["TarikhKala"] = ds1.Tables["FactorFrooshSub"].Rows[i][2].ToString();
                dr1["GeymatFroosh"] = ds1.Tables["FactorFrooshSub"].Rows[i][3];
                dr1["Discount"] = ds1.Tables["FactorFrooshSub"].Rows[i][4];
                dr1["GeymatKharid"] = ds1.Tables["FactorFrooshSub"].Rows[i][5];
                dr1["Tedad"] = ds1.Tables["FactorFrooshSub"].Rows[i][6];
                dr1["GeymatKolFroosh"] = ds1.Tables["FactorFrooshSub"].Rows[i][7];
                dr1["GeymatKolKharid"] = ds1.Tables["FactorFrooshSub"].Rows[i][8];
                dr1["Bargashti"] = ds1.Tables["FactorFrooshSub"].Rows[i][9];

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

            DataColumn TarikhKala = new DataColumn("TarikhKala", typeof(string));
            dt_order_purch.Columns.Add(TarikhKala);

            DataColumn GeymatFroosh = new DataColumn("GeymatFroosh", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatFroosh);

            DataColumn Discount = new DataColumn("Discount", typeof(Int64));
            dt_order_purch.Columns.Add(Discount);

            DataColumn GeymatKharid = new DataColumn("GeymatKharid", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatKharid);

            DataColumn Tedad = new DataColumn("Tedad", typeof(Int64));
            dt_order_purch.Columns.Add(Tedad);

            DataColumn GeymatKolFroosh = new DataColumn("GeymatKolFroosh", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatKolFroosh);

            DataColumn GeymatKolKharid = new DataColumn("GeymatKolKharid", typeof(Int64));
            dt_order_purch.Columns.Add(GeymatKolKharid);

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
            SqlDataAdapter da = new SqlDataAdapter("select FactorFrooshSub.IdKala,NameKala,TarikhKala,FactorFrooshSub.GeymatFroosh,Discount,FactorFrooshSub.GeymatKharid,FactorFrooshSub.Tedad,GeymatKolFroosh,GeymatKolKharid,Bargashti  from FactorFrooshSub,Kala where FactorFrooshSub.idKala=Kala.idKala and FactorFrooshSub.id=Kala.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "' and CodeFactor=" + CodeFactor, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "FactorFrooshSub");
            //------------------------------------
            DataTable dt = new DataTable();

            if (ds.Tables["FactorFrooshSub"].Rows.Count == 0)
            {
                return null;
            }
            for (int i = 0; i < ds.Tables["FactorFrooshSub"].Rows.Count; i++)
            {
                DataRow dr = dt_order_purch.NewRow();
                dr["IdKala"] = ds.Tables["FactorFrooshSub"].Rows[i][0];
                dr["NameKala"] = ds.Tables["FactorFrooshSub"].Rows[i][1].ToString();
                dr["TarikhKala"] = ds.Tables["FactorFrooshSub"].Rows[i][2].ToString();
                dr["GeymatFroosh"] = ds.Tables["FactorFrooshSub"].Rows[i][3];
                dr["Discount"] = ds.Tables["FactorFrooshSub"].Rows[i][4];
                dr["GeymatKharid"] = ds.Tables["FactorFrooshSub"].Rows[i][5];
                dr["Tedad"] = ds.Tables["FactorFrooshSub"].Rows[i][6];
                dr["GeymatKolFroosh"] = ds.Tables["FactorFrooshSub"].Rows[i][7];
                dr["GeymatKolKharid"] = ds.Tables["FactorFrooshSub"].Rows[i][8];
                dr["Bargashti"] = ds.Tables["FactorFrooshSub"].Rows[i][9];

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
            dgvFactor.Columns[2].HeaderText = "تاریخ";
            dgvFactor.Columns[3].HeaderText = "قیمت فروش";
            dgvFactor.Columns[4].HeaderText = "تخفیف";
            dgvFactor.Columns[5].HeaderText = "قیمت خرید";
            dgvFactor.Columns[6].HeaderText = "تعداد/متراژ";
            dgvFactor.Columns[7].HeaderText = "قیمت کل فروش";
            dgvFactor.Columns[8].HeaderText = "قیمت کل خرید";
            dgvFactor.Columns[9].HeaderText = "برگشتی";
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[8].Visible = false;
        }
        private void frmFrooshEdit_Load(object sender, EventArgs e)
        {
            dblFroosh.MaxValue = 100;

            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            txtTarikh.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");

            var ds = Display(txtCodeFactor.Text);
            txtCodeFactor.Text = ds.Tables[0].Rows[0]["CodeFactor"].ToString();
            mskTarikh.Text = ds.Tables[0].Rows[0]["TarikhFactor"].ToString();
            txtIdMoshtari.Text = ds.Tables[0].Rows[0]["IdMoshtari"].ToString();
            txtNameMoshtari.Text = ds.Tables[0].Rows[0]["NameMoshtari"].ToString();
            txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
            txtJameFactor.Text = ds.Tables[0].Rows[0]["MablaghFactor"].ToString();
            txtMaliyat.Text = ds.Tables[0].Rows[0]["MaliyatFactor"].ToString();
            txtHazineh.Text = ds.Tables[0].Rows[0]["HazinehFactor"].ToString();
            txtTakhfif.Text = ds.Tables[0].Rows[0]["TakhfifFactor"].ToString();
            txtJameKol.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
            dblFroosh.Text = ds.Tables[0].Rows[0]["Darsad"].ToString();
            txtTozih.Text = ds.Tables[0].Rows[0]["Tozih"].ToString();

            cmbPayWay.Text = ds.Tables[0].Rows[0]["PayWay"].ToString();
            txtPaid.Text = ds.Tables[0].Rows[0]["Paid"].ToString();
            txtMandeh.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
            txtMandehOld.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();
            txtJameKolCash.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
            txtJameKolDebit.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();

            Mandeh1();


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

            if (AccessLevel.ADFF == 1)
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
            try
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
                //**************************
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
                if (txtGeymatKharid.Text == "")
                {
                    MessageBox.Show("قیمت خرید کالا وارد نشده است");
                    return;
                }
                if (txtGeymatFroosh.Text == "")
                {
                    MessageBox.Show("قیمت فروش کالا وارد نشده است");
                    return;
                }

                //*************************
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
                if (txtDiscount.Text == "")
                {
                    txtDiscount.Text = "0";
                }
                if (txtTedad.Text == "")
                {
                    MessageBox.Show("تعداد کالا وارد نشده است");
                    return;
                }
                if (txtTedad.Value > Convert.ToInt64(lblTedad.Text))
                {
                    MessageBox.Show("تعداد وارد شده برای فروش بیشتر از تعداد موجودی می باشد", "کنترل موجودی کالاها", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    if (dt_order_purch == null)
                    {
                        createTable();
                    }
                    DataRow dr = dt_order_purch.NewRow();

                    dr["IdKala"] = txtIdKala.Text;
                    dr["NameKala"] = txtNameKala.Text;
                    dr["TarikhKala"] = txtTarikh.Text.ToString();
                    dr["GeymatFroosh"] = txtGeymatFroosh.Text.Replace(",", "");
                    dr["Discount"] = txtDiscount.Text.Replace(",", "");
                    dr["GeymatKharid"] = txtGeymatKharid.Text.Replace(",", "");
                    dr["Tedad"] = txtTedad.Text;

                    Int64 GeymatFrooshWithDiscount = Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")) - Convert.ToInt64(txtDiscount.Text.Replace(",", ""));
                    Int64 GeymatKolFroosh = Convert.ToInt64(txtTedad.Text) * GeymatFrooshWithDiscount;
                    dr["GeymatKolFroosh"] = GeymatKolFroosh;

                    Int64 GeymatKolKharid = Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")) * Convert.ToInt64(txtTedad.Text);
                    dr["GeymatKolKharid"] = GeymatKolKharid;
                    dr["Bargashti"] = 0;

                    dt_order_purch.Rows.Add(dr);
                    dgvFactor.DataSource = dt_order_purch.DefaultView;


                    txtIdKala.Text = "";
                    txtNameKala.Text = "";
                    txtGeymatFroosh.Text = "0";
                    txtGeymatKharid.Text = "0";
                    txtTedad.Text = "1";
                    txtDiscount.Text = "0";
                    lblTedad.Text = "0";
                    txtBarCode.Text = "";


                    Int64 JameKolfactor = 0;
                    Int64 JameKalaha = 0;
                    Int64 Maliyat = 0;
                    Int64 JameKalahaFinal = 0;
                    Int64 DiscountAll = 0;

                    for (int i = 0; i < dgvFactor.Rows.Count; i++)
                    {
                        DiscountAll += (Convert.ToInt64(dgvFactor.Rows[i].Cells[4].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));
                        JameKalaha += (Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));
                        JameKalahaFinal = JameKalaha - DiscountAll;
                    }
                    txtJameFactor.Text = JameKalahaFinal.ToString();
                    Maliyat = Convert.ToInt64(JameKalahaFinal * dblFroosh.Value) / 100;
                    txtMaliyat.Text = Convert.ToString(Maliyat);
                    JameKolfactor = (JameKalahaFinal + Maliyat + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));
                    txtJameKol.Text = Convert.ToString(JameKolfactor);
                    txtJameKolCash.Text = Convert.ToString(JameKolfactor);
                    txtJameKolDebit.Text = Convert.ToString(JameKolfactor);
                }
            }
            catch { }

            Mandeh1();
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add();
        }
        void Delete()
        {
            try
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

                    JameKalaha = Convert.ToInt64(dgvFactor.CurrentRow.Cells[7].Value);
                    txtJameFactor.Text = Convert.ToString(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) - JameKalaha);

                    txtJameKol.Text = Convert.ToString(Convert.ToInt64(txtJameKol.Text.Replace(",", "")) - JameKalaha - Convert.ToInt64(txtMaliyat.Text.Replace(",", "")));

                    Maliyat = Convert.ToInt64(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) * dblFroosh.Value) / 100;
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
            }
            catch (Exception)
            {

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
            string Bedehkar;
            string Bestankar;
            string JKF;
            Int64 JameKol = 0;
            string Id;
            Int64 IdM;
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            };
            SqlCommand cmdId = new SqlCommand("select idMoshtari from FactorFroosh where CodeFactor='" + txtCodeFactor.Text + "'", con);
            Id = Convert.ToString(cmdId.ExecuteScalar());//کد مشتری
            IdM = Convert.ToInt64(Id);
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + IdM + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + IdM + "'", con);
            SqlCommand cmdJK = new SqlCommand("select JameFactor from FactorFroosh where CodeFactor='" + txtCodeFactor.Text + "'", con);
            SqlCommand cmdMandeh = new SqlCommand("select Mandeh from FactorFroosh where CodeFactor='" + txtCodeFactor.Text + "'", con);
            SqlCommand cmdPayWay = new SqlCommand("select PayWay from FactorFroosh where CodeFactor='" + txtCodeFactor.Text + "'", con);
            string PayWay = Convert.ToString(cmdPayWay.ExecuteScalar());//نوع فاکتور
            string Mandeh = Convert.ToString(cmdMandeh.ExecuteScalar());//مانده فاکتور
            JKF = Convert.ToString(cmdJK.ExecuteScalar());//مبلغ فاکتور
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری

            if (JKF == "")
                JKF = "0";
            if (PayWay == "نقد")
            {
                Int64 JamBed = Convert.ToInt64(JKF) + Convert.ToInt64(Bedehkar);

                if (JamBed >= Convert.ToInt64(Bestankar))
                    JameKol = Convert.ToInt64(JamBed) - Convert.ToInt64(Bestankar);

                if (JamBed < Convert.ToInt64(Bestankar))
                    JameKol = Convert.ToInt64(Bestankar) - Convert.ToInt64(JamBed);
                //***********************
                con.Close();
                SqlDataReader dr;
                cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select CodeFactor From FactorFroosh where CodeFactor=@S";
                cmd.Parameters.AddWithValue("@S", txtCodeFactor.Text);
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dr.Close();
                    StiReport Report = new StiReport();
                    Report.Load("Report/rptFactorFroosh.mrt");
                    Report.Dictionary.Databases.Clear();
                    Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                    Report.Compile();
                    Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                    Report["IdMoshtari"] = IdM;

                    Report.ShowWithRibbonGUI();
                    con.Close();
                }
                else
                {
                    dr.Close();
                    MessageBox.Show("این کد ثبت نشده است");
                    con.Close();
                    return;
                }
                dr.Close();
                con.Close();
            }
            if (PayWay == "نسیه")
            {
                Int64 JamBed = (Convert.ToInt64(Mandeh) + Convert.ToInt64(Bedehkar)) - Convert.ToInt64(Mandeh);

                if (JamBed >= Convert.ToInt64(Bestankar))
                    JameKol = Convert.ToInt64(JamBed) - Convert.ToInt64(Bestankar);

                if (JamBed < Convert.ToInt64(Bestankar))
                    JameKol = Convert.ToInt64(Bestankar) - Convert.ToInt64(JamBed);
                //***********************
                con.Close();
                SqlDataReader dr;
                cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select CodeFactor From FactorFroosh where CodeFactor=@S";
                cmd.Parameters.AddWithValue("@S", txtCodeFactor.Text);
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dr.Close();
                    StiReport Report = new StiReport();
                    Report.Load("Report/rptFactorFroosh.mrt");
                    Report.Dictionary.Databases.Clear();
                    Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
                    Report.Compile();
                    Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                    Report["IdMoshtari"] = IdM;
                    Report.ShowWithRibbonGUI();
                    con.Close();
                }
                else
                {
                    dr.Close();
                    MessageBox.Show("این کد ثبت نشده است");
                    con.Close();
                    return;
                }
                dr.Close();
                con.Close();
            }
      
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Print();
        }

        private void txtIdMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "ویرایش فاکتور فروش";
            frm.ShowDialog();
        }

        private void txtIdKala_DoubleClick(object sender, EventArgs e)
        {
            frmListKala frm = new frmListKala();
            frm.label1.Text = "ویرایش فاکتور فروش";
            frm.ShowDialog();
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
                txtIdKala.Focus();
                MessageBox.Show("مشتری با این کد در لیست اشخاص وجود ندارد. امکان ویرایش فاکتور وجود ندارد");
                drMoshtari.Close(); return;
            }
            con.Close(); drMoshtari.Close();

            //**************************
            if (txtCodeFactor.Text == "")
            {
                MessageBox.Show("کد فاکتور وارد نشده است");
                return;
            }
            con.Close();
            string DeleteFactorFroosh = "delete [FactorFroosh]  where  codefactor=" + txtCodeFactor.Text;
            SqlCommand com2 = new SqlCommand(DeleteFactorFroosh, con);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            com2.ExecuteNonQuery();
            con.Close();

            string DeleteSub = "delete [FactorFrooshSub] where codefactor=" + txtCodeFactor.Text;
            SqlCommand comSub = new SqlCommand(DeleteSub, con);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            comSub.ExecuteNonQuery();
            con.Close();
            //*********************
            con.Close();
            SqlDataReader dr;
            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select CodeFactor From FactorFroosh where CodeFactor=@S";
            cmd.Parameters.AddWithValue("@S", txtCodeFactor.Text);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                dr.Close();
                MessageBox.Show("این کد فاکتور قبلا استفاده شده است");
                con.Close();
                return;
            }
            dr.Close();
            con.Close();
            //****************************
            Mandeh1();

            try
            {
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into FactorFroosh (CodeFactor,TarikhFactor,IdMoshtari,MablaghFactor,MaliyatFactor,HazinehFactor,TakhfifFactor,JameFactor,Tozih,Darsad,PayWay,Paid,Mandeh,CodeM,Date_r,id) values (@CodeFactor,@TarikhFactor,@IdMoshtari,@MablaghFactor,@MaliyatFactor,@HazinehFactor,@TakhfifFactor,@JameFactor,@Tozih,@Darsad,@PayWay,@Paid,@Mandeh,@CodeM,@Date_r,@id)";
                cmd.Parameters.AddWithValue("@CodeFactor", txtCodeFactor.Text);
                cmd.Parameters.AddWithValue("@TarikhFactor", mskTarikh.Text);
                cmd.Parameters.AddWithValue("@IdMoshtari", txtIdMoshtari.Text);
                cmd.Parameters.AddWithValue("@MablaghFactor", Convert.ToInt64(txtJameFactor.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@MaliyatFactor", Convert.ToInt64(txtMaliyat.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@HazinehFactor", Convert.ToInt64(txtHazineh.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@TakhfifFactor", Convert.ToInt64(txtTakhfif.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@JameFactor", Convert.ToInt64(txtJameKol.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@Tozih", txtTozih.Text);
                cmd.Parameters.AddWithValue("@Darsad", dblFroosh.Text);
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
                //****************بازگشت انبار به حالت قبل از ثبت فاکتور***************
                for (int j = 0; j < dgvFactor_Old.Rows.Count; j++)
                {
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }

                    SqlCommand sqlcmd_Old = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'", con);
                    string TedadKala_Old = Convert.ToString(sqlcmd_Old.ExecuteScalar());//موجودی کل
                    Int64 Froosh_Old = Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[6].Value);//تعداد فروش
                    Int64 MojodiNew_Old = Int64.Parse(TedadKala_Old) + Froosh_Old;//موجودی جدید

                    SqlCommand cmdKhroj_Old = new SqlCommand("select Khroj from Kala where idKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'", con);
                    string Khroj_Old = Convert.ToString(cmdKhroj_Old.ExecuteScalar());//خروجی فعلی در انبار
                    Int64 KhrojJadid_Old = Int64.Parse(Khroj_Old) - Froosh_Old;//تعداد خروجی کل جدید

                    string updatequery_Old = "update Kala set MojodiKol ='" + MojodiNew_Old + "',Khroj='" + KhrojJadid_Old + "' where IdKala='" + Convert.ToInt64(dgvFactor_Old.Rows[j].Cells[0].Value) + "'";
                    SqlCommand com_Old = new SqlCommand(updatequery_Old, con);
                    com_Old.ExecuteNonQuery();
                }
                //******************************************
                for (int i = 0; i < dgvFactor.Rows.Count; i++)
                {
                    con.Close();
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "insert into FactorFrooshSub (CodeFactor,IdKala,TarikhKala,GeymatKharid,GeymatKolKharid,GeymatFroosh,Discount,GeymatKolFroosh,Tedad,Bargashti,id) values (@CodeFactor,@IdKala,@TarikhKala,@GeymatKharid,@GeymatKolKharid,@GeymatFroosh,@Discount,@GeymatKolFroosh,@Tedad,@Bargashti,@id)";
                    cmd.Parameters.AddWithValue("@CodeFactor", txtCodeFactor.Text);
                    cmd.Parameters.AddWithValue("@IdKala", Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value));
                    cmd.Parameters.AddWithValue("@TarikhKala", dgvFactor.Rows[i].Cells[2].Value);
                    cmd.Parameters.AddWithValue("@GeymatKharid", Convert.ToInt64(dgvFactor.Rows[i].Cells[5].Value));
                    cmd.Parameters.AddWithValue("@GeymatKolKharid", Convert.ToInt64(dgvFactor.Rows[i].Cells[8].Value));
                    cmd.Parameters.AddWithValue("@GeymatFroosh", Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value));
                    cmd.Parameters.AddWithValue("@Discount", Convert.ToInt64(dgvFactor.Rows[i].Cells[4].Value));
                    cmd.Parameters.AddWithValue("@GeymatKolFroosh", Convert.ToInt64(dgvFactor.Rows[i].Cells[7].Value));
                    cmd.Parameters.AddWithValue("@Tedad", Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));
                    cmd.Parameters.AddWithValue("@Bargashti", txtBargashti.Text);
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    cmd.ExecuteNonQuery();
                    //*****************اعمال تغییرات روی انبار*******************
                    if (!(con.State == ConnectionState.Open)) { con.Open(); }

                    SqlCommand sqlcmd = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'", con);
                    string TedadKala = Convert.ToString(sqlcmd.ExecuteScalar());//موجودی کل
                    Int64 Froosh = Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value);//تعداد فروش
                    Int64 MojodiNew = Int64.Parse(TedadKala) - Froosh;//موجودی جدید

                    SqlCommand cmdVrod = new SqlCommand("select Khroj from Kala where idKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'", con);
                    string Khroj = Convert.ToString(cmdVrod.ExecuteScalar());//خروجی فعلی در انبار
                    Int64 KhrojJadid = Int64.Parse(Khroj) + Froosh;//تعداد خروجی کل جدید

                    string updatequery = "update Kala set MojodiKol ='" + MojodiNew + "',Khroj='" + KhrojJadid + "' where IdKala='" + Convert.ToInt64(dgvFactor.Rows[i].Cells[0].Value) + "'";
                    SqlCommand com = new SqlCommand(updatequery, con);
                    com.ExecuteNonQuery();
                    //************************************
                }

                var ds = Display(txtCodeFactor.Text);
                txtCodeFactor.Text = ds.Tables[0].Rows[0]["CodeFactor"].ToString();
                mskTarikh.Text = ds.Tables[0].Rows[0]["TarikhFactor"].ToString();
                txtIdMoshtari.Text = ds.Tables[0].Rows[0]["IdMoshtari"].ToString();
                txtNameMoshtari.Text = ds.Tables[0].Rows[0]["NameMoshtari"].ToString();
                txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                txtJameFactor.Text = ds.Tables[0].Rows[0]["MablaghFactor"].ToString();
                txtMaliyat.Text = ds.Tables[0].Rows[0]["MaliyatFactor"].ToString();
                txtHazineh.Text = ds.Tables[0].Rows[0]["HazinehFactor"].ToString();
                txtTakhfif.Text = ds.Tables[0].Rows[0]["TakhfifFactor"].ToString();
                txtJameKol.Text = ds.Tables[0].Rows[0]["JameFactor"].ToString();
                dblFroosh.Text = ds.Tables[0].Rows[0]["Darsad"].ToString();
                txtTozih.Text = ds.Tables[0].Rows[0]["Tozih"].ToString();

                cmbPayWay.Text = ds.Tables[0].Rows[0]["PayWay"].ToString();
                txtPaid.Text = ds.Tables[0].Rows[0]["Paid"].ToString();
                txtMandeh.Text = ds.Tables[0].Rows[0]["Mandeh"].ToString();

                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlPayWay = new SqlCommand("select PayWay from FactorFroosh where CodeFactor='" + Convert.ToInt64(txtCodeFactor.Text) + "'", con);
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
                txtIdKala.Focus();
                MessageBox.Show("مشتری با این کد در لیست اشخاص وجود ندارد. امکان ویرایش فاکتور وجود ندارد");
                drMoshtari.Close(); return;
            }
            con.Close(); drMoshtari.Close();

            Save();

            txtIdKala.Text = "";
            txtNameKala.Text = "";
            txtGeymatFroosh.Text = "0";
            txtGeymatKharid.Text = "0";
            txtTedad.Text = "1";
            lblTedad.Text = "0";
            txtBarCode.Text = "";
            txtTakhfif.Text = "0";
            //btnSanad.Enabled = true;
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
                string updateBestankar = "update Moshtari set Bestankar ='" + MablaghVariz + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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
                Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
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
                Int64 BedehkarNew = MablaghVariz + Int64.Parse(Bestankar);
                string updateBedehkar = "update Moshtari set Bestankar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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
                Int64 BedehkarNew = Int64.Parse(Bedehkar) - MablaghVariz;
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
                Int64 BedehkarNew = MablaghVariz - Int64.Parse(Bedehkar);
                string updateBestankar = "update Moshtari set Bestankar ='" + BedehkarNew + "',Bedehkar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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
                string updateBestankar = "update Moshtari set Bedehkar ='" + MablaghVariz + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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
            else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BestankarNew = MablaghVariz - Int64.Parse(Bestankar);
                string updateBestankar = "update Moshtari set Bedehkar ='" + BestankarNew + "',Bestankar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BestankarNew = MablaghVariz + Int64.Parse(Bedehkar);
                string updateBestankar = "update Moshtari set Bedehkar ='" + BestankarNew + "',Bestankar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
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

        private void txtGeymatKharid_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeymatKharid.Text))
            {
                txtGeymatKharid.Text = string.Format("{0:n0}", Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")));
                txtGeymatKharid.Select(txtGeymatKharid.TextLength, 0);
            }
        }

        private void txtGeymatFroosh_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeymatFroosh.Text))
            {
                txtGeymatFroosh.Text = string.Format("{0:n0}", Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")));
                txtGeymatFroosh.Select(txtGeymatFroosh.TextLength, 0);
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDiscount.Text))
            {
                txtDiscount.Text = string.Format("{0:n0}", Convert.ToInt64(txtDiscount.Text.Replace(",", "")));
                txtDiscount.Select(txtDiscount.TextLength, 0);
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
            //*********************************
            Mandeh1();
        }

        private void dblFroosh_ValueChanged(object sender, EventArgs e)
        {
            Int64 Maliyat = 0;
            Maliyat = Convert.ToInt64(Convert.ToInt64(txtJameFactor.Text.Replace(",", "")) * dblFroosh.Value) / 100;
            txtMaliyat.Text = Convert.ToString(Maliyat);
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
                txtMandeh.Text = Convert.ToString(Mandeh.ToString("###,###,###,###,###"));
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

        private void dgvFactor_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                txtTedad.Text = dgvFactor[6, dgvFactor.CurrentRow.Index].Value.ToString();
                txtIdKala.Text = dgvFactor[0, dgvFactor.CurrentRow.Index].Value.ToString();
                txtNameKala.Text = dgvFactor[1, dgvFactor.CurrentRow.Index].Value.ToString();
                txtTarikh.Text = dgvFactor[2, dgvFactor.CurrentRow.Index].Value.ToString();
                txtGeymatFroosh.Text = dgvFactor[3, dgvFactor.CurrentRow.Index].Value.ToString();
                txtGeymatKharid.Text = dgvFactor[5, dgvFactor.CurrentRow.Index].Value.ToString();
                txtDiscount.Text = dgvFactor[4, dgvFactor.CurrentRow.Index].Value.ToString();
            }
            catch (Exception)
            {

            }
        }

        private void btnEditKala_Click(object sender, EventArgs e)
        {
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
            if (txtDiscount.Text == "")
            {
                txtDiscount.Text = "0";
            }
            if (txtTedad.Text == "")
            {
                MessageBox.Show("تعداد کالا وارد نشده است");
                return;
            }
            if (txtGeymatKharid.Text == "")
            {
                MessageBox.Show("قیمت خرید کالا وارد نشده است");
                return;
            }
            if (txtGeymatFroosh.Text == "")
            {
                MessageBox.Show("قیمت فروش کالا وارد نشده است");
                return;
            }

            if (txtNameKala.Text == "")
            {
                MessageBox.Show("نام کالا وارد نشده است");
                return;
            }
            if (txtTedad.Value > Convert.ToInt64(lblTedad.Text))
            {
                MessageBox.Show("تعداد وارد شده برای فروش بیشتر از تعداد موجودی می باشد", "کنترل موجودی کالاها", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            dgvFactor.CurrentRow.Cells[0].Value = txtIdKala.Text;
            dgvFactor.CurrentRow.Cells[1].Value = txtNameKala.Text;
            dgvFactor.CurrentRow.Cells[2].Value = txtTarikh.Text;
            dgvFactor.CurrentRow.Cells[3].Value = txtGeymatFroosh.Text.Replace(",", "");
            dgvFactor.CurrentRow.Cells[4].Value = txtDiscount.Text.Replace(",", "");
            dgvFactor.CurrentRow.Cells[5].Value = txtGeymatKharid.Text.Replace(",", "");
            dgvFactor.CurrentRow.Cells[6].Value = txtTedad.Text;
            Int64 GeymatFrooshWithDiscount = Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")) - Convert.ToInt64(txtDiscount.Text.Replace(",", ""));
            Int64 GeymatKolFroosh = Convert.ToInt64(txtTedad.Text) * GeymatFrooshWithDiscount;
            Int64 GeymatKolKharid = Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")) * Convert.ToInt64(txtTedad.Text);
            dgvFactor.CurrentRow.Cells[7].Value = GeymatKolFroosh.ToString();
            dgvFactor.CurrentRow.Cells[8].Value = GeymatKolKharid.ToString();

            Int64 JameKolfactor = 0;
            Int64 JameKalaha = 0;
            Int64 Maliyat = 0;
            Int64 JameKalahaFinal = 0;
            Int64 DiscountAll = 0;

            for (int i = 0; i < dgvFactor.Rows.Count; i++)
            {
                DiscountAll += (Convert.ToInt64(dgvFactor.Rows[i].Cells[4].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));
                JameKalaha += (Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));
                JameKalahaFinal = JameKalaha - DiscountAll;
            }
            txtJameFactor.Text = JameKalahaFinal.ToString();
            Maliyat = Convert.ToInt64(JameKalahaFinal * dblFroosh.Value) / 100;
            txtMaliyat.Text = Convert.ToString(Maliyat);
            JameKolfactor = (JameKalahaFinal + Maliyat + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));
            txtJameKol.Text = Convert.ToString(JameKolfactor);
            txtJameKolCash.Text = Convert.ToString(JameKolfactor);
            txtJameKolDebit.Text = Convert.ToString(JameKolfactor);

            Mandeh1();
        }

        private void dgvFactor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 5 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 7 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 8 && e.RowIndex != this.dgvFactor.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void buttonX5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmFrooshEdit_KeyDown(object sender, KeyEventArgs e)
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
                    frmCHKD frm = new frmCHKD(dt, bs.Position);
                    frm.txtTozih.Text = "دریافت مبلغ فاکتور فروش به صورت چک به شماره فاکتور" + txtCodeFactor.Text;
                    frm.txtIdMoshtari.Text = txtIdMoshtari.Text;
                    frm.txtNameMoshtari.Text = txtNameMoshtari.Text;
                    frm.txtMablagh.Text = txtJameKol.Text;
                    frm.txtCodeFactor.Text = txtCodeFactor.Text;
                    frm.mskTarikh.Text = mskTarikh.Text;
                    frm.lblState.Text = "2";
                    frm.ShowDialog();
                }
                if (cmbPayWay.SelectedIndex == 1)
                {
                    frmCHKD frm = new frmCHKD(dt, bs.Position);
                    frm.txtTozih.Text = "دریافت مانده مبلغ فاکتور فروش به صورت چک به شماره فاکتور" + txtCodeFactor.Text;
                    frm.txtIdMoshtari.Text = txtIdMoshtari.Text;
                    frm.txtNameMoshtari.Text = txtNameMoshtari.Text;
                    frm.txtMablagh.Text = txtMandeh.Text;
                    frm.txtCodeFactor.Text = txtCodeFactor.Text;
                    frm.mskTarikh.Text = mskTarikh.Text;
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

        private void buttonX3_Click(object sender, EventArgs e)
        {
            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * From Moshtari where IdMoshtari=@S";
            cmd.Parameters.AddWithValue("@S", txtIdMoshtari.Text);
            if (con.State != ConnectionState.Open)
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
                dr.Close();
            }
            else
            {
                dr.Close();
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
            cmd.Connection = con;
            cmd.CommandText = "select * from Kala where IdKala=@S";
            cmd.Parameters.AddWithValue("@S", txtIdKala.Text);
            if (con.State != ConnectionState.Open)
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
                txtGeymatKharid.Text = dr["GeymatKharid"].ToString();
                txtGeymatFroosh.Text = dr["GeymatFroosh"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
                dr.Close();
            }
            else
            {
                dr.Close();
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
            if (con.State != ConnectionState.Open)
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
                txtGeymatKharid.Text = dr["GeymatKharid"].ToString();
                txtGeymatFroosh.Text = dr["GeymatFroosh"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
                dr.Close();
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
                txtGeymatFroosh.Text = "0";
                txtGeymatKharid.Text = "0";
                txtTedad.Text = "1";
                txtDiscount.Text = "0";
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
            if (con.State != ConnectionState.Open)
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
                txtGeymatKharid.Text = dr["GeymatKharid"].ToString();
                txtGeymatFroosh.Text = dr["GeymatFroosh"].ToString();
                //txtBarCode.Text = dr["BarCode"].ToString();
                dr.Close();
            }
            else
            {
                dr.Close();
                txtBarCode.Text = "";
                txtBarCode.Focus();
                MessageBox.Show("اطلاعاتی برای بار کد وارد شده پیدا نشد");
            }
            con.Close();
            dr.Close();
        }
   
        private void txtIdKala_ValueChanged(object sender, EventArgs e)
        {
            if (txtIdKala.Text == "")
                return;

            if (!(con.State == ConnectionState.Open)) { con.Open(); }
            cmd.Parameters.Clear();
            SqlCommand sqlcmd_Old = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            lblTedad.Text = Convert.ToString(sqlcmd_Old.ExecuteScalar());//موجودی کل
            sqlcmd_Old.Parameters.Clear();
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
