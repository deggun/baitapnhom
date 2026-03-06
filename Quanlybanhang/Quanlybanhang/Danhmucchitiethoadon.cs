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
    public partial class Danhmucchitiethoadon : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daChiTiet = null;
        DataTable dtChiTiet = null;
        bool Them;
        public Danhmucchitiethoadon()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daChiTiet = new SqlDataAdapter("SELECT * FROM CHITIETHOADON", conn);
                dtChiTiet = new DataTable();
                dtChiTiet.Clear();
                daChiTiet.Fill(dtChiTiet);
                dgvChiTietHoaDon.DataSource = dtChiTiet;
                dgvChiTietHoaDon.AutoResizeColumns();

              
                this.txtMaHD.ResetText();
                this.txtMaSP.ResetText();
                this.txtSoLuong.ResetText();

                
                this.btnLuu.Enabled = false;
                this.btnHuybo.Enabled = false;
                this.panel1.Enabled = false;

                
                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnXoa.Enabled = true;
                this.btnThoat.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table CHITIETHOADON. Lỗi rồi!!!");
            }
        }

        private void Danhmucchitiethoadon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void Danhmucchitiethoadon_FormClosing(object sender, FormClosingEventArgs e)
        {
            dtChiTiet.Dispose();
            dtChiTiet = null;
            conn = null;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;
            this.txtMaHD.ResetText();
            this.txtMaSP.ResetText();
            this.txtSoLuong.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaHD.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
            if (dgvChiTietHoaDon.CurrentCell == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Them = false;
            int r = dgvChiTietHoaDon.CurrentCell.RowIndex;

            this.txtMaHD.Text = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
            this.txtMaSP.Text = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();
            this.txtSoLuong.Text = dgvChiTietHoaDon.Rows[r].Cells[2].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaHD.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
           
            if (dgvChiTietHoaDon.CurrentCell == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            conn = new SqlConnection(ketnoi);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                int r = dgvChiTietHoaDon.CurrentCell.RowIndex;
                string strMAHD = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
                string strMASP = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();

                cmd.CommandText = "Delete From ChiTietHoaDon Where MaHD='"
                                + strMAHD + "' AND MaSP='" + strMASP + "'";
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa xong!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Không xóa được. Lỗi rồi!");
            }
            conn.Close();
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaHD.ResetText();
            this.txtMaSP.ResetText();
            this.txtSoLuong.ResetText();

            this.btnThem.Enabled = true;
            this.btnSua.Enabled = true;
            this.btnXoa.Enabled = true;
            this.btnThoat.Enabled = true;

            this.btnLuu.Enabled = false;
            this.btnHuybo.Enabled = false;
            this.panel1.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(ketnoi); 
            conn.Open();

            if (Them) // INSERT
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = "Insert Into ChiTietHoaDon Values('" +
                        this.txtMaHD.Text + "','" +
                        this.txtMaSP.Text + "'," +
                        this.txtSoLuong.Text + ")";

                    cmd.ExecuteNonQuery();
                    LoadData();
                    MessageBox.Show("Đã thêm xong!");
                }
                catch (SqlException)
                {
                    MessageBox.Show("Không thêm được. Lỗi rồi!");
                }
            }

            if (!Them)
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;

                    int r = dgvChiTietHoaDon.CurrentCell.RowIndex;
                    string strMAHD = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
                    string strMASP = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();

                    cmd.CommandText = "Update ChiTietHoaDon Set SoLuong=" +
                        this.txtSoLuong.Text +
                        " Where MaHD='" + strMAHD +
                        "' AND MaSP='" + strMASP + "'";

                    cmd.ExecuteNonQuery();
                    LoadData();
                    MessageBox.Show("Đã sửa xong!");
                }
                catch (SqlException)
                {
                    MessageBox.Show("Không sửa được. Lỗi rồi!");
                }
            }

            conn.Close();
        }

        private void Danhmucchitiethoadon_Load_1(object sender, EventArgs e)
        {

        }
    }
}
