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
    public partial class Danhmuchoadon : Form
    {
        string ketnoi = "Data Source=LAPTOP-GU7SGMNR\\MSSQLSERVER02;Initial Catalog=quanlybanhang;Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daHoaDon = null;
        DataTable dtHoaDon = null;
        bool Them;
        public Danhmuchoadon()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi); // ✅ tạo conn mới mỗi lần LoadData
                daHoaDon = new SqlDataAdapter("SELECT * FROM HOADON", conn);
                dtHoaDon = new DataTable();
                dtHoaDon.Clear();
                daHoaDon.Fill(dtHoaDon);
                dgvHoaDon.DataSource = dtHoaDon;
                dgvHoaDon.AutoResizeColumns();

                this.txtMaHD.ResetText();
                this.txtMaKH.ResetText();
                this.txtMaNV.ResetText();
                this.txtNgayLapHD.ResetText();
                this.txtNgayNhanHang.ResetText();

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
                MessageBox.Show("Không lấy được nội dung trong table HOADON. Lỗi rồi!!!");
            }
        }

        private void Danhmuchoadon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void Danhmuchoadon_FormClosing(object sender, FormClosingEventArgs e)
        {
            dtHoaDon.Dispose();
            dtHoaDon = null;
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
            this.txtMaKH.ResetText();
            this.txtMaNV.ResetText();
            this.txtNgayLapHD.ResetText();
            this.txtNgayNhanHang.ResetText();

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
            // ✅ Kiểm tra đã chọn dòng chưa
            if (dgvHoaDon.CurrentCell == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Them = false;
            int r = dgvHoaDon.CurrentCell.RowIndex;
            this.txtMaHD.Text = dgvHoaDon.Rows[r].Cells[0].Value.ToString();
            this.txtMaKH.Text = dgvHoaDon.Rows[r].Cells[1].Value.ToString();
            this.txtMaNV.Text = dgvHoaDon.Rows[r].Cells[2].Value.ToString();
            this.txtNgayLapHD.Text = dgvHoaDon.Rows[r].Cells[3].Value.ToString();
            this.txtNgayNhanHang.Text = dgvHoaDon.Rows[r].Cells[4].Value.ToString();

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
            // ✅ Kiểm tra đã chọn dòng chưa
            if (dgvHoaDon.CurrentCell == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            conn = new SqlConnection(ketnoi); // ✅ tạo conn mới
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                int r = dgvHoaDon.CurrentCell.RowIndex;
                string strMAHD = dgvHoaDon.Rows[r].Cells[0].Value.ToString();
                cmd.CommandText = "Delete From HoaDon Where MaHD='" + strMAHD + "'";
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
            this.txtMaKH.ResetText();
            this.txtMaNV.ResetText();
            this.txtNgayLapHD.ResetText();
            this.txtNgayNhanHang.ResetText();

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
            conn = new SqlConnection(ketnoi); // ✅ tạo conn mới
            conn.Open();

            if (Them) // INSERT
            {
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText =
                        "Insert Into HoaDon Values('" +
                        this.txtMaHD.Text + "','" +
                        this.txtMaKH.Text + "','" +
                        this.txtMaNV.Text + "','" +
                        this.txtNgayLapHD.Text + "','" +
                        this.txtNgayNhanHang.Text + "')";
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
                    int r = dgvHoaDon.CurrentCell.RowIndex;
                    string strMAHD = dgvHoaDon.Rows[r].Cells[0].Value.ToString();
                    cmd.CommandText =
                        "Update HoaDon Set MaKH='" + this.txtMaKH.Text +
                        "', MaNV='" + this.txtMaNV.Text +
                        "', NgayLapHD='" + this.txtNgayLapHD.Text +
                        "', NgayNhanHang='" + this.txtNgayNhanHang.Text +
                        "' Where MaHD='" + strMAHD + "'";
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

        private void Danhmuchoadon_Load_1(object sender, EventArgs e)
        {

        }
    }
}
