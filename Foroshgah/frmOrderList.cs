using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.Data.SqlClient;
namespace Foroshgah
{
    public partial class frmOrderList : Office2007Form
    {
        public frmOrderList()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(con1.ConnectionS);
        SqlCommand cmd = new SqlCommand();

        void Display()
        {
            //Conn();
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            //adp.SelectCommand.CommandText = "select * from View_Order where CodeM='" + AccessLevel.CodeM + "'";
            adp.SelectCommand.CommandText = "select * from View_Order";

            adp.Fill(ds, "View_Order");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "View_Order";

            dgvKala.Columns[0].HeaderText = "کد";
            dgvKala.Columns[1].HeaderText = "کد کالا";
            dgvKala.Columns[2].HeaderText = "نام کالا";
            dgvKala.Columns[3].HeaderText = "رنگ";
            dgvKala.Columns[4].HeaderText = "تعداد";
            dgvKala.Columns[5].HeaderText = "وضعیت سفارش";
            dgvKala.Columns[6].HeaderText = "کد ملی کاربر";
            dgvKala.Columns[7].HeaderText = "نام کاربر";
        }
        private void frmOrderList_Load(object sender, EventArgs e)
        {
            Display();
            if (AccessLevel.ADU==0)
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void txtnameKala_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = new SqlCommand();
            adp.SelectCommand.Connection = con;
            //adp.SelectCommand.CommandText = "select * from View_Order where CodeM='" + AccessLevel.CodeM + "' and NameKala Like '%' + @S +'%' ";
            adp.SelectCommand.CommandText = "select * from View_Order where NameKala Like '%' + @S +'%' ";

            adp.SelectCommand.Parameters.AddWithValue("@S", txtnameKala.Text + "%");
            adp.Fill(ds, "View_Order");
            dgvKala.DataSource = ds;
            dgvKala.DataMember = "View_Order";

            dgvKala.Columns[0].HeaderText = "کد";
            dgvKala.Columns[1].HeaderText = "کد کالا";
            dgvKala.Columns[2].HeaderText = "نام کالا";
            dgvKala.Columns[3].HeaderText = "رنگ";
            dgvKala.Columns[4].HeaderText = "تعداد";
            dgvKala.Columns[5].HeaderText = "وضعیت سفارش";
            dgvKala.Columns[6].HeaderText = "کد ملی";
            dgvKala.Columns[7].HeaderText = "نام کاربر";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvKala.RowCount == 0)
            {
                MessageBox.Show("موردی برای حذف وجود ندارد");
                return;
            }
            Int64 x = Convert.ToInt64(dgvKala.CurrentRow.Cells[0].Value);
            cmd.Parameters.Clear();
            cmd.Connection = con;
            cmd.CommandText = "delete from tblOrder where OrderId=@N";
            cmd.Parameters.AddWithValue("@N", x);
            if (!(con.State == ConnectionState.Open))
            {
                con.Open();
            }
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("عملیات انجام شد");
            Display();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvKala.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            frmOrder frm = new frmOrder();
            frm.txtIdCHKP.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
            frm.txtIdKala.Text = dgvKala[1, dgvKala.CurrentRow.Index].Value.ToString();
            frm.txtNameKala.Text = dgvKala[2, dgvKala.CurrentRow.Index].Value.ToString();
            frm.txtColor.Text = dgvKala[3, dgvKala.CurrentRow.Index].Value.ToString();
            frm.txtTedad.Text = dgvKala[4, dgvKala.CurrentRow.Index].Value.ToString();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                Display();
            }
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            if (dgvKala.RowCount == 0)
            {
                MessageBox.Show("موردی برای ویرایش وجود ندارد");
                return;
            }
            //if (Convert.ToString(AccessLevel.CodeM) != dgvKala.CurrentRow.Cells[6].Value.ToString())
            //{
            //    //buttonX1.Enabled = false;
            //    MessageBox.Show("شما مجاز به انجام این عملیات نیستید. انجام این کار به شما محول نشده است");
            //    return;
            //}

            frmOrderSend frm = new frmOrderSend();
            frm.txtIdCHKP.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
            frm.lblFlag.Text = dgvKala[0, dgvKala.CurrentRow.Index].Value.ToString();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Display();
            }
        }

        private void dgvKala_MouseUp(object sender, MouseEventArgs e)
        {
            if (Convert.ToString(AccessLevel.CodeM) != dgvKala.CurrentRow.Cells[6].Value.ToString())
                buttonX1.Enabled = false;
            else
                buttonX1.Enabled = true;
        }
    }
}
