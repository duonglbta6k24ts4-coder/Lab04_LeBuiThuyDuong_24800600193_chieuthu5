using QuanLySinhVien.BLL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class FormQuanlykhoa : Form
    {
        private readonly KhoaBLL _khoaBLL = new KhoaBLL();
        private int? _idDangSua = null;

        public FormQuanlykhoa()
        {
            InitializeComponent();
            numNamThanhLap.Minimum = 1900;
            numNamThanhLap.Maximum = DateTime.Now.Year;
            numTongSoGiangVien.Minimum = 0;
            numTongSoGiangVien.Maximum = 10000;
        }

        private void FormQuanlykhoa_Load(object? sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSachKhoa();
        }

        private void chkNamChuaRo_CheckedChanged(object? sender, EventArgs e)
            => numNamThanhLap.Enabled = !chkNamChuaRo.Checked;

        private void chkGvChuaRo_CheckedChanged(object? sender, EventArgs e)
            => numTongSoGiangVien.Enabled = !chkGvChuaRo.Checked;

        private void LoadDanhSachKhoa()
        {
            try
            {
                var rows = _khoaBLL.LayDanhSach()
                    .Select(k => new
                    {
                        k.Id,
                        TenKhoa = k.TenKhoa,
                        NamThanhLap = k.NamThanhLap.HasValue ? k.NamThanhLap.Value.ToString() : "Chưa có",
                        TongSoGiangVien = k.TongSoGiangVien.HasValue ? k.TongSoGiangVien.Value.ToString() : "Chưa có"
                    })
                    .ToList();

                dgvKhoa.DataSource = rows;
                if (dgvKhoa.Columns["Id"] != null) dgvKhoa.Columns["Id"].Visible = false;
                if (dgvKhoa.Columns["TenKhoa"] != null) dgvKhoa.Columns["TenKhoa"].HeaderText = "Tên Khoa";
                if (dgvKhoa.Columns["NamThanhLap"] != null) dgvKhoa.Columns["NamThanhLap"].HeaderText = "Năm thành lập";
                if (dgvKhoa.Columns["TongSoGiangVien"] != null) dgvKhoa.Columns["TongSoGiangVien"].HeaderText = "Tổng số Giảng viên";

                lblTongSoKhoa.Text = $"Tổng số Khoa: {rows.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi kết nối CSDL";
                MessageBox.Show($"Không thể tải danh sách Khoa:\n{ex.Message}", "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool DocVaValidate(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien)
        {
            tenKhoa = txtTenKhoa.Text.Trim();
            namThanhLap = null;
            tongSoGiangVien = null;

            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập Tên Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return false;
            }

            if (!chkNamChuaRo.Checked)
                namThanhLap = (int)numNamThanhLap.Value;

            if (!chkGvChuaRo.Checked)
                tongSoGiangVien = (int)numTongSoGiangVien.Value;

            return true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!DocVaValidate(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien))
                return;

            try
            {
                var kq = _khoaBLL.ThemKhoa(tenKhoa, namThanhLap, tongSoGiangVien);
                if (!kq.ok)
                {
                    MessageBox.Show(kq.message, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(kq.message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Thêm Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!_idDangSua.HasValue)
            {
                MessageBox.Show("Chọn một Khoa trên bảng để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!DocVaValidate(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien))
                return;

            try
            {
                var kq = _khoaBLL.SuaKhoa(_idDangSua.Value, tenKhoa, namThanhLap, tongSoGiangVien);
                if (!kq.ok)
                {
                    MessageBox.Show(kq.message, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(kq.message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!_idDangSua.HasValue)
            {
                MessageBox.Show("Chọn một Khoa trên bảng để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa Khoa này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var kq = _khoaBLL.XoaKhoa(_idDangSua.Value);
                if (!kq.ok)
                {
                    MessageBox.Show(kq.message, "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(kq.message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvKhoa.Rows[e.RowIndex].Cells["Id"].Value is not int khoaId) return;

            var khoa = _khoaBLL.LayTheoId(khoaId);
            if (khoa == null) return;

            _idDangSua = khoa.Id;
            txtTenKhoa.Text = khoa.TenKhoa;

            chkNamChuaRo.Checked = !khoa.NamThanhLap.HasValue;
            numNamThanhLap.Value = khoa.NamThanhLap.HasValue
                ? Math.Clamp(khoa.NamThanhLap.Value, numNamThanhLap.Minimum, numNamThanhLap.Maximum)
                : 1900;

            chkGvChuaRo.Checked = !khoa.TongSoGiangVien.HasValue;
            numTongSoGiangVien.Value = khoa.TongSoGiangVien.HasValue
                ? Math.Clamp(khoa.TongSoGiangVien.Value, numTongSoGiangVien.Minimum, numTongSoGiangVien.Maximum)
                : 0;
        }

        private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoiForm();

        private void LamMoiForm()
        {
            _idDangSua = null;
            txtTenKhoa.Clear();
            numNamThanhLap.Value = 1900;
            chkNamChuaRo.Checked = true;
            numTongSoGiangVien.Value = 0;
            chkGvChuaRo.Checked = true;
            dgvKhoa.ClearSelection();
            txtTenKhoa.Focus();
        }
    }
}