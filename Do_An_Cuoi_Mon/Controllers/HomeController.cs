using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class HomeController : Controller
    {
        private readonly CinemaDbContext _context;

        public HomeController(CinemaDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            // 1. PHIM ĐANG CHIẾU (Lấy 8 phim mới nhất đang hoạt động)
            ViewBag.PhimDangChieu = await _context.Phim
                .Where(p => p.TrangThai == true)
                .OrderByDescending(p => p.NgayKhoiChieu)
                .Take(8)
                .ToListAsync();

            
            ViewBag.LienHoanPhim = await _context.Phim
                .Where(p => p.TrangThai == true)
                .OrderBy(p => p.Id)
                .Take(4)
                .ToListAsync();

            // 3. PHIM SẮP CHIẾU (Trạng thái false)
            ViewBag.PhimSapChieu = await _context.Phim
                .Where(p => p.TrangThai == false)
                .OrderBy(p => p.NgayKhoiChieu)
                .Take(4)
                .ToListAsync();

            // 4. KHUYẾN MÃI (Lấy 3 khuyến mãi mới nhất cho Sidebar)
            ViewBag.KhuyenMai = await _context.KhuyenMai
                .OrderByDescending(k => k.NgayDang)
                .Take(3)
                .ToListAsync();

            // 5. SỰ KIỆN / TIN TỨC (Lấy 3 tin tức mới nhất cho Sidebar)
            ViewBag.TinTuc = await _context.TinTuc
                .OrderByDescending(t => t.NgayDang)
                .Take(3)
                .ToListAsync();

            return View();
        }

        // Action trang danh sách Tin Tức
        public async Task<IActionResult> TinTuc()
        {
            // Lấy toàn bộ từ bảng TinTuc (không cần lọc LoaiTin nữa)
            var tinTuc = await _context.TinTuc
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();
            return View(tinTuc);
        }

        // Action trang danh sách Khuyến Mãi
        public async Task<IActionResult> KhuyenMai()
        {
            // Lấy toàn bộ từ bảng KhuyenMai
            var khuyenMai = await _context.KhuyenMai
                .OrderByDescending(k => k.NgayDang)
                .ToListAsync();

            
            return View("~/Views/KhuyenMai/Index.cshtml", khuyenMai);
        }

        // Action Liên Hoan Phim
        public async Task<IActionResult> LienHoanPhim()
        {
            try
            {
                // Giả sử lấy các phim đang chiếu làm phim liên hoan (hoặc bạn có logic khác)
                var listPhim = await _context.Phim
                    .Where(p => p.TrangThai == true)
                    .OrderByDescending(p => p.NgayKhoiChieu)
                    .Take(8)
                    .ToListAsync();

                return View(listPhim);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                // Trả về list rỗng để không bị lỗi View
                return View(new List<Phim>());
            }
        }

        // --- CÁC TRANG TĨNH ---
        public IActionResult GioiThieu() => View();
        public IActionResult LienHe() => View();
        public IActionResult GiaVe() => View();
        public IActionResult HoiDap() => View();
        public IActionResult ChinhSach() => View();
    }
}
