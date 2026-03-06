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
    public partial class Danhmucnhanvien : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daNhanVien = null;
        DataTable dtNhanVien = null;
        bool Them;

        public Danhmucnhanvien()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daNhanVien = new SqlDataAdapter("SELECT * FROM NHANVIEN", conn);
                dtNhanVien = new DataTable();
                dtNhanVien.Clear();
                daNhanVien.Fill(dtNhanVien);
                dgvNhanVien.DataSource = dtNhanVien;
                dgvNhanVien.AutoResizeColumns();

                // Xóa trống các đối tượng trong Panel
                this.txtMaNV.ResetText();
                this.txtHo.ResetText();
                this.txtTen.ResetText();
                this.txtGioiTinh.ResetText();
                this.txtNgayNV.ResetText();
                this.txtDiaChi.ResetText();
                this.txtDienThoai.ResetText();
                this.txtHinh.ResetText();           // ✅ thêm Hình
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
                MessageBox.Show("Không lấy được nội dung trong table NHANVIEN. Lỗi rồi!!!");
            }
        }

        private void Danhmucnhanvien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void Danhmucnhanvien_FormClosing(object sender, FormClosingEventArgs e)
        {
            dtNhanVien.Dispose();
            dtNhanVien = null;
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
            this.txtMaNV.ResetText();
            this.txtHo.ResetText();
            this.txtTen.ResetText();
            this.txtGioiTinh.ResetText();
            this.txtNgayNV.ResetText();
            this.txtDiaChi.ResetText();
            this.txtDienThoai.ResetText();
            this.txtHinh.ResetText();               // ✅ thêm Hình VD:images\nv001.jpg
            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;
            this.txtMaNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            int r = dgvNhanVien.CurrentCell.RowIndex;
            this.txtMaNV.Text = dgvNhanVien.Rows[r].Cells[0].Value.ToString();
            this.txtHo.Text = dgvNhanVien.Rows[r].Cells[1].Value.ToString();
            this.txtTen.Text = dgvNhanVien.Rows[r].Cells[2].Value.ToString();
            this.txtGioiTinh.Text = dgvNhanVien.Rows[r].Cells[3].Value.ToString();
            this.txtNgayNV.Text = dgvNhanVien.Rows[r].Cells[4].Value.ToString();
            this.txtDiaChi.Text = dgvNhanVien.Rows[r].Cells[5].Value.ToString();
            this.txtDienThoai.Text = dgvNhanVien.Rows[r].Cells[6].Value.ToString();
            // Cells[7] là cột Hình - kiểm tra null
            this.txtHinh.Text = dgvNhanVien.Rows[r].Cells[7].Value == DBNull.Value
                                     ? "" : dgvNhanVien.Rows[r].Cells[7].Value.ToString();
            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;
            this.txtMaNV.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                int r = dgvNhanVien.CurrentCell.RowIndex;
                string strMANV = dgvNhanVien.Rows[r].Cells[0].Value.ToString();
                cmd.CommandText = "Delete From NhanVien Where MaNV='" + strMANV + "'";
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
            this.txtMaNV.ResetText();
            this.txtHo.ResetText();
            this.txtTen.ResetText();
            this.txtGioiTinh.ResetText();
            this.txtNgayNV.ResetText();
            this.txtDiaChi.ResetText();
            this.txtDienThoai.ResetText();
            this.txtHinh.ResetText();               // ✅ thêm Hình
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
            conn.Open();
            if (Them) // INSERT
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText =
                        "Insert Into NhanVien Values('" +
                        this.txtMaNV.Text + "',N'" +
                        this.txtHo.Text + "',N'" +
                        this.txtTen.Text + "','" +
                        this.txtGioiTinh.Text + "','" +
                        this.txtNgayNV.Text + "',N'" +
                        this.txtDiaChi.Text + "','" +
                        this.txtDienThoai.Text + "','" +
                        this.txtHinh.Text + "')";   // ✅ thêm Hình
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
                    int r = dgvNhanVien.CurrentCell.RowIndex;
                    string strMANV = dgvNhanVien.Rows[r].Cells[0].Value.ToString();
                    cmd.CommandText =
                        "Update NhanVien Set Ho=N'" + this.txtHo.Text +
                        "', Ten=N'" + this.txtTen.Text +
                        "', GioiTinh='" + this.txtGioiTinh.Text +
                        "', NgayNV='" + this.txtNgayNV.Text +
                        "', DiaChi=N'" + this.txtDiaChi.Text +
                        "', DienThoai='" + this.txtDienThoai.Text +
                        "', Hinh='" + this.txtHinh.Text +          // ✅ thêm Hình
                        "' Where MaNV='" + strMANV + "'";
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
    }
}
