using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;
using System;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class FormChinh : Form
    {
        private readonly KhoaBLL _khoaBLL = new KhoaBLL();
        private readonly SinhVienBLL _svBLL = new SinhVienBLL();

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
                var danhSachKhoa = _khoaBLL.LayDanhSach();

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
            using var formThemKhoa = new FormThemKhoa();

            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string tenKhoa = formThemKhoa.TenKhoaMoi?.Trim() ?? "";
                    var kq = _khoaBLL.ThemKhoa(tenKhoa);

                    MessageBox.Show(kq.message);
                    if (kq.ok)
                        LayDanhSachKhoa();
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
                var danhSach = _svBLL.LayDanhSach();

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

            string gioiTinh = row.Cells["colGioiTinh"].Value?.ToString() ?? "";
            rdoNam.Checked = gioiTinh == "Nam";
            rdoNu.Checked = gioiTinh == "Nữ";

            cboKhoa.Text = row.Cells["colTenKhoa"].Value?.ToString() ?? "";
            txtDiemTB.Text = row.Cells["colDiemTB"].Value?.ToString() ?? "";

            // Cho phep sua Ma SV khi chon dong
            txtMaSV.Enabled = true;
            txtMaSV.ReadOnly = false;
        }

        // THEM SINH VIEN
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoten.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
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
                var sv = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaysinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoaId,
                    DiemTB = diem
                };

                var kq = _svBLL.Them(sv);
                MessageBox.Show(kq.message);

                if (kq.ok)
                {
                    LayDanhSachSinhVien();
                    LamMoiForm();
                }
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

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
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
                var sv = new SinhVien
                {
                    Id = idDangSua.Value,
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaysinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoaId,
                    DiemTB = diem
                };

                var kq = _svBLL.Sua(sv);
                MessageBox.Show(kq.message);

                if (kq.ok)
                {
                    LayDanhSachSinhVien();
                    LamMoiForm();
                }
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

            DialogResult kqXacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kqXacNhan == DialogResult.Yes)
            {
                try
                {
                    var kq = _svBLL.Xoa(idDangSua.Value);
                    MessageBox.Show(kq.message);

                    if (kq.ok)
                    {
                        LayDanhSachSinhVien();
                        LamMoiForm();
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

        // MO FORM TIM KIEM SINH VIEN (CTRL+F / BUTTON / MENU)
        private void btnTimKiem_Click(object? sender, EventArgs e) => MoFormTimKiemSinhVien();
        private void mnuTimKiem_Click(object? sender, EventArgs e) => MoFormTimKiemSinhVien();
        private void tìmKiếmSinhViênToolStripMenuItem_Click(object? sender, EventArgs e)
            => MoFormTimKiemSinhVien();

        private void MoFormTimKiemSinhVien()
        {
            try
            {
                int? selectedKhoaId = cboKhoa.SelectedValue is int id ? id : null;

                using var frm = new FormTimKiemSinhVien();
                frm.ShowDialog(this);

                LayDanhSachKhoa();

                if (selectedKhoaId.HasValue && cboKhoa.Items.Count > 0)
                    cboKhoa.SelectedValue = selectedKhoaId.Value;

                LayDanhSachSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được form tìm kiếm sinh viên:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (keyData == (Keys.Control | Keys.F))
            {
                MoFormTimKiemSinhVien();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void quảnLýKhoaToolStripMenuItem_Click(object? sender, EventArgs e)
            => MoFormQuanLyKhoa();
    }
}