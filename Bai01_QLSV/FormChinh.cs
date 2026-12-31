using Bai01_QLSV.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai01_QLSV
{
    public partial class FormChinh : Form
    {
        private int? idDangSua = null;
        private bool dangNapDuLieu = false;

        public FormChinh()
        {
            InitializeComponent();
            KeyPreview = true;
            KeyDown += FormChinh_KeyDown;
        }

        // KHI MO FORM
        private void FormChinh_Load(object sender, EventArgs e)
        {
            CauHinhDataGridView();
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
            LamMoiForm();
        }

        // CAU HINH DATAGRIDVIEW
        private void CauHinhDataGridView()
        {
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.RowHeadersVisible = false;
        }

        // TAI DANH SACH KHOA
        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();

                var danhSachKhoa = db.Khoas
                    .OrderBy(k => k.TenKhoa)
                    .ToList();

                cboKhoa.DataSource = null;
                cboKhoa.Items.Clear();

                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.DataSource = danhSachKhoa;

                if (danhSachKhoa.Count > 0)
                    cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khoa: " + ex.Message);
            }
        }

        // THEM KHOA
        private void btnThemKhoa_Click_1(object sender, EventArgs e)
        {
            FormThemKhoa formThemKhoa = new FormThemKhoa();

            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string tenKhoa = formThemKhoa.TenKhoaMoi!.Trim();

                    using var db = new QuanLySinhVienDbContext();

                    bool daTonTai = db.Khoas.Any(k =>
                        k.TenKhoa.ToLower() == tenKhoa.ToLower());

                    if (daTonTai)
                    {
                        MessageBox.Show("Khoa này đã tồn tại!");
                        return;
                    }

                    db.Khoas.Add(new Khoa
                    {
                        TenKhoa = tenKhoa
                    });

                    db.SaveChanges();

                    LayDanhSachKhoa();

                    MessageBox.Show("Thêm khoa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm khoa: " + ex.Message);
                }
            }
        }

        // TAI DANH SACH SINH VIEN
        private void LayDanhSachSinhVien()
        {
            dangNapDuLieu = true;
            try
            {
                using var db = new QuanLySinhVienDbContext();

                var danhSach = db.SinhViens
                    .Include(sv => sv.Khoa)
                    .ToList();

                dgvSinhVien.Rows.Clear();

                foreach (var sv in danhSach)
                {
                    int index = dgvSinhVien.Rows.Add(
                        sv.MaSV,
                        sv.HoTen,
                        sv.NgaySinh,
                        sv.GioiTinh,
                        sv.Khoa?.TenKhoa ?? "",
                        sv.DiemTB
                    );

                    // LUU ID AN TRONG TAG
                    dgvSinhVien.Rows[index].Tag = sv.Id;
                }

                lblTongSo.Text = "Tổng số sinh viên: " + danhSach.Count;
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
            finally
            {
                dangNapDuLieu = false;
            }
        }

        // CHON DONG DATAGRIDVIEW
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu)
                return;

            if (dgvSinhVien.CurrentRow == null ||
                dgvSinhVien.CurrentRow.Tag == null)
                return;

            DataGridViewRow row = dgvSinhVien.CurrentRow;

            idDangSua = Convert.ToInt32(row.Tag);

            txtMaSV.Text = row.Cells["colMaSV"].Value?.ToString() ?? "";
            txtHoten.Text = row.Cells["colHoTen"].Value?.ToString() ?? "";

            if (row.Cells["colNgaySinh"].Value != null &&
                DateTime.TryParse(row.Cells["colNgaySinh"].Value.ToString(), out DateTime ngaySinh))
            {
                dtpNgaysinh.Value = ngaySinh;
            }

            string gioiTinh =
                row.Cells["colGioiTinh"].Value?.ToString() ?? "";

            rdoNam.Checked = gioiTinh == "Nam";
            rdoNu.Checked = gioiTinh == "Nữ";

            cboKhoa.Text =
                row.Cells["colTenKhoa"].Value?.ToString() ?? "";

            txtDiemTB.Text =
                row.Cells["colDiemTB"].Value?.ToString() ?? "";

            // Cho phep sua Ma SV khi chon dong
            txtMaSV.Enabled = true;
            txtMaSV.ReadOnly = false;
        }

        // THEM SINH VIEN
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoten.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV) ||
                string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(txtDiemTB.Text, out double diem))
            {
                MessageBox.Show("Điểm trung bình không hợp lệ!");
                return;
            }

            if (cboKhoa.SelectedValue is not int khoaId)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                return;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();

                bool trungMa = db.SinhViens.Any(sv => sv.MaSV == maSV);
                if (trungMa)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    txtMaSV.Focus();
                    return;
                }

                var sv = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaysinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoaId,
                    DiemTB = diem
                };

                db.SinhViens.Add(sv);
                db.SaveChanges();

                MessageBox.Show("Thêm sinh viên thành công!");

                LayDanhSachSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sinh viên: " + ex.Message);
            }
        }

        // SUA SINH VIEN
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoten.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV) ||
                string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(txtDiemTB.Text, out double diem))
            {
                MessageBox.Show("Điểm trung bình không hợp lệ!");
                return;
            }

            if (cboKhoa.SelectedValue is not int khoaId)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                return;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();

                var sv = db.SinhViens.Find(idDangSua.Value);

                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                bool trungMa = db.SinhViens.Any(x => x.MaSV == maSV && x.Id != idDangSua.Value);
                if (trungMa)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại ở bản ghi khác!");
                    txtMaSV.Focus();
                    return;
                }

                sv.MaSV = maSV;
                sv.HoTen = hoTen;
                sv.NgaySinh = dtpNgaysinh.Value;
                sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                sv.KhoaId = khoaId;
                sv.DiemTB = diem;

                db.SaveChanges();

                MessageBox.Show("Cập nhật sinh viên thành công!");

                LayDanhSachSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sinh viên: " + ex.Message);
            }
        }

        // XOA SINH VIEN
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                try
                {
                    using var db = new QuanLySinhVienDbContext();

                    var sv = db.SinhViens.Find(idDangSua.Value);

                    if (sv != null)
                    {
                        db.SinhViens.Remove(sv);
                        db.SaveChanges();

                        MessageBox.Show("Xóa sinh viên thành công!");

                        LayDanhSachSinhVien();
                        LamMoiForm();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa sinh viên: " + ex.Message);
                }
            }
        }

        // LAM MOI FORM
        private void LamMoiForm()
        {
            dangNapDuLieu = true;
            try
            {
                txtMaSV.Clear();
                txtHoten.Clear();
                txtDiemTB.Clear();

                dtpNgaysinh.Value = new DateTime(2000, 1, 1);

                rdoNam.Checked = true;

                if (cboKhoa.Items.Count > 0)
                    cboKhoa.SelectedIndex = 0;

                XoaChonDataGridView();

                txtMaSV.Enabled = true;
                txtMaSV.ReadOnly = false;
                txtMaSV.Focus();
            }
            finally
            {
                dangNapDuLieu = false;
            }
        }

        // BO CHON DONG
        private void XoaChonDataGridView()
        {
            dgvSinhVien.ClearSelection();
            dgvSinhVien.CurrentCell = null;
            idDangSua = null;
        }

        // NUT LAM MOI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LayDanhSachSinhVien();
            LamMoiForm();
            lblTrangThai.Text = "Đã làm mới dữ liệu";
        }

        // MO FORM QUAN LY KHOA (F1 / MENU)
        private void FormChinh_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                MoFormQuanLyKhoa();
            }
        }

        private void mnuQuanLyKhoa_Click(object? sender, EventArgs e) => MoFormQuanLyKhoa();

        private void MoFormQuanLyKhoa()
        {
            int? selectedKhoaId = cboKhoa.SelectedValue is int id ? id : null;

            using var frm = new FormQuanlykhoa();
            frm.ShowDialog(this);

            LayDanhSachKhoa();

            if (selectedKhoaId.HasValue && cboKhoa.Items.Count > 0)
                cboKhoa.SelectedValue = selectedKhoaId.Value;

            LayDanhSachSinhVien();
            LamMoiForm();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                MoFormQuanLyKhoa();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void quảnLýKhoaToolStripMenuItem_Click(object? sender, EventArgs e)
            => MoFormQuanLyKhoa();
    }
}