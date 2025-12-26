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
    public partial class frmSood : Office2007Form
    {
        public frmSood()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        string idForoshgah = Convert.ToString(IdClass.idF1);


        private void frmSood_Load(object sender, EventArgs e)
        {
            //try
            //{  

            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskTarikh1.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskTarikh2.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            //}
            //catch { }
        }

        private void mskTarikh1_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    Display();
            //    Display1();
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
            //}
        }

        private void mskTarikh2_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    Display();
            //    Display1();
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("لطفا یک بار روی شماره فاکتور کلیک کنید");
            //}
        }

        private void btnSood_Click(object sender, EventArgs e)
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            //*******************************عملکرد فروش*********************************************
            string GKolFr;//قیمت کل فروش
            SqlCommand sqlGKolFr = new SqlCommand("select sum(GeymatKolFroosh) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolFr = Convert.ToString(sqlGKolFr.ExecuteScalar());//قیمت کل فروش

            string GKolkh;//قیمت کل خرید
            SqlCommand sqlGKolkh = new SqlCommand("select sum(GeymatKolKharid) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolkh = Convert.ToString(sqlGKolkh.ExecuteScalar());//قیمت کل خرید

            string GKolTakhfif;//مبلغ کل تخفیفات
            SqlCommand sqlGKolTakhfif = new SqlCommand("select sum(TakhfifFactor) from FactorFroosh where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolTakhfif = Convert.ToString(sqlGKolTakhfif.ExecuteScalar());//مبلغ کل تخفیفات

            string GKolHazineh;//مبلغ کل هزینه ها
            SqlCommand sqlGKolHazineh = new SqlCommand("select sum(HazinehFactor) from FactorFroosh where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolHazineh = Convert.ToString(sqlGKolHazineh.ExecuteScalar());//مبلغ کل هزینه ها

            string JameFactor;//جمع کل فروش
            SqlCommand sqlJameFactor = new SqlCommand("select sum(JameFactor) from FactorFroosh where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            JameFactor = Convert.ToString(sqlJameFactor.ExecuteScalar());//جمع کل فروش

            string Maliyat;//جمع کل مالیات
            SqlCommand sqlMaliyat = new SqlCommand("select sum(MaliyatFactor) from FactorFroosh where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            Maliyat = Convert.ToString(sqlMaliyat.ExecuteScalar());//جمع کل مالیات

            string MandehFroosh;//جمع بستانکاری از فروش
            SqlCommand sqlMandehFroosh = new SqlCommand("select sum(Mandeh) from FactorFroosh where PayWay=N'"+"نسیه"+"' and TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            MandehFroosh = Convert.ToString(sqlMandehFroosh.ExecuteScalar());//جمع بستانکاری از فروش
            //**********************************
            if (GKolFr == "")
                GKolFr = "0";
            if (GKolkh == "")
                GKolkh = "0";
            if (GKolTakhfif == "")
                GKolTakhfif = "0";
            if (GKolHazineh == "")
                GKolHazineh = "0";
            if (JameFactor == "")
                JameFactor = "0";
            if (Maliyat == "")
                Maliyat = "0";
            if (MandehFroosh == "")
                MandehFroosh = "0";
            //**********************************
            Int64 Sood = 0;
            Sood = Convert.ToInt64(GKolFr) - Convert.ToInt64(GKolkh);
            lblSoodFroosh.Text = Sood.ToString("###,###,###,###,###,###,###");
            //**********************************
            Int64 KolFroosh = 0;
            KolFroosh = Convert.ToInt64(JameFactor);
            lblKolFroosh.Text = KolFroosh.ToString("###,###,###,###,###,###,###");
            //****************************************
            Int64 Khadamat = 0;
            Khadamat= Convert.ToInt64(GKolHazineh);
            lblKolKhadamat.Text = Khadamat.ToString("###,###,###,###,###,###,###");
            //****************************************
            Int64 Takhfif = 0;
            Takhfif = Convert.ToInt64(GKolTakhfif);
            lblKolTakhfif.Text = Takhfif.ToString("###,###,###,###,###,###,###");
            //*****************************************
            Int64 JameSood_va_Khadamat ;
            JameSood_va_Khadamat = Convert.ToInt64(Sood) + Convert.ToInt64(Khadamat);
            lblSoodKol.Text = JameSood_va_Khadamat.ToString("###,###,###,###,###,###,###");
            //*****************************************
            Int64 MaliyatKol;
            MaliyatKol = Convert.ToInt64(Maliyat);
            lblMaliyat.Text = MaliyatKol.ToString("###,###,###,###,###,###,###");
            //*****************************************
            Int64 MandehFrooshKol;
            MandehFrooshKol = Convert.ToInt64(MandehFroosh);
            lblBesFroosh.Text = MandehFrooshKol.ToString("###,###,###,###,###,###,###");
            //*******************************عملکرد خرید*********************************************
            string GKolTakhfifKharid;//مبلغ کل تخفیفات
            SqlCommand sqlGKolTakhfifKharid = new SqlCommand("select sum(TakhfifFactor) from FactorKharid where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolTakhfifKharid = Convert.ToString(sqlGKolTakhfifKharid.ExecuteScalar());//مبلغ کل تخفیفات

            string GKolHazinehKharid;//مبلغ کل هزینه ها
            SqlCommand sqlGKolHazinehKharid = new SqlCommand("select sum(HazinehFactor) from FactorKharid where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            GKolHazinehKharid = Convert.ToString(sqlGKolHazinehKharid.ExecuteScalar());//مبلغ کل هزینه ها

            string JameFactorKharid;//جمع کل خرید
            SqlCommand sqlJameFactorKharid = new SqlCommand("select sum(JameFactor) from FactorKharid where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            JameFactorKharid = Convert.ToString(sqlJameFactorKharid.ExecuteScalar());//جمع کل فروش

            string MaliyatKharid;//جمع کل مالیات
            SqlCommand sqlMaliyatKharid = new SqlCommand("select sum(MaliyatKharid) from FactorKharid where TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            MaliyatKharid = Convert.ToString(sqlMaliyatKharid.ExecuteScalar());//جمع کل مالیات

            string MandehKharid;//جمع بدهکاری از خرید
            SqlCommand sqlMandehKharid = new SqlCommand("select sum(Mandeh) from FactorKharid where PayWay=N'" + "نسیه" + "' and TarikhFactor between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            MandehKharid = Convert.ToString(sqlMandehKharid.ExecuteScalar());//جمع بدهکاری از خرید
            //**********************************
            if (GKolTakhfifKharid == "")
                GKolTakhfifKharid = "0";
            if (GKolHazinehKharid == "")
                GKolHazinehKharid = "0";
            if (JameFactorKharid == "")
                JameFactorKharid = "0";
            if (MaliyatKharid == "")
                MaliyatKharid = "0";
            if (MandehKharid == "")
                MandehKharid = "0";
            //**********************************
            Int64 KhadamatKharid = 0;
            KhadamatKharid = Convert.ToInt64(GKolHazinehKharid);
            lblSumHazinehKh.Text = KhadamatKharid.ToString("###,###,###,###,###,###,###");
            //****************************************
            Int64 KolKharid = 0;
            KolKharid = Convert.ToInt64(JameFactorKharid);
            lblSumKharid.Text = KolKharid.ToString("###,###,###,###,###,###,###");
            //****************************************
            Int64 TakhfifKharid = 0;
            TakhfifKharid = Convert.ToInt64(GKolTakhfifKharid);
            lblSumTakhfifKh.Text = TakhfifKharid.ToString("###,###,###,###,###,###,###");
            //*****************************************
            Int64 MaliyatKolKharid;
            MaliyatKolKharid = Convert.ToInt64(MaliyatKharid);
            lblSumMaliyatKh.Text = MaliyatKolKharid.ToString("###,###,###,###,###,###,###");
            //*****************************************
            Int64 MandehKharidKol;
            MandehKharidKol = Convert.ToInt64(MandehKharid);
            lblBedKharid.Text = MandehKharidKol.ToString("###,###,###,###,###,###,###");
            //*******************************عملکرد مالی*********************************************
            string Pardakht;//جمع کل پرداختی ها
            SqlCommand sqlPardakht = new SqlCommand("select sum(Mablagh) from PardakhtAzHesab where TarikhPardakht between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            Pardakht = Convert.ToString(sqlPardakht.ExecuteScalar());
            if (Pardakht == "")
                Pardakht = "0";
            Int64 PardakhtKol = 0;
            PardakhtKol = Convert.ToInt64(Pardakht);
            lblSumP.Text = PardakhtKol.ToString("###,###,###,###,###,###,###");
            //****************************************
            string Daryaft;//جمع کل دریافتی ها
            SqlCommand sqlDaryaft = new SqlCommand("select sum(Mablagh) from VarizBeHesab where TarikhVariz between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            Daryaft = Convert.ToString(sqlDaryaft.ExecuteScalar());
            if (Daryaft == "")
                Daryaft = "0";
            Int64 DaryaftKol = 0;
            DaryaftKol = Convert.ToInt64(Daryaft);
            lblSumD.Text = DaryaftKol.ToString("###,###,###,###,###,###,###");
            //****************************************
            string CHKD;//جمع کل چک دریافتی
            SqlCommand sqlCHKD = new SqlCommand("select sum(Mablagh) from CHKD where Tarikh between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            CHKD = Convert.ToString(sqlCHKD.ExecuteScalar());
            if (CHKD == "")
                CHKD = "0";
            Int64 CHKDKol = 0;
            CHKDKol = Convert.ToInt64(CHKD);
            lblSumCHKD.Text = CHKDKol.ToString("###,###,###,###,###,###,###");
            //****************************************
            string CHKP;//جمع کل چک پرداختی
            SqlCommand sqlCHKP = new SqlCommand("select sum(Mablagh) from CHKP where Tarikh between '" + mskTarikh1.Text + "' And '" + mskTarikh2.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
            CHKP = Convert.ToString(sqlCHKP.ExecuteScalar());
            if (CHKP == "")
                CHKP = "0";
            Int64 CHKPKol = 0;
            CHKPKol = Convert.ToInt64(CHKP);
            lblSumCHKP.Text = CHKPKol.ToString("###,###,###,###,###,###,###");
            //****************************************
            string Bed;//جمع کل بدهکاری
            SqlCommand sqlBed = new SqlCommand("select sum(Bedehkar) from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "'", con);
            Bed = Convert.ToString(sqlBed.ExecuteScalar());
            if (Bed == "")
                Bed = "0";
            Int64 BedKol = 0;
            BedKol = Convert.ToInt64(Bed);
            lblSumBed.Text = BedKol.ToString("###,###,###,###,###,###,###");
            //****************************************
            string Bes;//جمع کل بستانکاری
            SqlCommand sqlBes = new SqlCommand("select sum(Bestankar) from Moshtari where id='" + Convert.ToInt64(idForoshgah) + "'", con);
            Bes = Convert.ToString(sqlBes.ExecuteScalar());
            if (Bes == "")
                Bes = "0";
            Int64 BesKol = 0;
            BesKol = Convert.ToInt64(Bes);
            lblSumBes.Text = BesKol.ToString("###,###,###,###,###,###,###");
            //****************************************
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lblKolFroosh.Text == "")
            {
                lblKolFroosh.Text = "0";
            }
            if (lblSoodFroosh.Text == "")
            {
                lblSoodFroosh.Text = "0";
            }
            if (lblKolTakhfif.Text == "")
            {
                lblKolTakhfif.Text = "0";
            }
            if (lblKolKhadamat.Text == "")
            {
                lblKolKhadamat.Text = "0";
            }
            if (lblMaliyat.Text == "")
            {
                lblMaliyat.Text = "0";
            }
            if (lblSoodKol.Text == "")
            {
                lblSoodKol.Text = "0";
            }
            if (lblBesFroosh.Text == "")
            {
                lblBesFroosh.Text = "0";
            }
            //*********************************
            if (lblSumKharid.Text == "")
            {
                lblSumKharid.Text = "0";
            }
            if (lblSumTakhfifKh.Text == "")
            {
                lblSumTakhfifKh.Text = "0";
            }
            if (lblSumHazinehKh.Text == "")
            {
                lblSumHazinehKh.Text = "0";
            }
            if (lblSumMaliyatKh.Text == "")
            {
                lblSumMaliyatKh.Text = "0";
            }
            if (lblBedKharid.Text == "")
            {
                lblBedKharid.Text = "0";
            }
            //************************
            if (lblSumP.Text == "")
            {
                lblSumP.Text = "0";
            }
            if (lblSumD.Text == "")
            {
                lblSumD.Text = "0";
            }
            if (lblSumCHKP.Text == "")
            {
                lblSumCHKP.Text = "0";
            }
            if (lblSumCHKD.Text == "")
            {
                lblSumCHKD.Text = "0";
            }
            if (lblSumBed.Text == "")
            {
                lblSumBed.Text = "0";
            }
            if (lblSumBes.Text == "")
            {
                lblSumBes.Text = "0";
            }
            //************************
            StiReport Report = new StiReport();
            Report.Load("Report/rptSood.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["Tarikh1"] = mskTarikh1.Text;
            Report["Tarikh2"] = mskTarikh2.Text;
            //**************************
            Report["lblKolFroosh"] =Convert.ToInt64(lblKolFroosh.Text.Replace(",", ""));
            Report["lblSoodFroosh"] = Convert.ToInt64(lblSoodFroosh.Text.Replace(",", ""));
            Report["lblKolKhadamat"] = Convert.ToInt64(lblKolKhadamat.Text.Replace(",", ""));
            Report["lblKolTakhfif"] = Convert.ToInt64(lblKolTakhfif.Text.Replace(",", ""));
            Report["lblSoodKol"] = Convert.ToInt64(lblSoodKol.Text.Replace(",", ""));
            Report["KolMaliyat"] = Convert.ToInt64(lblMaliyat.Text.Replace(",", ""));
            Report["BesFroosh"] = Convert.ToInt64(lblBesFroosh.Text.Replace(",", ""));
            //**************************
            Report["SumKharid"] = Convert.ToInt64(lblSumKharid.Text.Replace(",", ""));
            Report["SumTakhfifKh"] = Convert.ToInt64(lblSumTakhfifKh.Text.Replace(",", ""));
            Report["SumHazinehKh"] = Convert.ToInt64(lblSumHazinehKh.Text.Replace(",", ""));
            Report["SumMaliyatKh"] = Convert.ToInt64(lblSumMaliyatKh.Text.Replace(",", ""));
            Report["BedKharid"] = Convert.ToInt64(lblBedKharid.Text.Replace(",", ""));
            //**************************
            Report["SumP"] = Convert.ToInt64(lblSumP.Text.Replace(",", ""));
            Report["SumD"] = Convert.ToInt64(lblSumD.Text.Replace(",", ""));
            Report["SumCHKP"] = Convert.ToInt64(lblSumCHKP.Text.Replace(",", ""));
            Report["SumCHKD"] = Convert.ToInt64(lblSumCHKD.Text.Replace(",", ""));
            Report["SumBed"] = Convert.ToInt64(lblSumBed.Text.Replace(",", ""));
            Report["SumBes"] = Convert.ToInt64(lblSumBes.Text.Replace(",", ""));

            Report.ShowWithRibbonGUI();
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
