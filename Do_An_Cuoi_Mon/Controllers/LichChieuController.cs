using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class LichChieuController : Controller
    {
        private readonly CinemaDbContext _context;

        public LichChieuController(CinemaDbContext context)
        {
            _context = context;
        }

       
        public async Task<IActionResult> Index(DateTime? date)
        {
            var ngayChon = date.HasValue ? date.Value.Date : DateTime.Today;

            
            var danhSachNgay = new List<DateTime>();
            for (int i = 0; i < 7; i++)
            {
                danhSachNgay.Add(DateTime.Today.AddDays(i));
            }
            ViewBag.DanhSachNgay = danhSachNgay;
            ViewBag.NgayChon = ngayChon;

           
            var dataLichChieu = await _context.LichChieu
                .Include(l => l.Phim) // Kèm thông tin phim
                .Where(l => l.NgayChieu.Date == ngayChon)
                .OrderBy(l => l.GioChieu)
                .ToListAsync();

            var listPhim = dataLichChieu
                .GroupBy(l => l.Phim)
                .Select(g =>
                {
                    var phim = g.Key;
                    phim.LichChieus = g.ToList(); // Gán list lịch chiếu vào đây
                    return phim;
                })
                .ToList();

            
            return View(listPhim);
        }
 
    }
}
