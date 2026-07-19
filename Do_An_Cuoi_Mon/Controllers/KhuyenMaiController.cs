using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class KhuyenMaiController : Controller
    {
        private readonly CinemaDbContext _context;

        public KhuyenMaiController(CinemaDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách Khuyến Mãi
        
        public async Task<IActionResult> Index()
        {
            // Lấy dữ liệu từ bảng KhuyenMai riêng biệt
            var listKhuyenMai = await _context.KhuyenMai
                .OrderByDescending(k => k.NgayDang)
                .ToListAsync();

            ViewData["Title"] = "Khuyến mãi & Ưu đãi";
            return View(listKhuyenMai);
        }

        // 2. Chi tiết Khuyến Mãi
        
        public async Task<IActionResult> Details(int id)
        {
            var km = await _context.KhuyenMai.FirstOrDefaultAsync(k => k.Id == id);

            if (km == null) return NotFound();

            // Lấy 3 khuyến mãi KHÁC để làm sidebar
            ViewBag.KhuyenMaiLienQuan = await _context.KhuyenMai
                .Where(k => k.Id != id)
                .OrderByDescending(k => k.NgayDang)
                .Take(3)
                .ToListAsync();

            return View(km);
        }
    }
}
