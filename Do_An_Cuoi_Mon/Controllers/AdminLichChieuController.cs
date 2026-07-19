

using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class AdminLichChieuController : Controller
    {
        private readonly CinemaDbContext _context;

        public AdminLichChieuController(CinemaDbContext context)
        {
            _context = context;
        }

        // ================= DANH SÁCH =================
        public async Task<IActionResult> Index(DateTime? date)
        {
            DateTime ngayChon = date ?? DateTime.Today;
            ViewBag.NgayChon = ngayChon;

            var lichChieu = await _context.LichChieu
                .Include(l => l.Phim)
                .Include(l => l.PhongChieu)
                .Where(l => l.NgayChieu == ngayChon)
                .OrderBy(l => l.GioChieu)
                .ToListAsync();

            return View(lichChieu);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewBag.Phim = _context.Phim.ToList();
            ViewBag.Phong = _context.PhongChieu.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LichChieu model)
        {
            DateTime startNew = model.NgayChieu.Date + model.GioChieu;

            if (startNew <= DateTime.Now)
                ModelState.AddModelError("", "❌ Không thể thêm lịch chiếu trong quá khứ!");

            if (!ModelState.IsValid)
            {
                ViewBag.Phim = _context.Phim.ToList();
                ViewBag.Phong = _context.PhongChieu.ToList();
                return View(model);
            }

            int thoiLuongPhim = await _context.Phim
                .Where(p => p.Id == model.PhimId)
                .Select(p => p.ThoiLuong)
                .FirstOrDefaultAsync() ?? 0;

            DateTime endNew = startNew.AddMinutes(thoiLuongPhim + 30);

            var lichCungPhong = await _context.LichChieu
                .Include(l => l.Phim)
                .Where(l =>
                    l.PhongId == model.PhongId &&
                    l.NgayChieu == model.NgayChieu
                )
                .ToListAsync();

            foreach (var l in lichCungPhong)
            {
                DateTime startOld = l.NgayChieu.Date + l.GioChieu;
                DateTime endOld = startOld.AddMinutes((l.Phim?.ThoiLuong ?? 0) + 30);

                if (startNew < endOld && endNew > startOld)
                {
                    ModelState.AddModelError("", "❌ Phòng chiếu đã có suất chiếu trùng thời gian!");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Phim = _context.Phim.ToList();
                ViewBag.Phong = _context.PhongChieu.ToList();
                return View(model);
            }

            _context.LichChieu.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Thêm lịch chiếu thành công!";
            return RedirectToAction("Index");
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var lich = await _context.LichChieu.FindAsync(id);
            if (lich == null) return NotFound();

            ViewBag.Phim = _context.Phim.ToList();
            ViewBag.Phong = _context.PhongChieu.ToList();
            return View(lich);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LichChieu model)
        {
            var lichCu = await _context.LichChieu
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == model.Id);

            if (lichCu == null)
            {
                TempData["Error"] = "❌ Không tìm thấy lịch chiếu!";
                return RedirectToAction("Index");
            }

            DateTime startCu = lichCu.NgayChieu.Date + lichCu.GioChieu;

            if (startCu <= DateTime.Now)
            {
                TempData["Error"] = "❌ Không thể chỉnh sửa lịch đã bắt đầu!";
                return RedirectToAction("Index");
            }

            bool daBanVe = await _context.DatVe.AnyAsync(d => d.LichChieuId == model.Id);
            if (daBanVe)
            {
                TempData["Error"] = "❌ Không thể chỉnh sửa lịch đã có khách đặt vé!";
                return RedirectToAction("Index");
            }

            DateTime startNew = model.NgayChieu.Date + model.GioChieu;
            if (startNew <= DateTime.Now)
                ModelState.AddModelError("", "❌ Không thể sửa về thời điểm đã qua!");

            int thoiLuongPhim = await _context.Phim
                .Where(p => p.Id == model.PhimId)
                .Select(p => p.ThoiLuong)
                .FirstOrDefaultAsync() ?? 0;

            DateTime endNew = startNew.AddMinutes(thoiLuongPhim + 30);

            var lichCungPhong = await _context.LichChieu
                .Include(l => l.Phim)
                .Where(l =>
                    l.Id != model.Id &&
                    l.PhongId == model.PhongId &&
                    l.NgayChieu == model.NgayChieu
                )
                .ToListAsync();

            foreach (var l in lichCungPhong)
            {
                DateTime startOld = l.NgayChieu.Date + l.GioChieu;
                DateTime endOld = startOld.AddMinutes((l.Phim?.ThoiLuong ?? 0) + 30);

                if (startNew < endOld && endNew > startOld)
                {
                    ModelState.AddModelError("", "❌ Trùng suất chiếu trong cùng phòng!");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Phim = _context.Phim.ToList();
                ViewBag.Phong = _context.PhongChieu.ToList();
                return View(model);
            }

            _context.LichChieu.Update(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Cập nhật lịch chiếu thành công!";
            return RedirectToAction("Index");
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lichChieu = await _context.LichChieu
                .Include(l => l.Phim)
                .Include(l => l.PhongChieu)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lichChieu == null) return NotFound();

            return View(lichChieu);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool daBanVe = await _context.DatVe.AnyAsync(d => d.LichChieuId == id);
            if (daBanVe)
            {
                TempData["Error"] = "❌ Không thể xóa! Suất chiếu đã có vé.";
                return RedirectToAction("Index");
            }

            var lich = await _context.LichChieu.FindAsync(id);
            if (lich == null)
            {
                TempData["Error"] = "Không tìm thấy suất chiếu!";
                return RedirectToAction("Index");
            }

            _context.LichChieu.Remove(lich);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Đã xóa suất chiếu!";
            return RedirectToAction("Index");
        }
    }
}
