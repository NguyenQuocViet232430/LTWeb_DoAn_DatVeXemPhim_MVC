using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class AdminHuyVeController : Controller
    {
        private readonly CinemaDbContext _context;

        public AdminHuyVeController(CinemaDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetInt32("LoaiTaiKhoan") == 2;

        // 1. Danh sách các yêu cầu hủy vé (Trạng thái = 2)
        public async Task<IActionResult> YeuCauHuy()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var yeuCauList = await _context.DatVe
                .Include(d => d.NguoiDung)
                .Include(d => d.LichChieu).ThenInclude(l => l.Phim)
                .Where(d => d.TrangThai == 2) // Lấy vé đang chờ duyệt
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(yeuCauList);
        }

        // 2. Xử lý Duyệt (Đồng ý hủy)
        [HttpPost]
        public async Task<IActionResult> DuyetHuy(int id, bool dongY)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            using var tran = await _context.Database.BeginTransactionAsync();

            try
            {
                var ve = await _context.DatVe
                    .Include(v => v.NguoiDung)
                    .Include(v => v.ChiTiet)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (ve == null)
                    return NotFound();

                // =================== ĐỒNG Ý HỦY ===================
                if (dongY)
                {
                    
                    ve.TrangThai = 3;

                    //  XÓA CHI TIẾT GHẾ → TRẢ GHẾ
                    if (ve.ChiTiet.Any())
                    {
                        _context.DatVeChiTiet.RemoveRange(ve.ChiTiet);
                    }

                    //  HOÀN ĐIỂM (nếu có dùng điểm)
                    if (ve.NguoiDung != null)
                    {
                        int diemHoan = (int)(ve.TongTien / 10000 * 100);

                        ve.NguoiDung.DiemThuong =
                            (ve.NguoiDung.DiemThuong ?? 0) + diemHoan;

                        _context.LichSuDiemThuong.Add(new LichSuDiemThuong
                        {
                            NguoiDungId = ve.NguoiDung.Id,
                            DiemThayDoi = diemHoan,
                            MoTa = $"Hoàn điểm do admin duyệt hủy vé #{ve.Id}",
                            ThoiGian = DateTime.Now,
                            MaGiaoDich = "HUY_VE_ADMIN"
                        });
                    }


                    TempData["Success"] = "✅ Đã duyệt hủy vé, trả ghế và hoàn điểm.";
                }
                // =================== TỪ CHỐI HỦY ===================
                else
                {
                    ve.TrangThai = 1; // Vẫn là đã thanh toán
                    ve.LyDoHuy = null;

                    TempData["Info"] = "❌ Đã từ chối yêu cầu hủy vé.";
                }

                await _context.SaveChangesAsync();
                await tran.CommitAsync();

                return RedirectToAction(nameof(YeuCauHuy));
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                TempData["Error"] = "Lỗi duyệt hủy vé: " + ex.Message;
                return RedirectToAction(nameof(YeuCauHuy));
            }
        }

    }
}