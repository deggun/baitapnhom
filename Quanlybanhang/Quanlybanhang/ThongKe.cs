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
    public partial class ThongKe : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        public ThongKe()
        {
            InitializeComponent();
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                int intDM = Convert.ToInt32(this.Text);

                switch (intDM)
                {
                    case 1: // Khách Hàng theo Thành Phố
                        this.Text = "Khách Hàng theo Thành Phố";
                        lblDanhmucj.Text = "Khách Hàng theo Thành Phố";
                        daTable = new SqlDataAdapter(
                            "SELECT KH.Makh, KH.Tencty, KH.Diachi, KH.Dienthoai, TP.Tenthanhpho " +
                            "FROM KHACHHANG KH JOIN THANHPHO TP ON KH.Thanhpho = TP.Thanhpho " +
                            "ORDER BY TP.Tenthanhpho", conn);
                        break;

                    case 2: // Hóa Đơn theo Khách Hàng
                        this.Text = "Hóa Đơn theo Khách Hàng";
                        lblDanhmucj.Text = "Hóa Đơn theo Khách Hàng";
                        daTable = new SqlDataAdapter(
                            "SELECT HD.Mahd, HD.Makh, KH.Tencty, HD.Manv, HD.Ngaylaphd, HD.Ngaynhanhang " +
                            "FROM HOADON HD JOIN KHACHHANG KH ON HD.Makh = KH.Makh " +
                            "ORDER BY KH.Tencty", conn);
                        break;

                    case 3: // Hóa Đơn theo Sản Phẩm
                        this.Text = "Hóa Đơn theo Sản Phẩm";
                        lblDanhmucj.Text = "Hóa Đơn theo Sản Phẩm";
                        daTable = new SqlDataAdapter(
                            "SELECT HD.Mahd, SP.Tensp, CT.Soluong, SP.Dongia, " +
                            "(CT.Soluong * SP.Dongia) AS ThanhTien " +
                            "FROM CHITIETHOADON CT " +
                            "JOIN HOADON HD ON CT.Mahd = HD.Mahd " +
                            "JOIN SANPHAM SP ON CT.Masp = SP.Masp " +
                            "ORDER BY SP.Tensp", conn);
                        break;

                    case 4: // Hóa Đơn theo Nhân Viên
                        this.Text = "Hóa Đơn theo Nhân Viên";
                        lblDanhmucj.Text = "Hóa Đơn theo Nhân Viên";
                        daTable = new SqlDataAdapter(
                            "SELECT HD.Mahd, NV.Ho + ' ' + NV.Ten AS HoTen, " +
                            "HD.Makh, HD.Ngaylaphd, HD.Ngaynhanhang " +
                            "FROM HOADON HD JOIN NHANVIEN NV ON HD.Manv = NV.Manv " +
                            "ORDER BY NV.Ho, NV.Ten", conn);
                        break;

                    case 5: // Chi Tiết Hóa Đơn theo Nhân Viên
                        this.Text = "Chi Tiết Hóa Đơn Theo Nhân Viên";
                        lblDanhmucj.Text = "Chi Tiết Hóa Đơn Theo Nhân Viên";
                        daTable = new SqlDataAdapter(
                            "SELECT NV.Ho + ' ' + NV.Ten AS HoTen, HD.Mahd, " +
                            "SP.Tensp, CT.Soluong, SP.Dongia, " +
                            "(CT.Soluong * SP.Dongia) AS ThanhTien " +
                            "FROM CHITIETHOADON CT " +
                            "JOIN HOADON HD ON CT.Mahd = HD.Mahd " +
                            "JOIN NHANVIEN NV ON HD.Manv = NV.Manv " +
                            "JOIN SANPHAM SP ON CT.Masp = SP.Masp " +
                            "ORDER BY NV.Ho, NV.Ten", conn);
                        break;

                    default:
                        break;
                }

                dtTable = new DataTable();
                dtTable.Clear();
                daTable.Fill(dtTable);
                dataGridView1.DataSource = dtTable;
                dataGridView1.AutoResizeColumns();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message); // hiện lỗi cụ thể để dễ debug
            }
        }

        private void btnTrove_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}