using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.SinhViens
                .Include(sv => sv.Khoa)
                .OrderBy(sv => sv.Id)
                .ToList();
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.SinhViens.Find(id);
        }

        public bool KiemTraTrungMaSV(string maSV, int? loaiTruId = null)
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.SinhViens.Any(sv =>
                sv.MaSV == maSV && (!loaiTruId.HasValue || sv.Id != loaiTruId.Value));
        }

        public void Them(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbcontext();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void Sua(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbcontext();
            db.SinhViens.Update(sv);
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbcontext();
            var sv = db.SinhViens.Find(id);
            if (sv != null)
            {
                db.SinhViens.Remove(sv);
                db.SaveChanges();
            }
        }

        public List<SinhVien> TraCuu(string? tuKhoa, int? khoaId, double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbcontext();

            var query = db.SinhViens
                .Include(sv => sv.Khoa)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim().ToLower();
                query = query.Where(sv =>
                    sv.MaSV.ToLower().Contains(key) ||
                    sv.HoTen.ToLower().Contains(key));
            }

            if (khoaId.HasValue)
            {
                query = query.Where(sv => sv.KhoaId == khoaId.Value);
            }

            return query
                .OrderBy(sv => sv.Id)
                .AsEnumerable()
                .Where(sv => !sv.DiemTB.HasValue
                    ? baoGomChuaCoDiem
                    : (sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen))
                .ToList();
        }
    }
}