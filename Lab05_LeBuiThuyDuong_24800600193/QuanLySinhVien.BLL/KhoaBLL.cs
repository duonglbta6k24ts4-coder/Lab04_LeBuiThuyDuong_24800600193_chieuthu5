using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;
using System.Collections.Generic;

namespace QuanLySinhVien.BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL _dal = new KhoaDAL();

        public List<Khoa> LayDanhSach() => _dal.LayDanhSach();

        public Khoa? LayTheoId(int id) => _dal.LayTheoId(id);

        public (bool ok, string message) ThemKhoa(string tenKhoa, int? namThanhLap = null, int? tongSoGiangVien = null)
        {
            string ten = (tenKhoa ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng nhập Tên Khoa!");

            if (_dal.KiemTraTonTai(ten))
                return (false, $"Khoa \"{ten}\" đã tồn tại!");

            _dal.Them(new Khoa
            {
                TenKhoa = ten,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
            return (true, "Thêm Khoa thành công!");
        }

        public (bool ok, string message) SuaKhoa(int id, string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            string ten = (tenKhoa ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng nhập Tên Khoa!");

            if (_dal.KiemTraTonTai(ten, id))
                return (false, $"Khoa \"{ten}\" đã tồn tại!");

            var hienTai = _dal.LayTheoId(id);
            if (hienTai == null)
                return (false, "Không tìm thấy Khoa!");

            _dal.Sua(new Khoa
            {
                Id = id,
                TenKhoa = ten,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
            return (true, "Cập nhật Khoa thành công!");
        }

        public (bool ok, string message) XoaKhoa(int id)
        {
            if (_dal.LayTheoId(id) == null)
                return (false, "Không tìm thấy Khoa!");

            if (_dal.CoSinhVien(id))
                return (false, "Không thể xóa Khoa vì vẫn còn sinh viên thuộc Khoa này.");

            _dal.Xoa(id);
            return (true, "Xóa Khoa thành công!");
        }
    }
}