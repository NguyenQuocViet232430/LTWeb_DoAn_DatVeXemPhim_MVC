using Microsoft.EntityFrameworkCore;
using Do_An_Cuoi_Mon.Models;

namespace Do_An_Cuoi_Mon.Models
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }

        public DbSet<Phim> Phim { get; set; }
        public DbSet<TinTuc> TinTuc { get; set; }
        public DbSet<LichChieu> LichChieu { get; set; }
        public DbSet<PhongChieu> PhongChieu { get; set; }
        public DbSet<Ghe> Ghe { get; set; }
        public DbSet<NguoiDung> NguoiDung { get; set; }

        public DbSet<DatVe> DatVe { get; set; }
        public DbSet<DatVeChiTiet> DatVeChiTiet { get; set; }
        public DbSet<KhuyenMai> KhuyenMai { get; set; }

        public DbSet<QuaTang> QuaTang { get; set; }
        public DbSet<LichSuDiemThuong> LichSuDiemThuong { get; set; }
        public DbSet<QuenMatKhauOTP> QuenMatKhauOTP { get; set; }

    }
}
