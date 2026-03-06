using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quanlybanhang
{
    public partial class DoiMatKhau : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;

        public DoiMatKhau()
        {
            InitializeComponent();
        }

        private void DoiMatKhau_Load_1(object sender, EventArgs e)
        {
            conn = new SqlConnection(ketnoi);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra ô trống
            if (txtMatKhauCu.Text == "" || txtMatKhauMoi.Text == "" || txtXacNhan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu mới và xác nhận có khớp không
            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ketnoi);
                conn.Open();
                // Kiểm tra mật khẩu cũ có đúng không
                string sql = "SELECT * FROM thanhvien WHERE MatKhau='" + txtMatKhauCu.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader da = cmd.ExecuteReader();

                if (da.Read() == true)
                {
                    da.Close();
                    // Cập nhật mật khẩu mới
                    SqlCommand cmdUpdate = new SqlCommand();
                    cmdUpdate.Connection = conn;
                    cmdUpdate.CommandType = CommandType.Text;
                    cmdUpdate.CommandText =
                        "UPDATE thanhvien SET MatKhau='" + txtMatKhauMoi.Text +
                        "' WHERE MatKhau='" + txtMatKhauCu.Text + "'";
                    cmdUpdate.ExecuteNonQuery();
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    da.Close();
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
