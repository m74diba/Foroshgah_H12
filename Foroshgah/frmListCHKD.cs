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
using System.Windows.Media.Imaging;
namespace Foroshgah
{
    public partial class frmListCHKD : Office2007Form
    {
        public frmListCHKD()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        DataTable dt = new DataTable();
        BindingSource bs = new BindingSource();

        void Display()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdCHKD,ShSanad,NameBank,Mablagh,Tarikh,SarResid,CHKD.idMoshtari,NameMoshtari,Vaziyat,Tozih from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and SarResid Between '" + mskSarResid1.Text + "' AND '" + mskSarResid2.Text + "' and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' and CHKD.CodeM='" + AccessLevel.CodeM + "'";
            adp.Fill(ds, "CHKD");
            dgvChekD.DataSource = ds;
            dgvChekD.DataMember = "CHKD";

            dgvChekD.Columns[0].HeaderText = "کد";
            dgvChekD.Columns[1].HeaderText = "شماره ";
            dgvChekD.Columns[2].HeaderText = "موضوع";
            dgvChekD.Columns[3].Visible = false;
            dgvChekD.Columns[4].HeaderText = "تاریخ ثبت";
            dgvChekD.Columns[5].HeaderText = "سررسید";
            dgvChekD.Columns[6].HeaderText = "کد مشتری";
            dgvChekD.Columns[7].HeaderText = "نام مشتری";
            dgvChekD.Columns[8].HeaderText = "وضعیت";
            dgvChekD.Columns[9].HeaderText = "توضیحات";
            dgvChekD.Columns[9].Width = 250;
        }
        void DisplayAll()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdCHKD,ShSanad,NameBank,Mablagh,Tarikh,SarResid,CHKD.idMoshtari,NameMoshtari,Vaziyat,Tozih from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' and CHKD.CodeM='" + AccessLevel.CodeM + "'";
            adp.Fill(ds, "CHKD");
            dgvChekD.DataSource = ds;
            dgvChekD.DataMember = "CHKD";

