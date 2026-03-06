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
    public partial class Form1 : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        public void XemDanhMuc(int intDanhmuc)
        {
            DMThanhpho tp = new DMThanhpho();
            tp.Text = intDanhmuc.ToString();
            tp.ShowDialog();
        }
        public Form1()
        {
            InitializeComponent();
        }
        private void dangnhap_FormClosed(object sender, FormClosedEventArgs e)
        {
          
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Dangnhap dangnhap = new Dangnhap();
            dangnhap.FormClosed += dangnhap_FormClosed; 
            dangnhap.ShowDialog();
            this.WindowState = FormWindowState.Normal;
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dangnhap dangnhap = new Dangnhap();
            dangnhap.ShowDialog();
        }

        private void danhMụcThànhPhốToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(1);
        }

        private void danhMụcKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(2);
        }

        private void danhMụcHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(5);
        }

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(6);
        }

        private void danhMụcSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(4);
        }

        private void danhMụcNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(3);
        }
        private void danhMụcThànhPhốToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmucthanhpho dmtp = new Danhmucthanhpho();
            dmtp.Text = "Quản lý danh mục Thành Phố";
            dmtp.ShowDialog();
        }

        private void danhMụcHóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmuchoadon dmhd = new Danhmuchoadon();
            dmhd.Text = "Quản lý danh mục Hóa Đơn";
            dmhd.ShowDialog();
        }

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmucchitiethoadon dmcthd = new Danhmucchitiethoadon();
            dmcthd.Text = "Quản lý danh mục Chi Tiết Hóa Đơn";
            dmcthd.ShowDialog();
        }

        private void danhMụcKháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmuckhachhang dmkh = new Danhmuckhachhang();
            dmkh.Text = "Quản lý danh mục Khách Hàng";
            dmkh.ShowDialog();
        }

        private void danhMụcNhânViênToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmucnhanvien dmnv = new Danhmucnhanvien();
            dmnv.Text = "Quản lý danh mục Nhân Viên";
            dmnv.ShowDialog();
        }

        private void danhMụcSảnPhẩmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Danhmucsanpham dmsp = new Danhmucsanpham();
            dmsp.Text = "Quản lý danh mục Sản Phẩm";
            dmsp.ShowDialog();
        }
        public void XemThongKe(int intNhom)
        {
            ThongKe tk = new ThongKe();
            tk.Text = intNhom.ToString();
            tk.ShowDialog();
        }

        // Khách Hàng theo Thành Phố
        private void kháchHàngTheoThànhPhốToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemThongKe(1);
        }

        // Hóa Đơn theo Khách Hàng
        private void hóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemThongKe(2);
        }

        // Hóa Đơn theo Sản Phẩm
        private void hóaĐơnTheoSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemThongKe(3);
        }

        // Hóa Đơn theo Nhân Viên
        private void hóaĐơnTheoNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemThongKe(4);
        }

        // Chi Tiết Hóa Đơn theo Nhân Viên
        private void chiTiếtHóaĐơnTheoNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemThongKe(5);
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "HƯỚNG DẪN SỬ DỤNG\n\n" +
        "1. Đăng nhập vào hệ thống\n" +
        "2. Xem Danh Mục: Xem thông tin các danh mục\n" +
        "3. Quản lý Danh Mục: Thêm, Sửa, Xóa dữ liệu\n" +
        "4. Quản lý theo nhóm: Xem báo cáo thống kê\n" +
        "5. Thoát: Đóng chương trình",
        "Hướng Dẫn Sử Dụng",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void tácGiảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "THÔNG TIN TÁC GIẢ\n\n" +
                "Trần Văn Nhật\n" +
                "Trần Đăng Dương\n" +
                "Nguyễn Anh Dũng\n" +
                "Nguyễn Thu Oanh",
                "Thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void cấuHiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "CẤU HÌNH HỆ THỐNG\n\n" +
        "Server:   LAPTOP-GU7SGMNR\\MSSQLSERVER02\n" +
        "Database: quanlybanhang\n" +
        "Bảo mật:  Windows Authentication",
        "Cấu Hình Hệ Thống",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void quảnLýNgườiDùngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dangnhap dangnhap = new Dangnhap();
            dangnhap.ShowDialog();
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoiMatKhau dmk = new DoiMatKhau();
            dmk.ShowDialog();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show(
        "Bạn có chắc muốn thoát không?",
        "Trả lời",
        MessageBoxButtons.OKCancel,
        MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
