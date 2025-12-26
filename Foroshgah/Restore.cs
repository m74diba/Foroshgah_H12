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
namespace Foroshgah
{
    public partial class Restore : Office2007Form
    {
        string filename;
        SqlDataAdapter Adapter = new SqlDataAdapter();
         SqlConnection con = new SqlConnection(con1.ConnectionS);
      //  SqlConnection Con1 = new SqlConnection(con1.ConnectionS);
        public Restore()
        {
            InitializeComponent();
        }

        private void Restore_Load(object sender, EventArgs e)
        {

        }

        private void btn_Brows_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.ShowDialog();
                if ((openFileDialog1.FileName != "") && (openFileDialog1.FileName != "openFileDialog1"))
                {
                    filename = openFileDialog1.FileName;
                    textBox1.Text = filename;
                }
            }
            catch { }
        }

        private void btn_Restor_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                try
                {

                    string command_text = "ALTER DATABASE Foroshgahdb SET SINGLE_USER WITH ROLLBACK IMMEDIATE" + " USE master; RESTORE DATABASE Foroshgahdb FROM DISK =N'" + filename + "'WITH REPLACE ;" + "ALTER DATABASE Foroshgahdb SET MULTI_USER WITH ROLLBACK IMMEDIATE USE MASTER";
                    Adapter.SelectCommand = new SqlCommand();
                    Adapter.SelectCommand.Connection = con;
                    Adapter.SelectCommand.CommandText = command_text;
                    if (!(con.State == ConnectionState.Open))
                    {
                        con.Open();
                    }
                    Adapter.SelectCommand.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("بازیابی اطلاعات با موفقیت انجام شد");
                    //MessageBox.Show("اعمال تغییرات بعد از راه اندازی مجدد سیستم انجام می شود");
                    //Application.Exit();
                }
                catch
                {
                    MessageBox.Show("خطا در بازیابی اطلاعات");

                }
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
