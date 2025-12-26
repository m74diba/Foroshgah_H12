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
using Tulpep.NotificationWindow;

namespace Foroshgah
{
    public partial class Menu : Office2007Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        public string Password;
        public string CodeM;
        DataSet Display()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Karbar where id='" + Convert.ToInt64(idForoshgah) + "' and Password=" + Password, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Karbar");
            con.Close();
            return ds;
        }
        void DisplayCHKD()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select NameBank,Mablagh,SarResid,NameMoshtari,Vaziyat from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and SarResid = '" + lbldate.Text + "' and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "CHKD");
            dgvCHKD.DataSource = ds;
            dgvCHKD.DataMember = "CHKD";

            dgvCHKD.Columns[0].HeaderText = "موضوع";
            dgvCHKD.Columns[1].Visible = false;
            dgvCHKD.Columns[2].HeaderText = "سررسید";
            dgvCHKD.Columns[3].HeaderText = "نام مشتری";
            dgvCHKD.Columns[4].HeaderText = "وضعیت";

            dgvCHKD.Columns[0].Width = 200;
            dgvCHKD.Columns[3].Width = 200;
           // ********
            if (dgvCHKD.RowCount > 1)
            {
                PopupNotifier PN = new PopupNotifier();
                PN.TitleText = "یادآوری جدیدی دارید";
                PN.TitleColor = Color.Red;
                PN.ContentText = "برای امروز اعلان های جدیدی دارید لطفا مشاهده کنید";
                PN.ButtonBorderColor= Color.Blue;  
                PN.ButtonHoverColor= Color.Orange;
                PN.IsRightToLeft = true; 
                PN.BodyColor = Color.Orange;
                PN.ContentColor = Color.Black;
                PN.Delay = 20000;
                PN.Popup();
            }
           // ******
        }
        void DisplayCHKP()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select NameBank,Mablagh,SarResid,NameMoshtari,Vaziyat from CHKP,Moshtari where CHKP.idMoshtari=Moshtari.idMoshtari and SarResid = '" + lbldate.Text + "' and CHKP.id=Moshtari.id and CHKP.id='" + Convert.ToInt64(idForoshgah) + "'";
            adp.Fill(ds, "CHKP");
            dgvCHKP.DataSource = ds;
            dgvCHKP.DataMember = "CHKP";

            dgvCHKP.Columns[0].HeaderText = "نام بانک";
            dgvCHKP.Columns[1].HeaderText = "مبلغ چک";
            dgvCHKP.Columns[2].HeaderText = "سررسید";
            dgvCHKP.Columns[3].HeaderText = "نام مشتری";
            dgvCHKP.Columns[4].HeaderText = "وضعیت";

            dgvCHKP.Columns[0].Width = 200;
            dgvCHKP.Columns[3].Width = 200;

        }


        void Display1()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IdKala,NameGrooh,NameKala,GeymatKharid,GeymatFroosh,Vahed,MojodiKol,BarCode from Kala,Grooh where kala.idGrooh=Grooh.idGrooh and MojodiKol <= '9000000" + Tedad + "' and kala.id='" + Convert.ToInt64(idForoshgah) + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Kala");
            dgvKala.DataSource = ds.Tables["Kala"].DefaultView;
            con.Close();

            dgvKala.Columns[0].HeaderText = "کد";
            dgvKala.Columns[1].HeaderText = "گروه کالا";
            dgvKala.Columns[2].HeaderText = "نام کالا";
            dgvKala.Columns[3].Visible = false;
            dgvKala.Columns[4].Visible = false;
            dgvKala.Columns[5].HeaderText = "واحد";
            dgvKala.Columns[6].HeaderText = "موجودی";
            dgvKala.Columns[7].HeaderText = "آدرس کالا";
            dgvKala.Columns[0].Width = 50;
            dgvKala.Columns[1].Width = 130;
            dgvKala.Columns[2].Width = 170;
            dgvKala.Columns[5].Width = 70;
            dgvKala.Columns[7].Width = 140;
            //************
            for (int i = 0; i < dgvKala.Rows.Count; i++)
            {
                {
                    if (Convert.ToInt32(dgvKala.Rows[i].Cells[6].Value) <= 5)
                    {
                        dgvKala.Rows[i].DefaultCellStyle.BackColor = Color.Yellow;
                    }
                }
            }
            //************
        }

        string idForoshgah = Convert.ToString(IdClass.idF1);
        string Tedad;
      

        void Sood()
        {
            try
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
                //*******************************عملکرد فروش*********************************************
                string GKolFr;//قیمت کل فروش
                SqlCommand sqlGKolFr = new SqlCommand("select sum(GeymatKolFroosh) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor='" + lbldate.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                GKolFr = Convert.ToString(sqlGKolFr.ExecuteScalar());//قیمت کل فروش

                string GKolkh;//قیمت کل خرید
                SqlCommand sqlGKolkh = new SqlCommand("select sum(GeymatKolKharid) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor='" + lbldate.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                GKolkh = Convert.ToString(sqlGKolkh.ExecuteScalar());//قیمت کل خرید

                string JameFactor;//جمع کل فروش
                SqlCommand sqlJameFactor = new SqlCommand("select sum(JameFactor) from FactorFroosh where TarikhFactor='" + lbldate.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
                JameFactor = Convert.ToString(sqlJameFactor.ExecuteScalar());//جمع کل فروش

                if (GKolFr == "")
                    GKolFr = "0";
                if (GKolkh == "")
                    GKolkh = "0";
                if (JameFactor == "")
                    JameFactor = "0";

                Int64 KolFroosh = 0;
                KolFroosh = Convert.ToInt64(JameFactor);
                lblKolFroosh.Text = KolFroosh.ToString("###,###,###,###,###,###,###");

                Int64 Sood = 0;
                Sood = Convert.ToInt64(GKolFr) - Convert.ToInt64(GKolkh);
                lblSoodFroosh.Text = Sood.ToString("###,###,###,###,###,###,###");

            }
            catch (Exception) { }
        }   

        private void Menu_Load(object sender, EventArgs e)
        {
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            lbldate.Text = p.GetYear(DateTime.Now).ToString() + "/" + p.GetMonth(DateTime.Now).ToString("0#") + "/" + p.GetDayOfMonth(DateTime.Now).ToString("0#");

            try
            {
               
                Display1();
                DisplayCHKD();
                DisplayCHKP();
               
                switch (DateTime.Now.DayOfWeek)
                {
                    case DayOfWeek.Friday:
                        lblday.Text = "جمعه";
                        break;
                    case DayOfWeek.Monday:
                        lblday.Text = "دوشنبه";
                        break;
                    case DayOfWeek.Saturday:
                        lblday.Text = "شنبه";
                        break;
                    case DayOfWeek.Sunday:
                        lblday.Text = "یکشنبه";
                        break;
                    case DayOfWeek.Thursday:
                        lblday.Text = "پنجشنبه";
                        break;
                    case DayOfWeek.Tuesday:
                        lblday.Text = "سه شنبه";
                        break;
                    case DayOfWeek.Wednesday:
                        lblday.Text = "چهارشنبه";
                        break;
                }

            }
            catch { }

            lblNameFr.Text = IdClass.NameF1;



                if (AccessLevel.TN == 1)
                    btnSetting.Enabled = true;
                else
                    btnSetting.Enabled = false;

                if (AccessLevel.BK == 1)
                    btnBackUp.Enabled = true;
                else
                    btnBackUp.Enabled = false;

                if (AccessLevel.RS == 1)
                    btnRestore.Enabled = true;
                else
                    btnRestore.Enabled = false;

                if (AccessLevel.ADU == 1)
                    btnUser.Enabled = true;
                else
                    btnUser.Enabled = false;

                if (AccessLevel.UPU == 1)
                    btnUPP.Enabled = true;
                else
                    btnUPP.Enabled = false;

                if (AccessLevel.ADK == 1)
                    btnKala.Enabled = true;
                else
                    btnKala.Enabled = false;

                if (AccessLevel.ADM == 1)
                    btnMoshtari.Enabled = true;
                else
                    btnMoshtari.Enabled = false;

                if (AccessLevel.ADFKH == 1)
                {
                    btnKharid.Enabled = true;
                    btnKharid1.Enabled = true;
                    btnBackKharid.Enabled = true;
                }
                else
                {
                    btnKharid.Enabled = false;
                    btnKharid1.Enabled = false;
                    btnBackKharid.Enabled = false;
                }

                if (AccessLevel.ADFF == 1)
                {
                    btnForosh.Enabled = true;
                    btnForosh1.Enabled = true;
                    btnBackForosh.Enabled = true;
                }
                else
                {
                    btnForosh.Enabled = false;
                    btnForosh1.Enabled = false;
                    btnBackForosh.Enabled = false;
                }

                if (AccessLevel.ADD == 1)
                {
                    btnDaryaft.Enabled = true;
                    btnDaryaft1.Enabled = true;
                }
                else
                {
                    btnDaryaft.Enabled = false;
                    btnDaryaft1.Enabled = false;
                }

                if (AccessLevel.ADP == 1)
                {
                    btnPardakht.Enabled = true;
                    btnPardakht1.Enabled = true;
                }
                else
                {
                    btnPardakht.Enabled = false;
                    btnPardakht1.Enabled = false;
                }

                if (AccessLevel.ADCHKD == 1)
                {
                    btnCHKD.Enabled = true;
                    btnCHKD1.Enabled = true;
                }
                else
                {
                    btnCHKD.Enabled = false;
                    btnCHKD1.Enabled = false;
                }

                if (AccessLevel.ADCHKP == 1)
                {
                    btnCHKP.Enabled = true;
                    btnCHKP1.Enabled = true;
                }
                else
                {
                    btnCHKP.Enabled = false;
                    btnCHKP1.Enabled = false;
                }

           
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                lbltime.Text = DateTime.Now.Hour.ToString("0#");
                lbltime.Text += " : ";
                lbltime.Text += DateTime.Now.Minute.ToString("0#");
                lbltime.Text += " : ";
                lbltime.Text += DateTime.Now.Second.ToString("0#");
            }
            catch (Exception)
            {

            }
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            new frmInfo().ShowDialog();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            frm.lblFlag.Text = CodeM;
            frm.ShowDialog();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            new Restore().ShowDialog();
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            new BackUp().ShowDialog();
        }

        private void btnKala_Click(object sender, EventArgs e)
        {
            new frmKala(dt, bs.Position).ShowDialog();
        }

        private void btnGroup_Click(object sender, EventArgs e)
        {
            new frmGroup().ShowDialog();
        }

    

        private void btnListKala_Click(object sender, EventArgs e)
        {
            new frmListKala().Show();
        }

        private void btnKambod_Click(object sender, EventArgs e)
        {
            new frmKambood().ShowDialog();
        }

        private void btnMoshtari_Click(object sender, EventArgs e)
        {
            new frmMoshtari(dt, bs.Position).ShowDialog();
        }

        private void btnListMoshtari_Click(object sender, EventArgs e)
        {
            new frmListMoshtari().ShowDialog();
        }

        private void btnBackKharid_Click(object sender, EventArgs e)
        {
            new frmBackKharid().ShowDialog();
        }

        private void btnKharid_Click(object sender, EventArgs e)
        {
            new frmKharid().ShowDialog();
        }

        private void btnListKharid_Click(object sender, EventArgs e)
        {
            new frmListKharid(new frmKharidEdit1()).ShowDialog();
        }

        private void btnForosh_Click(object sender, EventArgs e)
        {
            new frmFroosh().ShowDialog();
        }

        private void btnBackForosh_Click(object sender, EventArgs e)
        {
            new frmBackFroosh().ShowDialog();
        }


        private void btnListForosh_Click(object sender, EventArgs e)
        {
            new frmListFroosh(new frmFrooshEdit()).ShowDialog();
        }


        private void btnListKala1_Click(object sender, EventArgs e)
        {
            new frmListKala().ShowDialog();
        }

        private void btnListMoshtari1_Click(object sender, EventArgs e)
        {
            new frmListMoshtari().ShowDialog();
        }

        private void btnKharid1_Click(object sender, EventArgs e)
        {
            new frmKharid().ShowDialog();
        }



        private void btnForosh1_Click(object sender, EventArgs e)
        {
            new frmFroosh().ShowDialog();
        }

        private void btnDaryaft1_Click(object sender, EventArgs e)
        {
            new frmUser().ShowDialog();
            //new frmDaryaft(dt, bs.Position).ShowDialog();
        }

        private void btnPardakht1_Click(object sender, EventArgs e)
        {
            new frmMoshtari().ShowDialog();
            //new frmPardakht(dt, bs.Position).ShowDialog();
        }

        private void btnCHKD1_Click(object sender, EventArgs e)
        {
            new BackUp().ShowDialog();
            //new frmCHKD(dt, bs.Position).ShowDialog();
        }

        private void btnCHKP1_Click(object sender, EventArgs e)
        {
            new Restore().ShowDialog();
            //new frmCHKP(dt, bs.Position).ShowDialog();
        }



        private void btnDaryaft_Click(object sender, EventArgs e)
        {
            new frmDaryaft(dt, bs.Position).ShowDialog();
        }

        private void btnPardakht_Click(object sender, EventArgs e)
        {
            new frmPardakht(dt, bs.Position).ShowDialog();
        }

        private void btnListDaryaft_Click(object sender, EventArgs e)
        {
            new frmListDaryaft().ShowDialog();
        }

        private void btnListPardakht_Click(object sender, EventArgs e)
        {
            new frmListPardakht().ShowDialog();
        }

        private void btnCHKD_Click(object sender, EventArgs e)
        {
            new frmCHKD(dt, bs.Position).ShowDialog();
        }

        private void btnCHKP_Click(object sender, EventArgs e)
        {
            new frmCHKP(dt, bs.Position).ShowDialog();
        }

        private void btnListCHKD_Click(object sender, EventArgs e)
        {
            new frmListCHKD().ShowDialog();
        }

        private void btnListCHKP_Click(object sender, EventArgs e)
        {
            new frmListCHKP().ShowDialog();
        }

        private void buttonItem33_Click(object sender, EventArgs e)
        {
            new frmSood().ShowDialog();
        }


        private void ribbonTabItem9_Click(object sender, EventArgs e)
        {

        }

        private void btnContact_Click(object sender, EventArgs e)
        {
            new frmContact().ShowDialog();
        }

        private void Menu_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("آیا می خواهید از تغییرات پشتیبان گیری کنید؟", "پشتیبان گیری", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new BackUp().ShowDialog();
                Application.Exit();
            }
            else
            {
                Application.Exit();
            }
        }

        private void dgvKala_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex != this.dgvKala.NewRowIndex || e.ColumnIndex == 4 && e.RowIndex != this.dgvKala.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void dgvCHKD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != this.dgvCHKD.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void dgvCHKP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != this.dgvCHKP.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void buttonItem2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }

        public int flag = 0;



        private void btnGroup1_Click(object sender, EventArgs e)
        {
            new frmGroup().ShowDialog();
        }

        private void Menu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }
                    //*******************************عملکرد فروش*********************************************
                    string GKolFr;//قیمت کل فروش
                    SqlCommand sqlGKolFr = new SqlCommand("select sum(GeymatKolFroosh) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor='" + lbldate.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                    GKolFr = Convert.ToString(sqlGKolFr.ExecuteScalar());//قیمت کل فروش

                    string GKolkh;//قیمت کل خرید
                    SqlCommand sqlGKolkh = new SqlCommand("select sum(GeymatKolKharid) from FactorFroosh,FactorFrooshSub where FactorFroosh.CodeFactor=FactorFrooshSub.CodeFactor and TarikhFactor='" + lbldate.Text + "' and FactorFroosh.id=FactorFrooshSub.id and FactorFrooshSub.id='" + Convert.ToInt64(idForoshgah) + "'", con);
                    GKolkh = Convert.ToString(sqlGKolkh.ExecuteScalar());//قیمت کل خرید

                    string JameFactor;//جمع کل فروش
                    SqlCommand sqlJameFactor = new SqlCommand("select sum(JameFactor) from FactorFroosh where TarikhFactor='" + lbldate.Text + "' and id='" + Convert.ToInt64(idForoshgah) + "'", con);
                    JameFactor = Convert.ToString(sqlJameFactor.ExecuteScalar());//جمع کل فروش

                    if (GKolFr == "")
                        GKolFr = "0";
                    if (GKolkh == "")
                        GKolkh = "0";
                    if (JameFactor == "")
                        JameFactor = "0";

                    Int64 KolFroosh = 0;
                    KolFroosh = Convert.ToInt64(JameFactor);
                    lblKolFroosh.Text = KolFroosh.ToString("###,###,###,###,###,###,###");

                    Int64 Sood = 0;
                    Sood = Convert.ToInt64(GKolFr) - Convert.ToInt64(GKolkh);
                    lblSoodFroosh.Text = Sood.ToString("###,###,###,###,###,###,###");

                }
                catch (Exception) { }
            }
        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }

        private void superTabItem4_MouseEnter(object sender, EventArgs e)
        {
            //new frmListKala().ShowDialog();
        }

        private void superTabItem4_MarkupLinkClick(object sender, MarkupLinkClickEventArgs e)
        {
           // new frmListKala().ShowDialog();
        }

        private void groupPanel13_Click(object sender, EventArgs e)
        {

        }

        private void dgvKala_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ribbonPanel9_Click(object sender, EventArgs e)
        {

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            frmOrder frm = new frmOrder();
            frm.ShowDialog();

        }

        private void btnOrderList_Click(object sender, EventArgs e)
        {
            frmOrderList frm = new frmOrderList();
            frm.ShowDialog();
        }
    }
}
