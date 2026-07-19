using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class PhimController : Controller
    {
        private readonly CinemaDbContext _context;
        public PhimController(CinemaDbContext context) { _context = context; }

        // Trang chi tiết phim
        public async Task<IActionResult> Details(int id)
        {
            var phim = await _context.Phim.FindAsync(id);
            if (phim == null) return NotFound();

            DateTime hienTai = DateTime.Now;

            var lichChieu = await _context.LichChieu
                .Include(l => l.PhongChieu)
                .Where(l => l.PhimId == id
                    && (
                        // Ngày chiếu lớn hơn hôm nay
                        l.NgayChieu > hienTai.Date
                        // Hoặc cùng ngày nhưng giờ chiếu >= hiện tại
                        || (l.NgayChieu == hienTai.Date && l.GioChieu >= hienTai.TimeOfDay)
                    )
                )
                .OrderBy(l => l.NgayChieu)
                .ThenBy(l => l.GioChieu)
                .ToListAsync();

            ViewBag.LichChieu = lichChieu;
            return View(phim);
        }
    }
}
