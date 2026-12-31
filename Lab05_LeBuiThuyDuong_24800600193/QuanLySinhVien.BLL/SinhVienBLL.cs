using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;
using System.Collections.Generic;

namespace QuanLySinhVien.BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL _dal = new SinhVienDAL();

        public List<SinhVien> LayDanhSach() => _dal.LayDanhSach();

        public List<SinhVien> TraCuu(string? tuKhoa, int? khoaId, double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            if (diemTu > diemDen)
                (diemTu, diemDen) = (diemDen, diemTu);

            return _dal.TraCuu(tuKhoa, khoaId, diemTu, diemDen, baoGomChuaCoDiem);
        }

        public (bool ok, string message) Them(SinhVien sv)
        {
            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();

            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen))
                return (false, "Vui lòng nhập đầy đủ thông tin!");

            if (_dal.KiemTraTrungMaSV(sv.MaSV))
                return (false, "Mã sinh viên đã tồn tại!");

            _dal.Them(sv);
            return (true, "Thêm sinh viên thành công!");
        }

        public (bool ok, string message) Sua(SinhVien sv)
        {
            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();

            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen))
                return (false, "Vui lòng nhập đầy đủ thông tin!");

            if (_dal.KiemTraTrungMaSV(sv.MaSV, sv.Id))
                return (false, "Mã sinh viên đã tồn tại ở bản ghi khác!");

            _dal.Sua(sv);
            return (true, "Cập nhật sinh viên thành công!");
        }

        public (bool ok, string message) Xoa(int id)
        {
            if (_dal.LayTheoId(id) == null)
                return (false, "Không tìm thấy sinh viên!");

            _dal.Xoa(id);
            return (true, "Xóa sinh viên thành công!");
        }
    }
}