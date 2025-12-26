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
    public partial class frmFroosh : Office2007Form
    {
        public frmFroosh()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        string Address;
        string Tel;
        string Froshgah;
        string Mobile;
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

        void MaxId()
        {
            try
            {
                string MaxF;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                SqlCommand sqlcmd = new SqlCommand("select MAX(CodeFactor) from FactorFroosh", con);
                MaxF = Convert.ToString(sqlcmd.ExecuteScalar());
                if (MaxF == "")
                {
                    MaxF = "0";
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtCodeFactor.Text = b.ToString();
                }
                else
                {
                    Int64 b = 1 + Int64.Parse(MaxF);
                    txtCodeFactor.Text = b.ToString();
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
            txtNameKala.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtNameKala.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNameKala.AutoCompleteCustomSource = coll;
        }
        private void frmFroosh_Load(object sender, EventArgs e)
        {

            btnPrint.Enabled = false;
            btnSanad.Enabled = false;

            cmbPayWay.SelectedIndex = 0;
            superTabControl1.SelectedTab = superTabItem1;

            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
            dblFroosh.MaxValue = 100;

            string strToday;
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            strToday = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskTarikh.Text = strToday;
            txtTarikh.Text = strToday;

            MaxId();

            if (AccessLevel.ADFF == 1)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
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

                    Int64 GeymatFrooshWithDiscount = Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")) - Convert.ToInt64(txtDiscount.Text.Replace(",", ""));
                    Int64 GeymatKolFroosh = Convert.ToInt64(txtTedad.Text) * GeymatFrooshWithDiscount;

                    Int64 GeymatKolKharid = Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")) * Convert.ToInt64(txtTedad.Text);

                    dgvFactor.Rows.Add(txtIdKala.Text, txtNameKala.Text, txtTarikh.Text, Convert.ToInt64(txtGeymatFroosh.Text.Replace(",", "")), Convert.ToInt64(txtDiscount.Text.Replace(",", "")), Convert.ToInt64(txtGeymatKharid.Text.Replace(",", "")), txtTedad.Text, GeymatKolFroosh, GeymatKolKharid);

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

                        JameKalaha = JameKalaha + (Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));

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
            catch (Exception)
            {

            }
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
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);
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
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);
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
                con.Close();
            }

        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Print();
        }

        void Clear()
        {
            txtTakhfif.Text = "0";
            txtTozih.Text = "";
            txtJameKol.Text = "0";
            txtIdMoshtari.Text = "";
            txtHazineh.Text = "0";
            txtMobile.Text = "";
            txtNameKala.Text = "";
            txtNameMoshtari.Text = "";
            txtTedad.Text = "1";
            txtGeymatFroosh.Text = "0";
            txtGeymatKharid.Text = "0";
            txtMaliyat.Text = "0";
            txtTarikh.Text = "";
            txtDiscount.Text = "0";
            txtBarCode.Text = "";
        }
        private void buttonX7_Click(object sender, EventArgs e)
        {
            MaxId();
            Clear();
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnAdd.Enabled = true;
            btnPrint.Enabled = false;
            btnSanad.Enabled = false;
            try { dgvFactor.Rows.Clear(); } catch { }
        }

        private void txtIdMoshtari_DoubleClick(object sender, EventArgs e)
        {
            frmListMoshtari frm = new frmListMoshtari();
            frm.label1.Text = "فروش";
            frm.ShowDialog();
        }

        private void txtIdKala_DoubleClick(object sender, EventArgs e)
        {
            frmListKala frm = new frmListKala();
            frm.label1.Text = "فروش";
            frm.ShowDialog();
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
                txtIdKala.Text = "";
                txtIdKala.Focus();
                MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
                dr.Close();
            }
            con.Close();
            dr.Close();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtHazineh.Text == "")
                {
                    txtHazineh.Text = "0";
                }
                if (txtTakhfif.Text == "")
                {
                    txtTakhfif.Text = "0";
                }
                Int64 JameKolfactor = 0;
                Int64 JameKalaha = 0;
                Int64 Maliyat = 0;
                Int64 JameEnd = 0;
                Int64 JameKalahaFinal = 0;
                Int64 DiscountAll = 0;
                for (int i = 0; i < dgvFactor.Rows.Count; i++)
                {
                    DiscountAll += (Convert.ToInt64(dgvFactor.Rows[i].Cells[4].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));

                    JameKalaha = JameKalaha + (Convert.ToInt64(dgvFactor.Rows[i].Cells[3].Value) * Convert.ToInt64(dgvFactor.Rows[i].Cells[6].Value));

                    JameKalahaFinal = JameKalaha - DiscountAll;

                }
                txtJameFactor.Text = JameKalahaFinal.ToString();

                Maliyat = Convert.ToInt64(JameKalahaFinal * dblFroosh.Value) / 100;

                txtMaliyat.Text = Convert.ToString(Maliyat);

                JameKolfactor = (JameKalahaFinal + Maliyat + Convert.ToInt64(txtHazineh.Text.Replace(",", ""))) - Convert.ToInt64(txtTakhfif.Text.Replace(",", ""));
                txtJameKol.Text = Convert.ToString(JameKolfactor);

                txtJameKolCash.Text = Convert.ToString(JameKolfactor);
                txtJameKolDebit.Text = Convert.ToString(JameKolfactor);

                JameEnd = Convert.ToInt64(txtJameKol.Text) + Convert.ToInt64(lblBed.Text) - Convert.ToInt64(lblBes.Text);
                lblEnd.Text = JameEnd.ToString();
            }
            catch (Exception)
            {

            }
        }
        void MaxIdMoshtari()
        {
            //try
            //{
            string MaxidM;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            SqlCommand sqlcmd = new SqlCommand("select MAX(idMoshtari) from Moshtari", con);
            MaxidM = Convert.ToString(sqlcmd.ExecuteScalar());
            if (MaxidM == "")
            {
                txtIdMoshtari.Text = "1";
            }
            else
            {
                Int64 b = 1 + Int64.Parse(MaxidM);
                txtIdMoshtari.Text = b.ToString();
            }
            con.Close();
            //}
            //catch (Exception)
            //{
            //}
        }
        void Save()
        {
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            //SqlCommand Count = new SqlCommand("select Count(*) from FactorFroosh ", con);
            //int c = Convert.ToInt64(Count.ExecuteScalar());
            //if (c >= 20)
            //{
            //    MessageBox.Show("You are using the trial version.Please purchase the original version");
            //    return;
            //}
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
                MessageBox.Show("این کد فاکتور قبلا استفاده شده است");
                con.Close();
                dr.Close();
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnAdd.Enabled = true;
                btnPrint.Enabled = false;
                btnSanad.Enabled = false;
                return;
            }
            dr.Close();
            con.Close();
            //***************************
            cmd.CommandText = "select * From Moshtari where NameMoshtari=N'" + txtNameMoshtari.Text + "'";
            SqlDataReader drm;
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            drm = cmd.ExecuteReader();
            if (drm.Read())
            {
                drm.Close();
            }
            else
            {
                dr.Close();
                drm.Close();
                MaxIdMoshtari();

                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "insert into Moshtari (idMoshtari,NameMoshtari,NooMoshtari,Tel,Mobile,Bedehkar,Bestankar,id)values (@idm,@a,@b,@c,@d,@e,@f,@id)";
                cmd.Parameters.AddWithValue("@idm", txtIdMoshtari.Text);
                cmd.Parameters.AddWithValue("@a", txtNameMoshtari.Text);
                cmd.Parameters.AddWithValue("@b", "خریدار");
                cmd.Parameters.AddWithValue("@c", 0);
                cmd.Parameters.AddWithValue("@d", txtMobile.Text);
                cmd.Parameters.AddWithValue("@e", 0);
                cmd.Parameters.AddWithValue("@f", 0);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                drm.Close();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            dr.Close();
            drm.Close();
            con.Close();
            //***************************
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

                if (cmbPayWay.SelectedIndex == 1)
                {
                    Debit();
                }
                //***********************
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
                    con.Close();
                }
                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCodeFactor.Text == "")
            {
                MessageBox.Show("کد فاکتور وارد نشده است");
                return;
            }
            if (txtNameMoshtari.Text == "")
            {
                MessageBox.Show("مشتری انتخاب نشده است");
                return;
            }
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("کالایی به فاکتور افزوده نشده است");
                return;
            }
            Save();
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = false;
            btnPrint.Enabled = true;
            btnSanad.Enabled = true;

            //if (cmbPayWay.SelectedIndex == 0)
            //{
            //    btnSanad.Enabled = false;
            //}

            if (txtMandeh.Text == "0")
                btnSanad.Enabled = false;
            if (txtMandeh.Text != "0")
                btnSanad.Enabled = true;
        }

        private void buttonX5_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void btnPardakht_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    frmDaryaft frm = new frmDaryaft(dt, bs.Position);
            //    frm.txtTozih.Text = "دریافت نقد مبلغ فاکتور فروش به شماره فاکتور" + txtCodeFactor.Text;
            //    frm.txtIdMoshtari.Text = txtIdMoshtari.Text;
            //    frm.txtNameMoshtari.Text = txtNameMoshtari.Text;
            //    frm.txtMablagh.Text = txtJameKol.Text;
            //    frm.mskTarikh.Text = mskTarikh.Text;
            //    // frm.lblMandeh.Text = txtJameKol.Text;
            //    frm.lblCodeFactor.Text = txtCodeFactor.Text;
            //    frm.ShowDialog();
            //}
            //catch (Exception)
            //{

            //}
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
                    frm.lblState.Text = "1";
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
                    frm.lblState.Text = "1";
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
        void Debit()
        {
            //try
            //{
            string Bedehkar;
            string Bestankar;
            Int64 MablaghVariz;
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            };
            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'", con);
            Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری
            MablaghVariz = Convert.ToInt64(txtMandeh.Text.Replace(",", ""));//مبلغ واریزی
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
                // return;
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
                // return;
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
                // return;
            }
            //*********محاسبات بدهکاری**************
            if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            {
                Int64 BedehkarNew = MablaghVariz + Int64.Parse(Bedehkar);
                string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(txtIdMoshtari.Text) + "'";
                SqlCommand com1 = new SqlCommand(updateBedehkar, con);
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                };
                com1.ExecuteNonQuery();
                con.Close();
                // return;
            }
        }
        private void buttonX6_Click(object sender, EventArgs e)
        {
            Debit();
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

        private void txtIdMoshtari_Enter(object sender, EventArgs e)
        {
            //frmListMoshtari frm = new frmListMoshtari();
            //frm.label1.Text = "فروش";
            //frm.ShowDialog();
        }

        private void txtIdKala_Enter(object sender, EventArgs e)
        {
            //frmListKala frm = new frmListKala();
            //frm.label1.Text = "فروش";
            //frm.ShowDialog();
        }

        private void frmFroosh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                if (txtNameMoshtari.Text == "")
                {
                    MessageBox.Show("مشتری انتخاب نشده است");
                    return;
                }
                if (dgvFactor.RowCount == 0)
                {
                    MessageBox.Show("کالایی به فاکتور افزوده نشده است");
                    return;
                }
                Save();
                btnSave.Enabled = false;
                btnDelete.Enabled = false;
                btnAdd.Enabled = false;
                btnPrint.Enabled = true;
                btnSanad.Enabled = true;
            }
            if (e.KeyCode == Keys.Enter)
            {
                Add();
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
                MaxId();
                Clear();
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnAdd.Enabled = true;
                btnPrint.Enabled = false;
                btnSanad.Enabled = false;
                try { dgvFactor.Rows.Clear(); } catch { }
            }

            if (e.KeyCode == Keys.F4)
            {
                Sanad();
            }

            if (e.Control && e.KeyCode == Keys.M)
            {
                frmListMoshtari frm = new frmListMoshtari();
                frm.label1.Text = "فروش";
                frm.ShowDialog();
            }

            if (e.Control && e.KeyCode == Keys.K)
            {
                frmListKala frm = new frmListKala();
                frm.label1.Text = "فروش";
                frm.ShowDialog();
            }

        }

        private void txtIdMoshtari_ValueChanged(object sender, EventArgs e)
        {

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
              //  txtBarCode.Text = dr["BarCode"].ToString();
                dr.Close();
            }
            else
            {
                txtBarCode.Text = "";
                txtBarCode.Focus();
                MessageBox.Show("اطلاعاتی برای بار کد وارد شده پیدا نشد");
                dr.Close();
            }
            con.Close();
            dr.Close();
        }

        private void txtBarCode_ValueChanged(object sender, EventArgs e)
        {
            //SqlDataReader dr;

            //cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "select * from Kala where BarCode=@S";
            //cmd.Parameters.AddWithValue("@S", txtBarCode.Text);
            //if (con.State != ConnectionState.Open)
            //{
            //    con.Open();
            //}
            //dr = cmd.ExecuteReader();

            //if (dr.Read())
            //{

            //    txtIdKala.Text = dr["IdKala"].ToString();
            //    txtNameKala.Text = dr["NameKala"].ToString();
            //    txtTedad.Text = dr["MojodiKol"].ToString();
            //    lblTedad.Text = dr["MojodiKol"].ToString();
            //    txtGeymatKharid.Text = dr["GeymatKharid"].ToString();
            //    txtGeymatFroosh.Text = dr["GeymatFroosh"].ToString();
            //    txtBarCode.Text = dr["BarCode"].ToString();
            //    dr.Close();
            //}
            //else
            //{
            //    dr.Close();
            //}
            //con.Close();
            //dr.Close();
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

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            Mandeh1();
        }

        private void txtBarCode_TextChanged(object sender, EventArgs e)
        {
 

            SqlDataReader dr;

            cmd = new SqlCommand();
            cmd.Parameters.Clear();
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

        private void txtIdKala_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtJameKolDebit_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKolDebit.Text))
            {
                txtJameKolDebit.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKolDebit.Text.Replace(",", "")));
                txtJameKolDebit.Select(txtJameKolDebit.TextLength, 0);
            }
        }

        private void txtMandeh_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMandeh.Text))
            {
                txtMandeh.Text = string.Format("{0:n0}", Convert.ToInt64(txtMandeh.Text.Replace(",", "")));
                txtMandeh.Select(txtMandeh.TextLength, 0);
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

        private void txtGeymatKharid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtGeymatFroosh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }

        private void txtMaliyat_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtJameKolCash_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKolCash.Text))
            {
                txtJameKolCash.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKolCash.Text.Replace(",", "")));
                txtJameKolCash.Select(txtJameKolCash.TextLength, 0);
            }
        }

        private void txtJameKol_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJameKol.Text))
            {
                txtJameKol.Text = string.Format("{0:n0}", Convert.ToInt64(txtJameKol.Text.Replace(",", "")));
                txtJameKol.Select(txtJameKol.TextLength, 0);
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

        private void groupPanel8_Click(object sender, EventArgs e)
        {

        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\FactorFroosh" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");
                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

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
                cmd.Parameters.Clear();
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
                    Report.Compile();
                    Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                    Report["IdMoshtari"] = IdM;
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);

                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "docx";
                    Report.ExportDocument(StiExportFormat.Word2007, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                else
                {
                    MessageBox.Show("این کد ثبت نشده است");
                    con.Close();
                    dr.Close();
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
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);
                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "pdf";
                    Report.ExportDocument(StiExportFormat.Pdf, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                dr.Close();
            }
            else
            {
                MessageBox.Show("این کد ثبت نشده است");
                con.Close();
   
                return;
            }
            con.Close();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\FactorFroosh" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");
                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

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
                    Report.Compile();
                    Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                    Report["IdMoshtari"] = IdM;
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);
                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "xls";
                    Report.ExportDocument(StiExportFormat.Excel, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                else
                {
                    MessageBox.Show("این کد ثبت نشده است");
                    dr.Close();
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
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);
                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "docx";
                    Report.ExportDocument(StiExportFormat.Word2007, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                dr.Close();
            }
            else
            {
                MessageBox.Show("این کد ثبت نشده است");

                con.Close();
                return;
            }

            con.Close();
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\FactorFroosh" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");
                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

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
                    Report.Compile();
                    Report["CodeFactor"] = Convert.ToInt64(txtCodeFactor.Text);
                    Report["IdMoshtari"] = IdM;
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);

                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "docx";
                    Report.ExportDocument(StiExportFormat.Word2007, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                else
                {
                    MessageBox.Show("این کد ثبت نشده است");
                    dr.Close();
                    con.Close();
                    return;
                }
                con.Close(); dr.Close();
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
                    Report["Address"] = Address;
                    Report["Tel"] = Tel;
                    Report["Mobile"] = Mobile;
                    Report["Froshgah"] = Froshgah;
                    Report["lblEnd"] = Convert.ToInt64(JameKol);

                    Report.Render(false);
                    string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";
                    file += "docx";
                    Report.ExportDocument(StiExportFormat.Word2007, file);
                    MessageBox.Show("با موفقیت ذخیره شد");
                    con.Close();
                }
                dr.Close();
            }
            else
            {
                MessageBox.Show("این کد ثبت نشده است");
                con.Close(); 
                return;
            }
            con.Close(); 
        }

        private void txtNameKala_TextChanged(object sender, EventArgs e)
        {
            //SqlDataReader dr;

            //cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "select * from Kala where NameKala=@S";
            //cmd.Parameters.AddWithValue("@S", txtNameKala.Text);
            //if (con.State != ConnectionState.Open)
            //{
            //    con.Open();
            //}
            //dr = cmd.ExecuteReader();

            //if (dr.Read())
            //{

            //    txtIdKala.Text = dr["IdKala"].ToString();
            //    txtNameKala.Text = dr["NameKala"].ToString();
            //    txtTedad.Text = dr["MojodiKol"].ToString();
            //    lblTedad.Text = dr["MojodiKol"].ToString();
            //    txtGeymatKharid.Text = dr["GeymatKharid"].ToString();
            //    txtGeymatFroosh.Text = dr["GeymatFroosh"].ToString();
            //    txtBarCode.Text = dr["BarCode"].ToString();
            //    dr.Close();
            //}
            //else
            //{
            //    //txtIdKala.Text = "";
            //    //txtIdKala.Focus();
            //   // MessageBox.Show("اطلاعاتی برای کد وارد شده پیدا نشد");
            //    dr.Close();
            //}
            //con.Close();
            //dr.Close();
        }

        private void frmFroosh_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
    }
}
