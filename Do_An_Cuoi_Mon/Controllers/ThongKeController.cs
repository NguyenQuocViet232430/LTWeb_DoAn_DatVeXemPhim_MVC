using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly CinemaDbContext _context;

        public ThongKeController(CinemaDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            DateTime tuNgay = from?.Date ?? DateTime.Today.AddDays(-100);
            DateTime denNgay = to?.Date.AddDays(1).AddTicks(-1)
                              ?? DateTime.Today.AddDays(1).AddTicks(-1);

            // Vé đã thanh toán
            var veDaBan = _context.DatVe
                .AsNoTracking()
                .Include(v => v.LichChieu)
                    .ThenInclude(l => l.Phim)
                .Where(v =>
                    v.TrangThai == 1 &&
                    v.NgayDat >= tuNgay &&
                    v.NgayDat <= denNgay
                );

            // 🔹 Tổng vé = tổng ghế
            var tongVe = await _context.DatVeChiTiet
                .AsNoTracking()
                .Include(ct => ct.DatVe)
                .Where(ct =>
                    ct.DatVe.TrangThai == 1 &&
                    ct.DatVe.NgayDat >= tuNgay &&
                    ct.DatVe.NgayDat <= denNgay
                )
                .CountAsync();

            var model = new ThongKeVM
            {
                TongVe = tongVe,

                TongDoanhThu = await veDaBan
                    .SumAsync(v => (decimal?)v.TongTien) ?? 0,

                // 🔹 Doanh thu theo ngày
                DoanhThuTheoNgay = await veDaBan
                    .GroupBy(v => v.NgayDat.Date)
                    .Select(g => new DoanhThuNgay
                    {
                        Ngay = g.Key,
                        DoanhThu = g.Sum(x => x.TongTien)
                    })
                    .OrderBy(x => x.Ngay)
                    .ToListAsync(),

                // 🔹 Top phim theo số ghế bán
                TopPhim = await _context.DatVeChiTiet
                    .AsNoTracking()
                    .Include(ct => ct.DatVe)
                        .ThenInclude(v => v.LichChieu)
                            .ThenInclude(l => l.Phim)
                    .Where(ct =>
                        ct.DatVe.TrangThai == 1 &&
                        ct.DatVe.NgayDat >= tuNgay &&
                        ct.DatVe.NgayDat <= denNgay
                    )
                    .GroupBy(ct => ct.DatVe.LichChieu.Phim.TenPhim)
                    .Select(g => new TopPhimVM
                    {
                        TenPhim = g.Key,
                        SoVe = g.Count(),
                        DoanhThu = g.Sum(x => x.GiaVe)
                    })
                    .OrderByDescending(x => x.SoVe)
                    .Take(5)
                    .ToListAsync()
            };

            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;

            return View(model);
        }




    }
}
