using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySinhVien.DAL
{
    public class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.Khoas.AsNoTracking().OrderBy(k => k.TenKhoa).ToList();
        }

        public Khoa? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.Khoas.AsNoTracking().FirstOrDefault(k => k.Id == id);
        }

        public bool KiemTraTonTai(string tenKhoa, int? loaiTruId = null)
        {
            using var db = new QuanLySinhVienDbcontext();
            string key = tenKhoa.Trim().ToLower();
            return db.Khoas.Any(k =>
                k.TenKhoa.ToLower() == key && (!loaiTruId.HasValue || k.Id != loaiTruId.Value));
        }

        public bool CoSinhVien(int khoaId)
        {
            using var db = new QuanLySinhVienDbcontext();
            return db.SinhViens.Any(sv => sv.KhoaId == khoaId);
        }

        public void Them(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbcontext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void Sua(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbcontext();
            db.Khoas.Update(khoa);
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbcontext();
            var khoa = db.Khoas.Find(id);
            if (khoa != null)
            {
                db.Khoas.Remove(khoa);
                db.SaveChanges();
            }
        }
    }
}