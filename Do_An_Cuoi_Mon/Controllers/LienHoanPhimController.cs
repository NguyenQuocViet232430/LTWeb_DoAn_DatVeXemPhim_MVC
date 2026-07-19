using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class LienHoanPhimController : Controller
    {
        private readonly CinemaDbContext _context;

        public LienHoanPhimController(CinemaDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                
                var listPhim = await _context.Phim
                    .Where(p => p.TrangThai == true)
                    .OrderByDescending(p => p.NgayKhoiChieu)
                    .Take(8)
                    .ToListAsync();

                
                ViewBag.ListTinTuc = await _context.TinTuc
                    .OrderByDescending(t => t.NgayDang)
                    .Take(3)
                    .ToListAsync();

                return View(listPhim);
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Lỗi: {ex.Message}");
                return View(new List<Phim>());
            }
        }
    }
}
