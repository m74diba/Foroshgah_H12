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
    public partial class frmUser : Office2007Form
    {
        public frmUser()
        {
            InitializeComponent();
        }
         SqlConnection con = new SqlConnection(con1.ConnectionS);
         SqlCommand cmd = new SqlCommand();

        string idForoshgah = Convert.ToString(IdClass.idF1);
        private void frmUser_Load(object sender, EventArgs e)
        {
            Display();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtPassword2.Text)
            {
                MessageBox.Show("رمزهای عبور یکسان نیستند");
                txtPassword.Focus();
                return;
            }
            if (txtCodeM.Text == "")
            {
                MessageBox.Show("کد ملی وارد نشده است");
                return;
            }
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select * from Karbar where CodeM='" + txtCodeM.Text + "'";
            SqlDataReader dr1;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr1 = cmd.ExecuteReader();
            if (dr1.Read())
            {
                dr1.Close();
                MessageBox.Show("کاربری با این کد ملی قبلا ثبت شده است");
                return;
            }
            dr1.Close();
            //*******************************
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "insert into Karbar (UserName,Password,NameK,CodeM,ADU,DLU,UPU,ADK,DLK,UPK,ADM,DLM,UPM,ADFKH,DLFKH,UPFKH,ADFF,DLFF,UPFF,ADCHKP,DLCHKP,UPCHKP,ADCHKD,DLCHKD,UPCHKD,ADDR,DLDR,UPDR,ADP,DLP,UPP,TN,BK,RS,id)values(@a,@b,@NameK,@CodeM,@ADU,@DLU,@UPU,@ADK,@DLK,@UPK,@ADM,@DLM,@UPM,@ADFKH,@DLFKH,@UPFKH,@ADFF,@DLFF,@UPFF,@ADCHKP,@DLCHKP,@UPCHKP,@ADCHKD,@DLCHKD,@UPCHKD,@ADDR,@DLDR,@UPDR,@ADP,@DLP,@UPP,@TN,@BK,@RS,@id)";
            cmd.Parameters.AddWithValue("@a", txtUserName.Text);
            cmd.Parameters.AddWithValue("@b", txtPassword.Text);
            cmd.Parameters.AddWithValue("@NameK", txtNameK.Text);
            cmd.Parameters.AddWithValue("@CodeM", txtCodeM.Text);

            cmd.Parameters.AddWithValue("@ADU", Convert.ToInt64(ADU.Checked));
            cmd.Parameters.AddWithValue("@DLU", Convert.ToInt64(DLU.Checked));
            cmd.Parameters.AddWithValue("@UPU", Convert.ToInt64(UPU.Checked));

            cmd.Parameters.AddWithValue("@ADK", Convert.ToInt64(ADK.Checked));
            cmd.Parameters.AddWithValue("@DLK", Convert.ToInt64(DLK.Checked));
            cmd.Parameters.AddWithValue("@UPK", Convert.ToInt64(UPK.Checked));

            cmd.Parameters.AddWithValue("@ADM", Convert.ToInt64(ADM.Checked));
            cmd.Parameters.AddWithValue("@DLM", Convert.ToInt64(DLM.Checked));
            cmd.Parameters.AddWithValue("@UPM", Convert.ToInt64(UPM.Checked));

            cmd.Parameters.AddWithValue("@ADFKH", Convert.ToInt64(ADFKH.Checked));
            cmd.Parameters.AddWithValue("@DLFKH", Convert.ToInt64(DLFKH.Checked));
            cmd.Parameters.AddWithValue("@UPFKH", Convert.ToInt64(UPFKH.Checked));

            cmd.Parameters.AddWithValue("@ADFF", Convert.ToInt64(ADFF.Checked));
            cmd.Parameters.AddWithValue("@DLFF", Convert.ToInt64(DLFF.Checked));
            cmd.Parameters.AddWithValue("@UPFF", Convert.ToInt64(UPFF.Checked));

            cmd.Parameters.AddWithValue("@ADCHKP", Convert.ToInt64(ADCHKP.Checked));
            cmd.Parameters.AddWithValue("@DLCHKP", Convert.ToInt64(DLCHKP.Checked));
            cmd.Parameters.AddWithValue("@UPCHKP", Convert.ToInt64(UPCHKP.Checked));

            cmd.Parameters.AddWithValue("@ADCHKD", Convert.ToInt64(ADCHKD.Checked));
            cmd.Parameters.AddWithValue("@DLCHKD", Convert.ToInt64(DLCHKD.Checked));
            cmd.Parameters.AddWithValue("@UPCHKD", Convert.ToInt64(UPCHKD.Checked));

            cmd.Parameters.AddWithValue("@ADDR", Convert.ToInt64(ADD.Checked));
            cmd.Parameters.AddWithValue("@DLDR", Convert.ToInt64(DLD.Checked));
            cmd.Parameters.AddWithValue("@UPDR", Convert.ToInt64(UPD.Checked));

            cmd.Parameters.AddWithValue("@ADP", Convert.ToInt64(ADP.Checked));
            cmd.Parameters.AddWithValue("@DLP", Convert.ToInt64(DLP.Checked));
            cmd.Parameters.AddWithValue("@UPP", Convert.ToInt64(UPP.Checked));

           
            cmd.Parameters.AddWithValue("@TN", Convert.ToInt64(TN.Checked));
            cmd.Parameters.AddWithValue("@BK", Convert.ToInt64(BK.Checked));
            cmd.Parameters.AddWithValue("@RS", Convert.ToInt64(RS.Checked));

            cmd.Parameters.AddWithValue("@id", Convert.ToInt64(idForoshgah));

            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            con.Close();

            Display();
            MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void dgvKarbar_MouseUp(object sender, MouseEventArgs e)
        {
            //txtId.Text = dgvKarbar[0, dgvKarbar.CurrentRow.Index].Value.ToString();
            //txtUserName.Text = dgvKarbar[1, dgvKarbar.CurrentRow.Index].Value.ToString();
            //txtPassword.Text = dgvKarbar[2, dgvKarbar.CurrentRow.Index].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
      
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                ADU.Checked = true;
                DLU.Checked = true;
                UPU.Checked = true;

                ADK.Checked = true;
                DLK.Checked = true;
                UPK.Checked = true;

                ADM.Checked = true;
                DLM.Checked = true;
                UPM.Checked = true;

                ADFKH.Checked = true;
                DLFKH.Checked = true;
                UPFKH.Checked = true;

                ADFF.Checked = true;
                DLFF.Checked = true;
                UPFF.Checked = true;

                ADCHKP.Checked = true;
                DLCHKP.Checked = true;
                UPCHKP.Checked = true;

                ADCHKD.Checked = true;
                DLCHKD.Checked = true;
                UPCHKD.Checked = true;

                ADD.Checked = true;
                DLD.Checked = true;
                UPD.Checked = true;

                ADP.Checked = true;
                DLP.Checked = true;
                UPP.Checked = true;

            

                TN.Checked = true;
                BK.Checked = true;
                RS.Checked = true;
            }
            if (checkBox1.Checked == false)
            {
                ADU.Checked = false;
                DLU.Checked = false;
                UPU.Checked = false;

                ADK.Checked = false;
                DLK.Checked = false;
                UPK.Checked = false;

                ADM.Checked = false;
                DLM.Checked = false;
                UPM.Checked = false;

                ADFKH.Checked = false;
                DLFKH.Checked = false;
                UPFKH.Checked = false;

                ADFF.Checked = false;
                DLFF.Checked = false;
                UPFF.Checked = false;

                ADCHKP.Checked = false;
                DLCHKP.Checked = false;
                UPCHKP.Checked = false;

                ADCHKD.Checked = false;
                DLCHKD.Checked = false;
                UPCHKD.Checked = false;

                ADD.Checked = false;
                DLD.Checked = false;
                UPD.Checked = false;

                ADP.Checked = false;
                DLP.Checked = false;
                UPP.Checked = false;

             
                TN.Checked = false;
                BK.Checked = false;
                RS.Checked = false;
            }
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (CodeM.Text == "0")
            {
                MessageBox.Show("کاربری انتخاب نشده است");
                return;
            }
            if (txtCodeM.Text == "0")
            {
                MessageBox.Show("کد ملی نشده است");
                return;
            }
            cmd.Connection = con;
            cmd.Parameters.Clear();
            cmd.CommandText = "update Karbar set Password=N'" + txtPassword.Text + "',NameK=N'" + txtNameK.Text + "',ADU='" + Convert.ToInt64(ADU.Checked) + "',DLU='" + Convert.ToInt64(DLU.Checked) + "',UPU='" + Convert.ToInt64(UPU.Checked) + "',ADK='" + Convert.ToInt64(ADK.Checked) + "',DLK='" + Convert.ToInt64(DLK.Checked) + "',UPK='" + Convert.ToInt64(UPK.Checked) + "',ADM='" + Convert.ToInt64(ADM.Checked) + "',DLM='" + Convert.ToInt64(DLM.Checked) + "',UPM='" + Convert.ToInt64(UPM.Checked) + "',ADFKH='" + Convert.ToInt64(ADFKH.Checked) + "',DLFKH='" + Convert.ToInt64(DLFKH.Checked) + "',UPFKH='" + Convert.ToInt64(UPFKH.Checked) + "',ADFF='" + Convert.ToInt64(ADFF.Checked) + "',DLFF='" + Convert.ToInt64(DLFF.Checked) + "',UPFF='" + Convert.ToInt64(UPFF.Checked) + "',ADCHKP='" + Convert.ToInt64(ADCHKP.Checked) + "',DLCHKP='" + Convert.ToInt64(DLCHKP.Checked) + "',UPCHKP='" + Convert.ToInt64(UPCHKP.Checked) + "',ADCHKD='" + Convert.ToInt64(ADCHKD.Checked) + "',DLCHKD='" + Convert.ToInt64(DLCHKD.Checked) + "',UPCHKD='" + Convert.ToInt64(UPCHKD.Checked) + "',ADDR='" + Convert.ToInt64(ADD.Checked) + "',DLDR='" + Convert.ToInt64(DLD.Checked) + "',UPDR='" + Convert.ToInt64(UPD.Checked) + "',ADP='" + Convert.ToInt64(ADP.Checked) + "',DLP='" + Convert.ToInt64(DLP.Checked) + "',UPP='" + Convert.ToInt64(UPP.Checked) + "',TN='" + Convert.ToInt64(TN.Checked) + "',BK='" + Convert.ToInt64(BK.Checked) + "',RS='" + Convert.ToInt64(RS.Checked) + "' where CodeM='" + CodeM.Text + "'";
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }

            //dr1.Close();
            cmd.ExecuteNonQuery();
            con.Close();

            Display();

            MessageBox.Show("عملیات با موفقیت انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            con.Close();
            CodeM.Text = txtCodeM.Text;
        }
        void Display()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select UserName,Password,NameK,CodeM from Karbar";
            adp.Fill(ds, "Karbar");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Karbar";

            dgvKala.Columns[0].HeaderText = "نام کاربری";
            dgvKala.Columns[1].HeaderText = "کلمه عبور";
            dgvKala.Columns[2].HeaderText = "نام و نام خانوادگی";
            dgvKala.Columns[3].HeaderText = "کد ملی";
        }
        void DisplayId()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select UserName,Password,NameK,CodeM from Karbar";
            adp.Fill(ds, "Karbar");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Karbar";

            dgvKala.Columns[0].HeaderText = "نام کاربری";
            dgvKala.Columns[1].HeaderText = "کلمه عبور";
            dgvKala.Columns[2].HeaderText = "نام و نام خانوادگی";
            dgvKala.Columns[3].HeaderText = "کد ملی";
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select UserName,Password,NameK,CodeM from Karbar where UserName Like '%' + @S +'%'";
            adp.SelectCommand.Parameters.AddWithValue("@S", txtName.Text + "%");
            adp.Fill(ds, "Karbar");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Karbar";

            dgvKala.Columns[0].HeaderText = "نام کاربری";
            dgvKala.Columns[1].HeaderText = "کلمه عبور";
            dgvKala.Columns[2].HeaderText = "نام و نام خانوادگی";
            dgvKala.Columns[3].HeaderText = "کد ملی";

        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("از حذف اطلاعات اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (CodeM.Text == "0")
                {
                    MessageBox.Show("کاربری انتخاب نشده است");
                    return;
                }
                cmd.Connection = con;
                cmd.CommandText = "select * from Karbar where CodeM='" + CodeM.Text + "'";
                SqlDataReader dr1;
                if (!(con.State == ConnectionState.Open))
                {
                    con.Open();
                }
                dr1 = cmd.ExecuteReader();
                if (dr1.Read())
                {
                    dr1.Close();

                    if (lblFlag.Text == CodeM.Text)
                    {
                        MessageBox.Show("شما نمی توانید اطلاعات کاربری خود را حذف کنید");
                        return;
                    }

                    //-------------------------------
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "Delete from Karbar where CodeM='" + CodeM.Text + "'";
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    dr1.Close();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("کاربر حذف شد");
                }
                else
                {
                    dr1.Close();
                    MessageBox.Show("کاربر یافت نشد");
                }
                con.Close();

                Display();

                dr1.Close();
            }


        }

        private void dgvKala_MouseUp(object sender, MouseEventArgs e)
        {
            if (dgvKala.Rows.Count == 0)
            {
                return;
            }
            txtUserName.Text = dgvKala.CurrentRow.Cells[0].Value.ToString();
            txtPassword.Text = dgvKala.CurrentRow.Cells[1].Value.ToString();
            txtPassword2.Text = dgvKala.CurrentRow.Cells[1].Value.ToString();
            txtNameK.Text = dgvKala.CurrentRow.Cells[2].Value.ToString();
            txtCodeM.Text = dgvKala.CurrentRow.Cells[3].Value.ToString();
            CodeM.Text = dgvKala.CurrentRow.Cells[3].Value.ToString();


            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "select * from Karbar where CodeM='" + CodeM.Text + "'";
            SqlDataReader dr1;
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            dr1 = cmd.ExecuteReader();
            if (dr1.Read())
            {
                if (dr1["ADU"].ToString() == "1")
                    ADU.Checked = true;
                else
                    ADU.Checked = false;

                if (dr1["DLU"].ToString() == "1")
                    DLU.Checked = true;
                else
                    DLU.Checked = false;

                if (dr1["UPU"].ToString() == "1")
                    UPU.Checked = true;
                else
                    UPU.Checked = false;
                //------------------------------------
                if (dr1["ADK"].ToString() == "1")
                    ADK.Checked = true;
                else
                    ADK.Checked = false;

                if (dr1["DLK"].ToString() == "1")
                    DLK.Checked = true;
                else
                    DLK.Checked = false;

                if (dr1["UPK"].ToString() == "1")
                    UPK.Checked = true;
                else
                    UPK.Checked = false;
                //------------------------------------
                if (dr1["ADM"].ToString() == "1")
                    ADM.Checked = true;
                else
                    ADM.Checked = false;

                if (dr1["DLM"].ToString() == "1")
                    DLM.Checked = true;
                else
                    DLM.Checked = false;

                if (dr1["UPM"].ToString() == "1")
                    UPM.Checked = true;
                else
                    UPM.Checked = false;
                //------------------------------------
                if (dr1["ADFKH"].ToString() == "1")
                    ADFKH.Checked = true;
                else
                    ADFKH.Checked = false;

                if (dr1["DLFKH"].ToString() == "1")
                    DLFKH.Checked = true;
                else
                    DLFKH.Checked = false;

                if (dr1["UPFKH"].ToString() == "1")
                    UPFKH.Checked = true;
                else
                    UPFKH.Checked = false;
                //------------------------------------
                if (dr1["ADFF"].ToString() == "1")
                    ADFF.Checked = true;
                else
                    ADFF.Checked = false;

                if (dr1["DLFF"].ToString() == "1")
                    DLFF.Checked = true;
                else
                    DLFF.Checked = false;

                if (dr1["UPFF"].ToString() == "1")
                    UPFF.Checked = true;
                else
                    UPFF.Checked = false;
                //------------------------------------
                if (dr1["ADCHKP"].ToString() == "1")
                    ADCHKP.Checked = true;
                else
                    ADCHKP.Checked = false;

                if (dr1["DLCHKP"].ToString() == "1")
                    DLCHKP.Checked = true;
                else
                    DLCHKP.Checked = false;

                if (dr1["UPCHKP"].ToString() == "1")
                    UPCHKP.Checked = true;
                else
                    UPCHKP.Checked = false;
                //------------------------------------
                if (dr1["ADCHKD"].ToString() == "1")
                    ADCHKD.Checked = true;
                else
                    ADCHKD.Checked = false;

                if (dr1["DLCHKD"].ToString() == "1")
                    DLCHKD.Checked = true;
                else
                    DLCHKD.Checked = false;

                if (dr1["UPCHKD"].ToString() == "1")
                    UPCHKD.Checked = true;
                else
                    UPCHKD.Checked = false;
                //------------------------------------
                if (dr1["ADDR"].ToString() == "1")
                    ADD.Checked = true;
                else
                    ADD.Checked = false;

                if (dr1["DLDR"].ToString() == "1")
                    DLD.Checked = true;
                else
                    DLD.Checked = false;

                if (dr1["UPDR"].ToString() == "1")
                    UPD.Checked = true;
                else
                    UPD.Checked = false;
                //------------------------------------
                if (dr1["ADP"].ToString() == "1")
                    ADP.Checked = true;
                else
                    ADP.Checked = false;

                if (dr1["DLP"].ToString() == "1")
                    DLP.Checked = true;
                else
                    DLP.Checked = false;

                if (dr1["UPP"].ToString() == "1")
                    UPP.Checked = true;
                else
                    UPP.Checked = false;
                
                if (dr1["TN"].ToString() == "1")
                    TN.Checked = true;
                else
                    TN.Checked = false;

                if (dr1["BK"].ToString() == "1")
                    BK.Checked = true;
                else
                    BK.Checked = false;

                if (dr1["RS"].ToString() == "1")
                    RS.Checked = true;
                else
                    RS.Checked = false;
               
            }
            con.Close();
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            adp.SelectCommand.CommandText = "select UserName,Password,NameK,CodeM from Karbar where NameK Like '%' + @S +'%'";
            adp.SelectCommand.Parameters.AddWithValue("@S", textBoxX1.Text + "%");
            adp.Fill(ds, "Karbar");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "Karbar";

            dgvKala.Columns[0].HeaderText = "نام کاربری";
            dgvKala.Columns[1].HeaderText = "کلمه عبور";
            dgvKala.Columns[2].HeaderText = "نام و نام خانوادگی";
            dgvKala.Columns[3].HeaderText = "کد ملی";
        }

        private void frmUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (lblCheck.Text == "1")
            {
                frmInfo frm = new frmInfo();
                frm.lblCheck.Text = "1";
                frm.ShowDialog();
            }
            else
            {
                this.Close();
            }
        }
    }
}
