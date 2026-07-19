using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class TinTucController : Controller
    {
        private readonly CinemaDbContext _context;

        public TinTucController(CinemaDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách Tin Tức
      
        public async Task<IActionResult> Index()
        {
            // Vì đã tách bảng nên không cần Where(LoaiTin == 1) nữa
            var listTinTuc = await _context.TinTuc
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();

            ViewData["Title"] = "Tin tức điện ảnh";
            return View(listTinTuc);
        }

        // 2. Chi tiết Tin Tức
        
        public async Task<IActionResult> Details(int id)
        {
            var tin = await _context.TinTuc.FirstOrDefaultAsync(t => t.Id == id);

            if (tin == null) return NotFound();

            // Lấy 3 tin tức KHÁC để làm phần "Tin liên quan" bên sidebar
            ViewBag.TinLienQuan = await _context.TinTuc
                .Where(t => t.Id != id) // Loại trừ tin đang xem
                .OrderByDescending(t => t.NgayDang)
                .Take(3)
                .ToListAsync();

            return View(tin);
        }

    }
}