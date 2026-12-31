using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class QuanLySinhVienDbcontext : DbContext
    {
        public QuanLySinhVienDbcontext()
        {
        }

        public QuanLySinhVienDbcontext(DbContextOptions<QuanLySinhVienDbcontext> options)
            : base(options)
        {
        }

        public DbSet<Khoa> Khoas => Set<Khoa>();
        public DbSet<SinhVien> SinhViens => Set<SinhVien>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=Lab05_QLSV_3lop;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Khoa>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TenKhoa).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<SinhVien>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MaSV).IsRequired().HasMaxLength(50);
                entity.Property(e => e.HoTen).IsRequired().HasMaxLength(150);
                entity.Property(e => e.GioiTinh).HasMaxLength(20);

                entity.HasOne(e => e.Khoa)
                    .WithMany(k => k.SinhViens)
                    .HasForeignKey(e => e.KhoaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}