using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Cuoi_Mon.Controllers
{
    [Route("AdminPhim")]
    public class AdminPhimController : Controller
    {
        private readonly CinemaDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminPhimController(CinemaDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ================== CHECK ADMIN ==================
        private bool IsAdmin()
        {
            return HttpContext.Session.GetInt32("LoaiTaiKhoan") == 2;
        }

        private IActionResult AccessDenied()
        {
            return RedirectToAction("Index", "Home");
        }

        // ================== INDEX ==================
        [HttpGet]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            if (!IsAdmin()) return AccessDenied();

            try
            {
                var dsPhim = _context.Phim
                    .OrderByDescending(p => p.Id)
                    .Select(p => new Phim
                    {
                        Id = p.Id,
                        TenPhim = p.TenPhim,
                        TheLoai = p.TheLoai ?? "Chưa cập nhật",
                        NgayKhoiChieu = p.NgayKhoiChieu,
                        TrangThai = p.TrangThai ?? false,
                        HinhAnh = string.IsNullOrEmpty(p.HinhAnh) ? "default.png" : p.HinhAnh
                    })
                    .ToList();

                return View(dsPhim);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi tải danh sách phim: " + ex.Message;
                return View(new List<Phim>());
            }
        }

        // ================== CREATE ==================
        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            if (!IsAdmin()) return AccessDenied();
            return View();
        }

        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Phim phim, IFormFile? imageFile)
        {
            if (!IsAdmin()) return AccessDenied();

            try
            {
                // ⭐ Loại bỏ validation cho các trường không cần thiết
                ModelState.Remove("Id");
                ModelState.Remove("HinhAnh");
                ModelState.Remove("HinhAnhBanner");
                ModelState.Remove("LichChieus");

                // Debug ModelState
                if (!ModelState.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            errors.Add($"{state.Key}: {error.ErrorMessage}");
                            Console.WriteLine($"❌ Lỗi [{state.Key}]: {error.ErrorMessage}");
                        }
                    }

                    TempData["Error"] = "Dữ liệu không hợp lệ: " + string.Join(", ", errors);
                    return View(phim);
                }

                // Gán giá trị mặc định
                phim.MoTa = string.IsNullOrWhiteSpace(phim.MoTa) ? "Đang cập nhật mô tả" : phim.MoTa;
                phim.DaoDien = string.IsNullOrWhiteSpace(phim.DaoDien) ? "Đang cập nhật" : phim.DaoDien;
                phim.DienVien = string.IsNullOrWhiteSpace(phim.DienVien) ? "Đang cập nhật" : phim.DienVien;
                phim.TheLoai = string.IsNullOrWhiteSpace(phim.TheLoai) ? "Phim hay" : phim.TheLoai;
                phim.QuocGia = string.IsNullOrWhiteSpace(phim.QuocGia) ? "Việt Nam" : phim.QuocGia;
                phim.GioiHanDoTuoi = string.IsNullOrWhiteSpace(phim.GioiHanDoTuoi) ? "P" : phim.GioiHanDoTuoi;
                phim.LoaiPhim = string.IsNullOrWhiteSpace(phim.LoaiPhim) ? "2D" : phim.LoaiPhim;
                phim.TrailerURL = string.IsNullOrWhiteSpace(phim.TrailerURL) ? "#" : phim.TrailerURL;
                phim.ThoiLuong = phim.ThoiLuong ?? 90;
                phim.NgayKhoiChieu = phim.NgayKhoiChieu ?? DateTime.Now;
                phim.TrangThai = phim.TrangThai ?? true;
                phim.HinhAnhBanner = "banner-default.jpg";

                // Upload ảnh
                if (imageFile != null && imageFile.Length > 0)
                {
                    var img = UploadImage(imageFile);
                    phim.HinhAnh = string.IsNullOrEmpty(img) ? "default.png" : img;
                }
                else
                {
                    phim.HinhAnh = "default.png";
                }

                // Lưu vào DB
                _context.Phim.Add(phim);
                _context.SaveChanges();

                TempData["Success"] = "🎉 Thêm phim thành công!";
                return RedirectToAction("Index", "AdminPhim");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ LỖI THÊM PHIM: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception: " + ex.InnerException.Message);
                }

                TempData["Error"] = "Lỗi thêm phim: " + ex.Message;
                return View(phim);
            }
        }

        // ================== EDIT ==================
        [HttpGet]
        [Route("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return AccessDenied();

            var phim = _context.Phim.Find(id);
            if (phim == null) return NotFound();

            return View(phim);
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Phim model, IFormFile? imageFile)
        {
            if (!IsAdmin()) return AccessDenied();

            ModelState.Remove("HinhAnh");
            ModelState.Remove("LichChieus");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = "Dữ liệu không hợp lệ: " + string.Join(", ", errors);
                return View(model);
            }

            var phim = _context.Phim.Find(model.Id);
            if (phim == null) return NotFound();

            phim.TenPhim = model.TenPhim.Trim();
            phim.MoTa = model.MoTa;
            phim.DaoDien = model.DaoDien;
            phim.DienVien = model.DienVien;
            phim.TheLoai = model.TheLoai;
            phim.ThoiLuong = model.ThoiLuong;
            phim.NgayKhoiChieu = model.NgayKhoiChieu;
            phim.QuocGia = model.QuocGia;
            phim.TrailerURL = model.TrailerURL;
            phim.GioiHanDoTuoi = model.GioiHanDoTuoi;
            phim.LoaiPhim = model.LoaiPhim;
            phim.TrangThai = model.TrangThai ?? false;
            phim.HinhAnhBanner ??= "banner-default.jpg";

            if (imageFile != null && imageFile.Length > 0)
            {
                var img = UploadImage(imageFile);
                if (!string.IsNullOrEmpty(img))
                    phim.HinhAnh = img;
            }

            _context.SaveChanges();

            TempData["Success"] = "✅ Cập nhật phim thành công";
            return RedirectToAction("Index", "AdminPhim");
        }

        // ================== DELETE ==================
        [HttpGet]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) return AccessDenied();
            var phim = _context.Phim.Find(id);
            if (phim == null) return NotFound();
            return View(phim);
        }

        

        [HttpPost]
        [Route("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return AccessDenied();

            try
            {
                var phim = _context.Phim
                    .Include(p => p.LichChieus)
                    .FirstOrDefault(p => p.Id == id);

                if (phim == null)
                    return NotFound();

                // KIỂM TRA PHIM ĐÃ CÓ LỊCH SỬ ĐẶT VÉ CHƯA
                bool daCoLichSuDatVe = _context.DatVe
                    .Any(v => v.LichChieu.PhimId == id);

                if (daCoLichSuDatVe)
                {
                    // KHÔNG ĐƯỢC XÓA → CHỈ ẨN
                    phim.TrangThai = false;
                    _context.SaveChanges();

                    TempData["Error"] =
                        "❌ Phim đã có lịch sử đặt vé, chỉ có thể ẩn phim (không được xóa)";
                }
                else
                {
                    // CHƯA CÓ LỊCH SỬ → ĐƯỢC XÓA CỨNG
                    _context.Phim.Remove(phim);
                    _context.SaveChanges();

                    TempData["Success"] =
                        "🗑️ Xóa phim thành công (chưa từng được đặt vé)";
                }

                return RedirectToAction("Index", "AdminPhim");
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Không thể xóa phim do ràng buộc dữ liệu";
                return RedirectToAction("Index", "AdminPhim");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi xóa phim: " + ex.Message;
                return RedirectToAction("Index", "AdminPhim");
            }
        }

        // ================== TOGGLE TRẠNG THÁI ==================
        [HttpGet]
        [Route("ToggleTrangThai/{id}")]
        public IActionResult ToggleTrangThai(int id)
        {
            if (!IsAdmin()) return AccessDenied();
            try
            {
                var phim = _context.Phim.Find(id);
                if (phim == null) return NotFound();

                phim.TrangThai = !(phim.TrangThai ?? false);
                _context.SaveChanges();
                return RedirectToAction("Index", "AdminPhim");
            }
            catch
            {
                TempData["Error"] = "Không thể đổi trạng thái";
                return RedirectToAction("Index", "AdminPhim");
            }
        }

        // ================== UPLOAD IMAGE ==================
        private string? UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            try
            {
                var ext = Path.GetExtension(file.FileName).ToLower();
                var allowExt = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                if (!allowExt.Contains(ext)) return null;

                var fileName = Guid.NewGuid().ToString() + ext;
                var imagesPath = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(imagesPath))
                    Directory.CreateDirectory(imagesPath);

                var filePath = Path.Combine(imagesPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi upload ảnh: " + ex.Message);
                return null;
            }
        }
    }
}