            dgvChekD.Columns[0].HeaderText = "کد";
            dgvChekD.Columns[1].HeaderText = "شماره ";
            dgvChekD.Columns[2].HeaderText = "موضوع";
            dgvChekD.Columns[3].Visible = false;
            dgvChekD.Columns[4].HeaderText = "تاریخ ثبت";
            dgvChekD.Columns[5].HeaderText = "سررسید";
            dgvChekD.Columns[6].HeaderText = "کد مشتری";
            dgvChekD.Columns[7].HeaderText = "نام مشتری";
            dgvChekD.Columns[8].HeaderText = "وضعیت";
            dgvChekD.Columns[9].HeaderText = "توضیحات";
            dgvChekD.Columns[9].Width = 250;
        }

        public void DisplayName()
        {
            SqlDataAdapter da;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            da = new SqlDataAdapter("select NameMoshtari from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' and CHKD.CodeM='" + AccessLevel.CodeM + "' order by NameMoshtari asc", con);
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
        //string idForoshgah;
        //void idFr()
        //{
        //    if (!(con.State == ConnectionState.Open)) { con.Open(); }
        //    SqlCommand sqlcmd = new SqlCommand("select id from Tanzimat", con);
        //    idForoshgah = Convert.ToString(sqlcmd.ExecuteScalar());
        //}
        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmListCHKD_Load(object sender, EventArgs e)
        {
            //idFr();
            DisplayName();
            System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
            mskSarResid1.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            mskSarResid2.Text = p.GetYear(DateTime.Now).ToString() + p.GetMonth(DateTime.Now).ToString("0#") + p.GetDayOfMonth(DateTime.Now).ToString("0#");
            SqlDataAdapter da = new SqlDataAdapter("select IdCHKD,ShSanad,NameBank,Mablagh,Tarikh,SarResid,CHKD.idMoshtari,NameMoshtari,Vaziyat,Tozih from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' and CHKD.CodeM='" + AccessLevel.CodeM + "'", con);
            da.Fill(dt);
            bs.DataSource = dt;
            dgvChekD.DataSource = bs;
            dgvChekD.Columns[0].HeaderText = "کد";
            dgvChekD.Columns[1].HeaderText = "شماره ";
            dgvChekD.Columns[2].HeaderText = "موضوع";
            dgvChekD.Columns[3].Visible = false;
            dgvChekD.Columns[4].HeaderText = "تاریخ ثبت";
            dgvChekD.Columns[5].HeaderText = "سررسید";
            dgvChekD.Columns[6].HeaderText = "کد مشتری";
            dgvChekD.Columns[7].HeaderText = "نام مشتری";
            dgvChekD.Columns[8].HeaderText = "وضعیت";
            dgvChekD.Columns[9].HeaderText = "توضیحات";
            dgvChekD.Columns[9].Width = 250;
            //********
            //if (dgvChekD.RowCount > 1)
            //{
            //    PopupNotifier PN = new PopupNotifier();
            //    PN.TitleText = "یادآوری ";
            //    PN.Popup();
            //}
            //******
            if (AccessLevel.DLCHKD == 1)
                btnDelete.Enabled = true;
            else
                btnDelete.Enabled = false;

            if (AccessLevel.UPCHKD == 1)
                btnEdit.Enabled = true;
            else
                btnEdit.Enabled = false;
            //****************************
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Display();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dgvChekD.RowCount==0)
                {
                    MessageBox.Show("موردی برای حذف وجود ندارد");
                    return;
                }
                Int64 id = Convert.ToInt64(dgvChekD.CurrentRow.Cells[0].Value);
                cmd.Parameters.Clear();
                cmd.Connection = con;
                cmd.CommandText = "delete from CHKD where IdCHKD=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("اطلاعات با موفقیت حذف شد");
                DisplayAll();
            }

        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdCHKD,ShSanad,NameBank,Mablagh,Tarikh,SarResid,CHKD.idMoshtari,NameMoshtari,Vaziyat,Tozih from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and vaziyat like '%' + @S + '%' and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' and CHKD.CodeM='" + AccessLevel.CodeM + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", "در انتظار تماس" + "%");
            adp.Fill(ds, "CHKD");
            dgvChekD.DataSource = ds;
            dgvChekD.DataMember = "CHKD";
            dgvChekD.Columns[0].HeaderText = "کد";
            dgvChekD.Columns[1].HeaderText = "شماره ";
            dgvChekD.Columns[2].HeaderText = "موضوع";
            dgvChekD.Columns[3].Visible = false;
            dgvChekD.Columns[4].HeaderText = "تاریخ ثبت";
            dgvChekD.Columns[5].HeaderText = "سررسید";
            dgvChekD.Columns[6].HeaderText = "کد مشتری";
            dgvChekD.Columns[7].HeaderText = "نام مشتری";
            dgvChekD.Columns[8].HeaderText = "وضعیت";
            dgvChekD.Columns[9].HeaderText = "توضیحات";
            dgvChekD.Columns[9].Width = 250;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVsol_Click(object sender, EventArgs e)
        {
            if (dgvChekD.RowCount == 0)
            {
                MessageBox.Show("موردی برای انجام وجود ندارد");
                return;
            }
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            string UpdateVaziyat = "update CHKD set Vaziyat='" + "انجام شده" + "' where IdCHKD='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[0].Value) + "'";
            SqlCommand comU = new SqlCommand(UpdateVaziyat, con);
            comU.ExecuteNonQuery();
            //*******************************************
            //try
            //{
            //string Bedehkar;
            //string Bestankar;
            //Int64 MablaghVariz;
            //if (con.State != ConnectionState.Open)
            //{
            //    con.Open();
            //};
            //SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'", con);
            //SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'", con);
            //Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            //Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری
            //MablaghVariz = Convert.ToInt64(dgvChekD.CurrentRow.Cells[3].Value);//مبلغ واریزی
            ////*********محاسبات بدهکاری**************
            //if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar))
            //{
            //    Int64 BedehkarNew = Int64.Parse(Bedehkar) - MablaghVariz;
            //    string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBedehkar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            //{
            //    Int64 BestankarNew = MablaghVariz - Int64.Parse(Bedehkar);
            //    string updateBedehkar = "update Moshtari set Bedehkar ='" + 0 + "',Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBedehkar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            ////*********محاسبات بستانکاری**************
            //if (Convert.ToInt64(MablaghVariz) == Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //if (Convert.ToInt64(MablaghVariz) < Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = MablaghVariz + Int64.Parse(Bestankar);
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            DisplayAll();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Display();

            StiReport Report = new StiReport();
            Report.Load("Report/rptCHKD.mrt");

            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));

            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.ShowWithRibbonGUI();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChekD.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }

            frmCHKD frm = new frmCHKD(dt, bs.Position);
            frm.txtIdCHKP.Text = dgvChekD[0, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvChekD[0, dgvChekD.CurrentRow.Index].Value.ToString();

            frm.txtShomareSanad.Text = dgvChekD[1, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.cmbBank.Text = dgvChekD[2, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.txtMablagh.Text = dgvChekD[3, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.mskTarikh.Text = dgvChekD[4, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.mskSarResid.Text = dgvChekD[5, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.txtIdMoshtari.Text = dgvChekD[6, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.txtNameMoshtari.Text = dgvChekD[7, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.cmbVaziyat.Text = dgvChekD[8, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.txtTozih.Text = dgvChekD[9, dgvChekD.CurrentRow.Index].Value.ToString();
            frm.ShowDialog();
        }

        private void txtNameMoshtari_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select IdCHKD,ShSanad,NameBank,Mablagh,Tarikh,SarResid,CHKD.idMoshtari,NameMoshtari,Vaziyat,Tozih from CHKD,Moshtari where CHKD.idMoshtari=Moshtari.idMoshtari and NameMoshtari Like '%' + @S +'%' and CHKD.id=Moshtari.id and CHKD.id='" + Convert.ToInt64(idForoshgah) + "' CHKD.CodeM='" + AccessLevel.CodeM + "'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtNameMoshtari.Text + "%");
            adp.Fill(ds, "CHKD");
            dgvChekD.DataSource = ds;
            dgvChekD.DataMember = "CHKD";

            dgvChekD.Columns[0].HeaderText = "کد";
            dgvChekD.Columns[1].HeaderText = "شماره";
            dgvChekD.Columns[2].HeaderText = "موضوع";
            dgvChekD.Columns[3].Visible = false;
            dgvChekD.Columns[4].HeaderText = "تاریخ ثبت";
            dgvChekD.Columns[5].HeaderText = "سررسید";
            dgvChekD.Columns[6].HeaderText = "کد مشتری";
            dgvChekD.Columns[7].HeaderText = "نام مشتری";
            dgvChekD.Columns[8].HeaderText = "وضعیت";
            dgvChekD.Columns[9].HeaderText = "توضیحات";
            dgvChekD.Columns[9].Width = 250;
        }

        private void dgvChekD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex != this.dgvChekD.NewRowIndex)
            {
                double d = double.Parse(e.Value.ToString());
                e.Value = d.ToString("N0");
            }
        }

        private void btnBarghasht_Click(object sender, EventArgs e)
        {
            if (dgvChekD.RowCount == 0)
            {
                MessageBox.Show("موردی برای اعلان وجود ندارد");
                return;
            }
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            string UpdateVaziyat = "update CHKD set Vaziyat='" + "//" + "' where IdCHKD='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[0].Value) + "'";
            SqlCommand comU = new SqlCommand(UpdateVaziyat, con);
            comU.ExecuteNonQuery();
            //*******************************************
            //try
            //{
            //string Bedehkar;
            //string Bestankar;
            //Int64 MablaghVariz;
            //if (con.State != ConnectionState.Open)
            //{
            //    con.Open();
            //};
            //SqlCommand cmdBD = new SqlCommand("select Bedehkar from Moshtari where idMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'", con);
            //SqlCommand cmdBS = new SqlCommand("select Bestankar from Moshtari where idMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'", con);
            //Bedehkar = Convert.ToString(cmdBD.ExecuteScalar());//مبلغ بدهکاری
            //Bestankar = Convert.ToString(cmdBS.ExecuteScalar());//مبلغ بستانکاری
            //MablaghVariz = Convert.ToInt64(dgvChekD.CurrentRow.Cells[3].Value);//مبلغ واریزی
            ////*********محاسبات بدهکاری**************
            //if (Convert.ToInt64(MablaghVariz) <= Convert.ToInt64(Bedehkar))
            //{
            //    Int64 BedehkarNew = Int64.Parse(Bedehkar) - MablaghVariz;
            //    string updateBedehkar = "update Moshtari set Bedehkar ='" + BedehkarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBedehkar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bedehkar) && Convert.ToInt64(Bestankar) == 0)
            //{
            //    Int64 BestankarNew = MablaghVariz - Int64.Parse(Bedehkar);
            //    string updateBedehkar = "update Moshtari set Bedehkar ='" + 0 + "',Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBedehkar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            ////*********محاسبات بستانکاری**************
            //if (Convert.ToInt64(MablaghVariz) == Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //if (Convert.ToInt64(MablaghVariz) < Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = Int64.Parse(Bestankar) + MablaghVariz;
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            //else if (Convert.ToInt64(MablaghVariz) > Convert.ToInt64(Bestankar) && Convert.ToInt64(Bedehkar) == 0)
            //{
            //    Int64 BestankarNew = MablaghVariz + Int64.Parse(Bestankar);
            //    string updateBestankar = "update Moshtari set Bestankar ='" + BestankarNew + "' where IdMoshtari='" + Convert.ToInt64(dgvChekD.CurrentRow.Cells[6].Value) + "'";
            //    SqlCommand com1 = new SqlCommand(updateBestankar, con);
            //    com1.ExecuteNonQuery();
            //    con.Close();
            //    MessageBox.Show("اطلاعات ذخیره شد");
            //    return;
            //}
            DisplayAll();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListCHKD" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptCHKD.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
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
                    txtPath.Text = selectPath.SelectedPath + "\\ListCHKD" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptCHKD.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "docx";
            Report.ExportDocument(StiExportFormat.Word2007, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog selectPath = new FolderBrowserDialog();
                if (selectPath.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = selectPath.SelectedPath + "\\ListCHKD" + "_" + DateTime.Now.Date.Year + DateTime.Now.Date.Month.ToString("00") + DateTime.Now.Date.Day.ToString("00") + "_" + DateTime.Now.TimeOfDay.Hours.ToString("00") + DateTime.Now.TimeOfDay.Minutes.ToString("00") + DateTime.Now.TimeOfDay.Seconds.ToString("00");

                }
            }
            catch (PathTooLongException)
            {
                MessageBox.Show("مسیر انتخاب شده طولانی است");
            }

            StiReport Report = new StiReport();
            Report.Load("Report/rptCHKD.mrt");
            Report.Dictionary.Databases.Clear();
            Report.Dictionary.Databases.Add(new StiSqlDatabase("Connection", con1.ConnectionS));
            Report.Compile();
            Report["id"] = Convert.ToInt64(idForoshgah);
            Report["Tarikh1"] = mskSarResid1.Text;
            Report["Tarikh2"] = mskSarResid2.Text;
            Report.Render(false);

            string file = (string)txtPath.Text + DateTime.Now.ToString("ss") + ".";

            file += "pdf";
            Report.ExportDocument(StiExportFormat.Pdf, file);
            MessageBox.Show("با موفقیت ذخیره شد");
        }
    }
}
