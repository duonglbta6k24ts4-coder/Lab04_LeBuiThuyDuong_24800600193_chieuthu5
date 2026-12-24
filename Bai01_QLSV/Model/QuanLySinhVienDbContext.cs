using Bai01_QLSV.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bai01_QLSV.Model
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens { get; set; } = null!;

        public DbSet<Khoa> Khoas { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // LocalDB đi kèm sẵn khi cài Visual Studio, không cần cài SQL Server riêng.
            // Database "QuanLySinhVienDb" tự động được tạo khi chạy Update-Database.
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Lab04_QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}