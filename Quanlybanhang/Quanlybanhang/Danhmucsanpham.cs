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

    public partial class Danhmucsanpham : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daSanPham = null;
        DataTable dtSanPham = null;
        bool Them;

        public Danhmucsanpham()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daSanPham = new SqlDataAdapter("SELECT * FROM SANPHAM", conn);
                dtSanPham = new DataTable();
                dtSanPham.Clear();
                daSanPham.Fill(dtSanPham);
                dgvSanPham.DataSource = dtSanPham;
                dgvSanPham.AutoResizeColumns();

                // Xóa trống các đối tượng trong Panel
                this.txtMaSP.ResetText();
                this.txtTenSP.ResetText();
                this.txtDonViTinh.ResetText();
                this.txtDonGia.ResetText();
                this.txtHinh.ResetText();
                // Không cho thao tác trên các nút Lưu / Hủy
                this.btnLuu.Enabled = false;
                this.btnHuybo.Enabled = false;
                this.panel1.Enabled = false;
                // Cho thao tác trên các nút Thêm / Sửa / Xóa / Thoát
                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnXoa.Enabled = true;
                this.btnThoat.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table SANPHAM. Lỗi rồi!!!");
            }
        }

        private void Danhmucsanpham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void Danhmucsanpham_FormClosing(object sender, FormClosingEventArgs e)
        {
            dtSanPham.Dispose();
            dtSanPham = null;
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
            this.txtMaSP.ResetText();
            this.txtTenSP.ResetText();
            this.txtDonViTinh.ResetText();
            this.txtDonGia.ResetText();
            this.txtHinh.ResetText();
            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;
            this.txtMaSP.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            int r = dgvSanPham.CurrentCell.RowIndex;
            this.txtMaSP.Text = dgvSanPham.Rows[r].Cells[0].Value.ToString();
            this.txtTenSP.Text = dgvSanPham.Rows[r].Cells[1].Value.ToString();
            this.txtDonViTinh.Text = dgvSanPham.Rows[r].Cells[2].Value.ToString();
            this.txtDonGia.Text = dgvSanPham.Rows[r].Cells[3].Value.ToString();
            // Cells[4] là cột Hình - kiểm tra null trước khi lấy VD:images\nv001.jpg
            this.txtHinh.Text = dgvSanPham.Rows[r].Cells[4].Value == DBNull.Value
                                     ? "" : dgvSanPham.Rows[r].Cells[4].Value.ToString();
            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;
            this.txtMaSP.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            conn.Open();
            if (Them) // INSERT
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText =
                        "Insert Into SanPham Values('" +
                        this.txtMaSP.Text + "',N'" +
                        this.txtTenSP.Text + "',N'" +
                        this.txtDonViTinh.Text + "'," +
                        this.txtDonGia.Text + ",'" +
                        this.txtHinh.Text + "')";
                    cmd.ExecuteNonQuery();
                    LoadData();
                    MessageBox.Show("Đã thêm xong!");
                }
                catch (SqlException)
                {
                    MessageBox.Show("Không thêm được. Lỗi rồi!");
                }
            }
            if (!Them) // UPDATE
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    int r = dgvSanPham.CurrentCell.RowIndex;
                    string strMASP = dgvSanPham.Rows[r].Cells[0].Value.ToString();
                    cmd.CommandText =
                        "Update SanPham Set TenSP=N'" + this.txtTenSP.Text +
                        "', DonViTinh=N'" + this.txtDonViTinh.Text +
                        "', DonGia=" + this.txtDonGia.Text +
                        ", Hinh='" + this.txtHinh.Text +
                        "' Where MaSP='" + strMASP + "'";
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

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaSP.ResetText();
            this.txtTenSP.ResetText();
            this.txtDonViTinh.ResetText();
            this.txtDonGia.ResetText();
            this.txtHinh.ResetText();
            this.btnThem.Enabled = true;
            this.btnSua.Enabled = true;
            this.btnXoa.Enabled = true;
            this.btnThoat.Enabled = true;
            this.btnLuu.Enabled = false;
            this.btnHuybo.Enabled = false;
            this.panel1.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                int r = dgvSanPham.CurrentCell.RowIndex;
                string strMASP = dgvSanPham.Rows[r].Cells[0].Value.ToString();
                cmd.CommandText = "Delete From SanPham Where MaSP='" + strMASP + "'";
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
    }
}
