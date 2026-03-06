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
    public partial class DMThanhpho : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        // Đối tương kết nối
        SqlConnection conn = null;
        // Đối tượng đưa dữ liệu vào DataTable dtTable
        SqlDataAdapter daTable = null;
        // Đối tượng hiển thị dữ liệu trên Form
        DataTable dtTable = null;
        public DMThanhpho()
        {
            InitializeComponent();
        }

        private void DMThanhpho_Load(object sender, EventArgs e)
        {
            this.lblDanhmucj.Text = "DANH MỤC THÀNH PHỐ";
            try
            {
                // Khởi động connection
                conn = new SqlConnection(ketnoi);
                //xử lý danh mục
                int intDM = Convert.ToInt32(this.Text);
                switch(intDM)
                {
                    case 1:
                        this.Text = "Danh Mục Thành Phố";
                        lblDanhmucj.Text = "Danh Mục Thành Phố";
                        daTable = new SqlDataAdapter("SELECT ThanhPho, TenThanhPho FROM THANHPHO", conn);
                        break;
                    case 2:
                        this.Text = "Danh Mục Khách Hàng";
                        lblDanhmucj.Text = "Danh Mục Khách Hàng";
                        daTable = new SqlDataAdapter("SELECT MaKH, TenCTy, Diachi, Thanhpho, Dienthoai FROM KHACHHANG", conn);
                        break;
                    case 3:
                        this.Text = "Danh Mục Nhân Viên";
                        lblDanhmucj.Text = "Danh Mục Nhân Viên";
                        daTable = new SqlDataAdapter("SELECT MaNV, Ho, Ten, GioiTinh, NgayNV, DiaChi, DienThoai FROM NHANVIEN", conn);
                        break;
                    case 4:
                        this.Text = "Danh Mục Sản Phẩm";
                        lblDanhmucj.Text = "Danh Mục Sản Phẩm";
                        daTable = new SqlDataAdapter("SELECT Masp, Tensp, Donvitinh, Dongia, Hinh FROM SANPHAM", conn);
                        break;
                    case 5:
                        this.Text = "Danh Mục Hóa Đơn";
                        lblDanhmucj.Text = "Danh Mục Hóa Đơn";
                        daTable = new SqlDataAdapter("SELECT MaHD, MaKH, MaNV, Ngaylaphd, Ngaynhanhang FROM HOADON", conn);
                        break;
                    case 6:
                        this.Text = "Danh Mục Chi Tiết Hóa Đơn";
                        lblDanhmucj.Text = "Danh Mục Chi Tiết Hóa Đơn";
                        daTable = new SqlDataAdapter("SELECT MaHD, MaSP, SoLuong FROM CHITIETHOADON", conn);
                        break;
                    default:
                        break;
                }
                // Vận chuyển dữ liệu lên DataTable dtTable
                dtTable = new DataTable();
                dtTable.Clear();
                daTable.Fill(dtTable);
                // Đưa dữ liệu lên DataGridView
                dataGridView1.DataSource = dtTable;
                // Thay đổi độ rộng cột
                dataGridView1.AutoResizeColumns();
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table. Lỗi rồi!!!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
