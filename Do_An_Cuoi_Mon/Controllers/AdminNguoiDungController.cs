

using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class AdminNguoiDungController : Controller
    {
        private readonly CinemaDbContext _context;

        public AdminNguoiDungController(CinemaDbContext context)
        {
            _context = context;
        }

        // ================= DANH SÁCH NGƯỜI DÙNG =================
        public async Task<IActionResult> Index()
        {
            var users = await _context.NguoiDung
                .OrderByDescending(x => x.LoaiTaiKhoan)
                .ToListAsync();

            return View(users);
        }

        // ================= SỬA NGƯỜI DÙNG =================
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.NguoiDung.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(NguoiDung model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.NguoiDung.FindAsync(model.Id);
            if (user == null) return NotFound();

            
            user.HoTen = model.HoTen;
            user.Email = model.Email;
            user.SoDienThoai = model.SoDienThoai;
            user.LoaiTaiKhoan = model.LoaiTaiKhoan;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // ================= XÓA NGƯỜI DÙNG =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.NguoiDung.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.NguoiDung.FindAsync(id);
            if (user == null) return NotFound();

            // --- KIỂM TRA RÀNG BUỘC DỮ LIỆU ---
            // 1. Kiểm tra xem user này đã từng đặt vé chưa?
            bool daDatVe = await _context.DatVe.AnyAsync(d => d.NguoiDungId == id);

            // 2. Kiểm tra xem user này có lịch sử điểm thưởng không?
            bool coLichSuDiem = await _context.LichSuDiemThuong.AnyAsync(l => l.NguoiDungId == id);

            if (daDatVe || coLichSuDiem)
            {
                TempData["Error"] = $"❌ Không thể xóa tài khoản '{user.HoTen}' vì đã có dữ liệu giao dịch (Vé/Điểm thưởng).";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.NguoiDung.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "✅ Đã xóa người dùng thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
