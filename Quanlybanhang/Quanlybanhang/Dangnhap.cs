using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Quanlybanhang
{
    public partial class Dangnhap : Form
    {
        SqlConnection conn = null;
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        public Dangnhap()
        {
            InitializeComponent();
        }

        private void Dangnhap_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(ketnoi);
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            //Khai báo biến trả lời
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "trả lời", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                this.Close();
        }
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string tk = txtUser.Text;
                string mk = txtPassword.Text;
                string sql = "Select * from thanhvien where Username='" + tk + "' and MatKhau='" + mk + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader da = cmd.ExecuteReader();

                if (da.Read() == true)
                {
                    da.Close();          // ✅ đóng reader
                    conn.Close();        // ✅ đóng connection
                    MessageBox.Show("Đăng nhập thành công");
                    this.Close();
                }
                else
                {
                    da.Close();          // ✅ đóng reader
                    conn.Close();        // ✅ đóng connection
                    MessageBox.Show("Bạn nhập sai username hoặc password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }
    }
}
