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
    public partial class frmBackFroosh : Office2007Form
    {
        public frmBackFroosh()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        string idForoshgah = Convert.ToString(IdClass.idF1);

        void Display2()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select FactorFroosh.CodeFactor,FactorFrooshSub.IdKala,NameKala,FactorFrooshSub.Tedad,FactorFrooshSub.GeymatFroosh,Discount,GeymatKolFroosh,Darsad from FactorFroosh,FactorFrooshSub,Kala where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and FactorFrooshSub.idKala=Kala.Idkala and FactorFrooshSub.id=Kala.id and FactorFroosh.id=FactorFrooshSub.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "FactorFroosh");
            dgvFactor.DataSource = ds;
            dgvFactor.DataMember = "FactorFroosh";
        }

        private void frmBackFroosh_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
            Display2();

            dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
            dgvFactor.Columns[1].HeaderText = "کد کالا";
            dgvFactor.Columns[2].HeaderText = "نام کالا";
            dgvFactor.Columns[3].HeaderText = "تعداد";
            dgvFactor.Columns[4].Visible = false;
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[6].Visible = false;
            dgvFactor.Columns[7].Visible = false;
            dgvFactor.Columns[3].Width = 60;
            dgvFactor.Columns[1].Width = 80;
            dgvFactor.Columns[2].Width = 150;
            dgvFactor.Columns[7].Width = 120;
        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {
            if (txt1.Text=="")
            {
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand();
                adp.SelectCommand.Connection = con;
                adp.SelectCommand.CommandText = "select  FactorFroosh.CodeFactor,FactorFrooshSub.IdKala,NameKala,FactorFrooshSub.Tedad,FactorFrooshSub.GeymatFroosh,Discount,GeymatKolFroosh,Darsad from FactorFroosh,FactorFrooshSub,kala where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and FactorFrooshSub.idKala=Kala.Idkala and FactorFrooshSub.id=Kala.id and FactorFroosh.id=FactorFrooshSub.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "' and NameKala Like  '%' + @D +'%'";
                adp.SelectCommand.Parameters.AddWithValue("@D", txt2.Text + "%");
                adp.Fill(ds, "FactorFroosh");
                dgvFactor.DataSource = ds;
                dgvFactor.DataMember = "FactorFroosh";

                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "کد کالا";
                dgvFactor.Columns[2].HeaderText = "نام کالا";
                dgvFactor.Columns[3].HeaderText = "تعداد";
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[7].Visible = false;
                dgvFactor.Columns[3].Width = 60;
                dgvFactor.Columns[1].Width = 80;
                dgvFactor.Columns[2].Width = 150;
                dgvFactor.Columns[7].Width = 120;
            }
            if (txt1.Text != "")
            {
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand();
                adp.SelectCommand.Connection = con;
                adp.SelectCommand.CommandText = "select  FactorFroosh.CodeFactor,FactorFrooshSub.IdKala,NameKala,FactorFrooshSub.Tedad,FactorFrooshSub.GeymatFroosh,Discount,GeymatKolFroosh,Darsad from FactorFroosh,FactorFrooshSub,kala where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and FactorFrooshSub.idKala=Kala.Idkala and FactorFrooshSub.id=Kala.id and FactorFroosh.id=FactorFrooshSub.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "' and NameKala Like  '%' + @D +'%' AND FactorFroosh.CodeFactor Like '%' + @F +'%' ";
                adp.SelectCommand.Parameters.AddWithValue("@D", txt2.Text + "%");
                adp.SelectCommand.Parameters.AddWithValue("@F", txt1.Text + "%");
                adp.Fill(ds, "FactorFroosh");
                dgvFactor.DataSource = ds;
                dgvFactor.DataMember = "FactorFroosh";

                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "کد کالا";
                dgvFactor.Columns[2].HeaderText = "نام کالا";
                dgvFactor.Columns[3].HeaderText = "تعداد";
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[7].Visible = false;
                dgvFactor.Columns[3].Width = 60;
                dgvFactor.Columns[1].Width = 80;
                dgvFactor.Columns[2].Width = 150;
                dgvFactor.Columns[7].Width = 120;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
               
                Int64 x = Convert.ToInt64(dgvFactor.SelectedCells[0].Value);
                cmd.Connection = con;
                cmd.Parameters.Clear();
                cmd.CommandText = "delete from FactorFroosh where CodeFactor =@s";
                cmd.Parameters.AddWithValue("@s", x);
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                Display2();
                MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void dgvFactor_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                txt1.Text = dgvFactor[0, dgvFactor.CurrentRow.Index].Value.ToString();
                txtIdKala.Text = dgvFactor[1, dgvFactor.CurrentRow.Index].Value.ToString();
                txtNameKala.Text = dgvFactor[2, dgvFactor.CurrentRow.Index].Value.ToString();
                txtTedad.Text = dgvFactor[3, dgvFactor.CurrentRow.Index].Value.ToString();
                lblTedad.Text = dgvFactor[3, dgvFactor.CurrentRow.Index].Value.ToString();

                dblKharid.Text = dgvFactor[7, dgvFactor.CurrentRow.Index].Value.ToString();
                txtDiscount.Text = dgvFactor[5, dgvFactor.CurrentRow.Index].Value.ToString();

          
            }
            catch (Exception)
            {

            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonX3_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt64(txtTedad.Text) > Convert.ToInt64(lblTedad.Text))
            {
                MessageBox.Show("تعداد برگشتی نمی تواند بیشتر از تعداد موجود در فاکتور باشد");
                return;
            }
            if (dgvFactor.RowCount == 0)
            {
                MessageBox.Show("موردی برای برگشت وجود ندارد");
                return;
            }
            con.Close();
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }

            string TedadAnbar;
            Int64 TedadBargashti;
            TedadBargashti = Convert.ToInt64(txtTedad.Text);//تعداد کالای برگشتی

            SqlCommand sqlcmd = new SqlCommand("select MojodiKol from Kala where IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            TedadAnbar = Convert.ToString(sqlcmd.ExecuteScalar());//تعداد کالای مورد  نظر در انبار
            SqlCommand cmdKhroj = new SqlCommand("select Khroj from Kala where idKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            string Khroj = Convert.ToString(cmdKhroj.ExecuteScalar());//خروجی فعلی در انبار
            Int64 KhrojJadid = Int64.Parse(Khroj) - TedadBargashti;//تعداد خروجی کل جدید

            SqlCommand sqlcmdtedad = new SqlCommand("select Tedad from FactorFrooshSub  where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            Int64 TedadFactor = Convert.ToInt64(sqlcmdtedad.ExecuteScalar());//تعداد کالای مورد نظر در فاکتور

            Int64 TedadFactorNew = TedadFactor - TedadBargashti;//تعداد در فاکتور- تعداد برگشتی= تعداد جدید در فاکتور
            Int64 TedadAnbarNew = Int64.Parse(TedadAnbar) + Convert.ToInt64(txtTedad.Text);//تعداد در انبار+تعداد برگشتی=تعدا جدید در انبار
            //********تعداد جدید در انبار*****************
            string updatequery = "update Kala set MojodiKol =" + TedadAnbarNew + ",Khroj='" + KhrojJadid + "' where IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            SqlCommand com = new SqlCommand(updatequery, con);
            com.ExecuteNonQuery();
            //********تعداد جدید در فاکتور*****************
            string updatequery1 = "update [FactorFrooshSub] set Tedad = " + TedadFactorNew + " where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            SqlCommand com1 = new SqlCommand(updatequery1, con);
            com1.ExecuteNonQuery();
            //********حذف کالای مورد نظر از فاکتور در صورتی که تعداد آن صفر باشد*****************
            //string updatequery2 = "delete [FactorFroosh]  where Tedad<=0 and codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            //SqlCommand com2 = new SqlCommand(updatequery2, con);
            //com2.ExecuteNonQuery();
            //********محاسبه مقدار جدید برای فیلد برگشتی در فاکتور*****************
            string BargashtiFactor;
            Int64 BargashtiFactorNew;
            SqlCommand sqlBR = new SqlCommand("select Bargashti from FactorFrooshSub  where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            BargashtiFactor = Convert.ToString(sqlBR.ExecuteScalar());//برگشتی فعلی در فاکتور
            BargashtiFactorNew = Int64.Parse(BargashtiFactor) + Convert.ToInt64(txtTedad.Text);//برگشتی فعلی در فاکتور + تعداد برگشتی مورد نظر=برگشتی جدید در فاکتور
            //********تعداد جدید برگشتی در فاکتور*****************
            string updateBRNew = "update FactorFrooshSub set Bargashti=" + BargashtiFactorNew + " where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            SqlCommand com7 = new SqlCommand(updateBRNew, con);
            com7.ExecuteNonQuery();

            //********ویرایش قیمت کل فروش محصول برگشتی*****************
            string updateGeymatKol = "update FactorFrooshSub set GeymatKolFroosh=(select (Tedad*GeymatFroosh)) where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            SqlCommand com8 = new SqlCommand(updateGeymatKol, con);
            com8.ExecuteNonQuery();
            //*******************
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            string GKolFr;//قیمت کل فروش بدون تخفیف
            SqlCommand sqlGKolFr = new SqlCommand("select GeymatKolFroosh from FactorFrooshSub where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "' ", con);
            GKolFr = Convert.ToString(sqlGKolFr.ExecuteScalar());//قیمت کل فروش بدون تخفیف

            SqlCommand cmdtedad = new SqlCommand("select Tedad from FactorFrooshSub  where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'", con);
            Int64 TedadNew = Convert.ToInt64(cmdtedad.ExecuteScalar());//تعداد کالای مورد نظر در فاکتور

            Int64 DiscountAll = (Convert.ToInt64(txtDiscount.Text.Replace(",", "")) * Convert.ToInt64(TedadNew));

            Int64 GKolFFinal;//قیمت کل فروش با تخفیف
            GKolFFinal = Int64.Parse(GKolFr) - DiscountAll;
            //****ویرایش قیمت کل فروش****
            string updateGKolFFinal = "update FactorFrooshSub set GeymatKolFroosh=" + GKolFFinal + " where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            SqlCommand comGKolFFinal = new SqlCommand(updateGKolFFinal, con);
            comGKolFFinal.ExecuteNonQuery();

            //********ویرایش قیمت کل خرید محصول برگشتی*****************
            string updateGeymatKolKharid = "update FactorFrooshSub set GeymatKolKharid=(select (Tedad*GeymatKharid)) where codefactor=" + txt1.Text + " and IdKala='" + Convert.ToInt64(txtIdKala.Text) + "'";
            SqlCommand com10 = new SqlCommand(updateGeymatKolKharid, con);
            com10.ExecuteNonQuery();
            //********ویرایش مبلغ کل کالاهای فاکتور*****************
            string UpdateMablaghFactor = "update FactorFroosh set MablaghFactor=(select sum(GeymatKolFroosh) from FactorFrooshSub where CodeFactor='" + Convert.ToInt64(txt1.Text) + "')  where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'";
            SqlCommand comMablaghFactor = new SqlCommand(UpdateMablaghFactor, con);
            comMablaghFactor.ExecuteNonQuery();
            //********محاسبه و ویرایش مالیات خرید جدید برای فاکتور*****************
            string JameKolKala, MaliyatOld;
            SqlCommand cmdJameKala = new SqlCommand("select MablaghFactor from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);
            SqlCommand cmdMaliyat = new SqlCommand("select MaliyatFactor from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);
            MaliyatOld = Convert.ToString(cmdMaliyat.ExecuteScalar());//مالیات قدیم
            JameKolKala = Convert.ToString(cmdJameKala.ExecuteScalar());//جمع کل کالاهای فاکتور
            Int64 MaliyatNew = Convert.ToInt64(dblKharid.Value * Convert.ToInt64(JameKolKala))/100;//محاسبه مالیات برای مجموع کل کالاها

            string UpdateMaliyat = "update FactorFroosh set MaliyatFactor='" + MaliyatNew + "' where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'";
            SqlCommand comMaliyat = new SqlCommand(UpdateMaliyat, con);
            comMaliyat.ExecuteNonQuery();
            //***محاسبه و ویرایش جمع نهایی فاکتور با احتساب مالیات جدید***
            Int64 Hazineh, Takhfif, JameKala, JameKol;

            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select HazinehFactor,TakhfifFactor,MablaghFactor from FactorFroosh where CodeFactor=@M";
            cmd.Parameters.AddWithValue("@M", txt1.Text);
            SqlDataReader dr;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                Hazineh = Convert.ToInt64(dr["HazinehFactor"]);
                Takhfif = Convert.ToInt64(dr["TakhfifFactor"]);
                JameKala = Convert.ToInt64(dr["MablaghFactor"]);
                JameKol = (JameKala + Hazineh + MaliyatNew) - Takhfif;
                label3.Text = JameKol.ToString();
            }
            con.Close();
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            //*****************************************

            string UpdateFactor6 = "update FactorFroosh set JameFactor='" + label3.Text + "'  where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'";
            SqlCommand comFactor6 = new SqlCommand(UpdateFactor6, con);
            comFactor6.ExecuteNonQuery();
            //*****************************************
            SqlCommand cmdPayWay = new SqlCommand("select PayWay from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);
            SqlCommand cmdPaid = new SqlCommand("select Paid from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);
            SqlCommand cmdMandeh = new SqlCommand("select Mandeh from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);

            string PayWay = Convert.ToString(cmdPayWay.ExecuteScalar());//نوع فاکتور
            string Paid = Convert.ToString(cmdPaid.ExecuteScalar());//پرداختی
            string Mandeh = Convert.ToString(cmdMandeh.ExecuteScalar());//مانده قبلی فاکتور
            txtMandehOld.Text = Mandeh;
            if (PayWay=="نسیه")
            {
                Int64 MandehNew = Convert.ToInt64(label3.Text) - Convert.ToInt64(Paid);//مانده جدید فاکتور
                string UpdateMandeh = "update FactorFroosh set Mandeh='" + MandehNew + "'  where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'";
                SqlCommand comMandeh = new SqlCommand(UpdateMandeh, con);
                comMandeh.ExecuteNonQuery();

                txtMandeh.Text = MandehNew.ToString();//مانده جدید

                DebitDelete();
            }
            MessageBox.Show("عملیات برگشت کالا با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            Display2();
            dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
            dgvFactor.Columns[1].HeaderText = "کد کالا";
            dgvFactor.Columns[2].HeaderText = "نام کالا";
            dgvFactor.Columns[3].HeaderText = "تعداد";
            dgvFactor.Columns[4].Visible = false;
            dgvFactor.Columns[5].Visible = false;
            dgvFactor.Columns[6].Visible = false;
            dgvFactor.Columns[7].Visible = false;
            dgvFactor.Columns[3].Width = 60;
            dgvFactor.Columns[1].Width = 80;
            dgvFactor.Columns[2].Width = 150;
            dgvFactor.Columns[7].Width = 120;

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
            SqlCommand cmdidM = new SqlCommand("select idMoshtari from FactorFroosh where CodeFactor='" + Convert.ToInt64(txt1.Text) + "'", con);
            string idM = Convert.ToString(cmdidM.ExecuteScalar());//کد مشتری

            SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(idM) + "'", con);
            SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(idM) + "'", con);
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
                string updateBestankar = "update Moshtari set Bestankar ='" + MablaghVariz + "' where IdMoshtari='" + Convert.ToInt64(idM) + "'";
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
                string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(idM) + "'";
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
             if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            {
                Int64 BedehkarNew = MablaghVariz + Int64.Parse(Bestankar);
                string updateBedehkar = "update Moshtari set Bestankar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(idM) + "'";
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
                string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(idM) + "'";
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
                string updateBestankar = "update Moshtari set Bestankar ='" + BedehkarNew + "',Bedehkar ='" + 0 + "' where IdMoshtari='" + Convert.ToInt64(idM) + "'";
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
 
        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDiscount.Text))
            {
                txtDiscount.Text = string.Format("{0:n0}", Convert.ToInt64(txtDiscount.Text.Replace(",", "")));
                txtDiscount.Select(txtDiscount.TextLength, 0);
            }
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {
            if (txt2.Text=="")
            {
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand();
                adp.SelectCommand.Connection = con;
                adp.SelectCommand.CommandText = "select  FactorFroosh.CodeFactor,FactorFrooshSub.IdKala,NameKala,FactorFrooshSub.Tedad,FactorFrooshSub.GeymatFroosh,Discount,GeymatKolFroosh,Darsad from FactorFroosh,FactorFrooshSub,kala where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and FactorFrooshSub.idKala=Kala.Idkala and FactorFrooshSub.id=Kala.id and FactorFroosh.id=FactorFrooshSub.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "' and FactorFroosh.CodeFactor Like '%' + @N +'%' ";
                adp.SelectCommand.Parameters.AddWithValue("@N", txt1.Text + "%");
                adp.Fill(ds, "FactorFroosh");
                dgvFactor.DataSource = ds;
                dgvFactor.DataMember = "FactorFroosh";

                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "کد کالا";
                dgvFactor.Columns[2].HeaderText = "نام کالا";
                dgvFactor.Columns[3].HeaderText = "تعداد";
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[7].Visible = false;
                dgvFactor.Columns[3].Width = 60;
                dgvFactor.Columns[1].Width = 80;
                dgvFactor.Columns[2].Width = 150;
                dgvFactor.Columns[7].Width = 120;
            }
            if (txt2.Text !="")
            {
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = new SqlCommand();
                adp.SelectCommand.Connection = con;
                adp.SelectCommand.CommandText = "select  FactorFroosh.CodeFactor,FactorFrooshSub.IdKala,NameKala,FactorFrooshSub.Tedad,FactorFrooshSub.GeymatFroosh,Discount,GeymatKolFroosh,Darsad from FactorFroosh,FactorFrooshSub,kala where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and FactorFrooshSub.idKala=Kala.Idkala and FactorFrooshSub.id=Kala.id and FactorFroosh.id=FactorFrooshSub.id and FactorFroosh.id='" + Convert.ToInt64(idForoshgah) + "' and NameKala Like  '%' + @D +'%' AND FactorFroosh.CodeFactor Like '%' + @F +'%' ";
                adp.SelectCommand.Parameters.AddWithValue("@D", txt2.Text + "%");
                adp.SelectCommand.Parameters.AddWithValue("@F", txt1.Text + "%");
                adp.Fill(ds, "FactorFroosh");
                dgvFactor.DataSource = ds;
                dgvFactor.DataMember = "FactorFroosh";

                dgvFactor.Columns[0].HeaderText = "شماره فاکتور";
                dgvFactor.Columns[1].HeaderText = "کد کالا";
                dgvFactor.Columns[2].HeaderText = "نام کالا";
                dgvFactor.Columns[3].HeaderText = "تعداد";
                dgvFactor.Columns[4].Visible = false;
                dgvFactor.Columns[5].Visible = false;
                dgvFactor.Columns[6].Visible = false;
                dgvFactor.Columns[7].Visible = false;

                dgvFactor.Columns[1].Width = 80;
                dgvFactor.Columns[3].Width = 60;
                dgvFactor.Columns[2].Width = 150;
                dgvFactor.Columns[7].Width = 120;
            }
    
        }

        private void dgvFactor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 5 && e.RowIndex != this.dgvFactor.NewRowIndex || e.ColumnIndex == 6 && e.RowIndex != this.dgvFactor.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }
    }
}
