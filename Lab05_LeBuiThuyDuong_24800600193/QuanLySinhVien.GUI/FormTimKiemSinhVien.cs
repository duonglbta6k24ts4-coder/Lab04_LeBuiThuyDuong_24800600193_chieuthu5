using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class FormTimKiemSinhVien : Form
    {
        private readonly SinhVienBLL _svBLL = new SinhVienBLL();
        private readonly KhoaBLL _khoaBLL = new KhoaBLL();
        private bool dangKhoiTao = false;

        public FormTimKiemSinhVien()
        {
            InitializeComponent();
        }

        private void FormTimKiemSinhVien_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            try
            {
                CauHinhGrid();
                CauHinhBoLoc();
                TaiDanhSachKhoa();
                ThucHienTraCuu();
            }
            finally
            {
                dangKhoiTao = false;
            }
        }

        private void CauHinhGrid()
        {
            dgvKetQua.AutoGenerateColumns = false;
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.RowHeadersVisible = false;

            dgvKetQua.Columns.Clear();
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", FillWeight = 55 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaSV", HeaderText = "Mã SV", DataPropertyName = "MaSV", FillWeight = 110 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHoTen", HeaderText = "Họ tên", DataPropertyName = "HoTen", FillWeight = 150 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNgaySinh",
                HeaderText = "Ngày sinh",
                DataPropertyName = "NgaySinh",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "d/M/yyyy" }
            });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGioiTinh", HeaderText = "Giới tính", DataPropertyName = "GioiTinh", FillWeight = 80 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemTB",
                HeaderText = "Điểm TB",
                DataPropertyName = "DiemTBText",
                FillWeight = 80
            });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKhoa", HeaderText = "Khoa", DataPropertyName = "TenKhoa", FillWeight = 140 });
        }

        private void CauHinhBoLoc()
        {
            nudDiemTu.DecimalPlaces = 1;
            nudDiemTu.Increment = 0.5M;
            nudDiemTu.Minimum = 0.0M;
            nudDiemTu.Maximum = 10.0M;
            nudDiemTu.Value = 0.0M;

            nudDiemDen.DecimalPlaces = 1;
            nudDiemDen.Increment = 0.5M;
            nudDiemDen.Minimum = 0.0M;
            nudDiemDen.Maximum = 10.0M;
            nudDiemDen.Value = 10.0M;

            chkBaoGomChuaCoDiem.Checked = true;
        }

        private void TaiDanhSachKhoa()
        {
            try
            {
                var items = new List<KhoaItem>
                {
                    new KhoaItem { Id = null, TenKhoa = "-- Tất cả Khoa --" }
                };

                var dsKhoa = _khoaBLL.LayDanhSach()
                    .Select(k => new KhoaItem { Id = k.Id, TenKhoa = k.TenKhoa })
                    .ToList();

                items.AddRange(dsKhoa);

                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = nameof(KhoaItem.TenKhoa);
                cboKhoa.ValueMember = nameof(KhoaItem.Id);
                cboKhoa.DataSource = items;
                cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khoa: " + ex.Message);
            }
        }

        private void ThucHienTraCuu()
        {
            try
            {
                string tuKhoa = txtTuKhoa.Text.Trim();
                int? khoaId = (cboKhoa.SelectedItem as KhoaItem)?.Id;

                double diemTu = (double)nudDiemTu.Value;
                double diemDen = (double)nudDiemDen.Value;

                if (diemTu > diemDen)
                {
                    (diemTu, diemDen) = (diemDen, diemTu);
                }

                bool baoGomChuaCoDiem = chkBaoGomChuaCoDiem.Checked;

                var danhSach = _svBLL.TraCuu(tuKhoa, khoaId, diemTu, diemDen, baoGomChuaCoDiem)
                    .Select(sv => new KetQuaRow
                    {
                        Id = sv.Id,
                        MaSV = sv.MaSV,
                        HoTen = sv.HoTen,
                        NgaySinh = sv.NgaySinh,
                        GioiTinh = sv.GioiTinh,
                        DiemTBText = sv.DiemTB.HasValue
                            ? sv.DiemTB.Value.ToString("0.#", CultureInfo.InvariantCulture)
                            : "",
                        TenKhoa = sv.Khoa?.TenKhoa ?? ""
                    })
                    .ToList();

                dgvKetQua.DataSource = danhSach;
                lblKetQua.Text = $"Tìm thấy: {danhSach.Count} sinh viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu sinh viên: " + ex.Message);
            }
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) ThucHienTraCuu();
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) ThucHienTraCuu();
        }

        private void nudDiem_ValueChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) ThucHienTraCuu();
        }

        private void chkBaoGomChuaCoDiem_CheckedChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) ThucHienTraCuu();
        }

        private void btnXoaBoLoc_Click(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            try
            {
                txtTuKhoa.Clear();
                if (cboKhoa.Items.Count > 0)
                    cboKhoa.SelectedIndex = 0;

                CauHinhBoLoc();
            }
            finally
            {
                dangKhoiTao = false;
            }

            ThucHienTraCuu();
            txtTuKhoa.Focus();
        }

        private sealed class KhoaItem
        {
            public int? Id { get; set; }
            public string TenKhoa { get; set; } = "";
        }

        private sealed class KetQuaRow
        {
            public int Id { get; set; }
            public string MaSV { get; set; } = "";
            public string HoTen { get; set; } = "";
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; } = "";
            public string DiemTBText { get; set; } = "";
            public string TenKhoa { get; set; } = "";
        }
    }
}