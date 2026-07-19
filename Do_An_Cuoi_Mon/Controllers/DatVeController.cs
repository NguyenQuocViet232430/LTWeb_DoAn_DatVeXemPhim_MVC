using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_An_Cuoi_Mon.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class DatVeController : Controller
    {
        private readonly CinemaDbContext _context;

        public DatVeController(CinemaDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // BƯỚC 1: CHỌN GHẾ (Hiển thị sơ đồ & Ghế đã bán)
        // ==========================================
        public async Task<IActionResult> ChonGhe(int lichChieuId)
        {
            try
            {
                var lichChieu = await _context.LichChieu
                    .Include(l => l.Phim)
                    .Include(l => l.PhongChieu)
                    .FirstOrDefaultAsync(l => l.Id == lichChieuId);

                if (lichChieu == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch chiếu!";
                    return RedirectToAction("Index", "Home");
                }

                var danhSachGhe = await _context.Ghe
                    .Where(g => g.PhongId == lichChieu.PhongId)
                    .OrderBy(g => g.HangGhe).ThenBy(g => g.SoGhe)
                    .ToListAsync();

                var gheDaDat = await _context.DatVeChiTiet
                    .Include(ct => ct.DatVe)
                    .Include(ct => ct.Ghe)
                    .Where(ct => ct.Ghe != null &&
                                 ct.DatVe.LichChieuId == lichChieuId &&
                                 ct.DatVe.TrangThai != -1)
                    .Select(ct => ct.Ghe.TenGhe)
                    .Distinct()
                    .ToListAsync();

                ViewBag.GheDaDat = gheDaDat;
                ViewBag.LichChieu = lichChieu;

                return View(danhSachGhe);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lấy ghế: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        // ==========================================
        // BƯỚC 2: TRANG THANH TOÁN
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> ThanhToan(int lichChieuId, string danhSachGhe, decimal tongTien)
        {
            if (string.IsNullOrWhiteSpace(danhSachGhe) || tongTien <= 0)
            {
                TempData["ErrorMessage"] = "Thông tin đặt vé không hợp lệ!";
                return RedirectToAction("ChonGhe", new { lichChieuId });
            }

            try
            {
                var lichChieu = await _context.LichChieu
                    .Include(l => l.Phim)
                    .Include(l => l.PhongChieu)
                    .FirstOrDefaultAsync(l => l.Id == lichChieuId);

                if (lichChieu == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch chiếu!";
                    return RedirectToAction("Index", "Home");
                }

                var arrGheDangDat = danhSachGhe.Split(',').Select(s => s.Trim()).ToList();

                var gheDaBan = await _context.DatVeChiTiet
                    .Include(ct => ct.DatVe)
                    .Include(ct => ct.Ghe)
                    .Where(ct => ct.Ghe != null &&
                                 ct.DatVe.LichChieuId == lichChieuId &&
                                 ct.DatVe.TrangThai != -1 &&
                                 arrGheDangDat.Contains(ct.Ghe.TenGhe))
                    .Select(ct => ct.Ghe.TenGhe)
                    .ToListAsync();

                if (gheDaBan.Any())
                {
                    TempData["ErrorMessage"] = $"Ghế {string.Join(", ", gheDaBan)} đã được người khác đặt. Vui lòng chọn ghế khác!";
                    return RedirectToAction("ChonGhe", new { lichChieuId });
                }

                ViewBag.LichChieu = lichChieu;
                ViewBag.DanhSachGhe = danhSachGhe;
                ViewBag.TongTien = tongTien;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("ChonGhe", new { lichChieuId });
            }
        }

        // ==========================================
        // BƯỚC 3: XỬ LÝ THANH TOÁN
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> XuLyThanhToan(
     int lichChieuId,
     string danhSachGhe,
     decimal tongTien,
     string phuongThuc)
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            if (userId == null)
                return Json(new { requireLogin = true });

            if (string.IsNullOrWhiteSpace(danhSachGhe) || tongTien <= 0)
                return Json(new { success = false, message = "Dữ liệu thanh toán không hợp lệ" });

            var dsTenGhe = danhSachGhe.Split(',').Select(x => x.Trim()).ToList();

            using var tran = await _context.Database.BeginTransactionAsync();
            try
            {
                //  Lấy lịch chiếu
                var lichChieu = await _context.LichChieu
                    .Include(l => l.PhongChieu)
                    .FirstOrDefaultAsync(l => l.Id == lichChieuId);

                if (lichChieu == null)
                    return Json(new { success = false, message = "Lịch chiếu không tồn tại" });

                //  CHECK GHẾ ĐÃ BÁN
                var gheDaBan = await _context.DatVeChiTiet
                    .Include(ct => ct.Ghe)
                    .Include(ct => ct.DatVe)
                    .Where(ct =>
                        ct.DatVe.LichChieuId == lichChieuId &&
                        ct.DatVe.TrangThai == 1 &&
                        dsTenGhe.Contains(ct.Ghe.TenGhe))
                    .Select(ct => ct.Ghe.TenGhe)
                    .ToListAsync();

                if (gheDaBan.Any())
                {
                    await tran.RollbackAsync();
                    return Json(new
                    {
                        success = false,
                        message = $"Ghế {string.Join(", ", gheDaBan)} đã được thanh toán"
                    });
                }

                //  TẠO DatVe
                var datVe = new DatVe
                {
                    NguoiDungId = userId.Value,
                    LichChieuId = lichChieuId,
                    NgayDat = DateTime.Now,
                    TongTien = tongTien,
                    PhuongThucThanhToan = phuongThuc,
                    TrangThai = 1 // ĐÃ THANH TOÁN
                };

                _context.DatVe.Add(datVe);
                await _context.SaveChangesAsync();

                //  TẠO DatVeChiTiet
                foreach (var tenGhe in dsTenGhe)
                {
                    var ghe = await _context.Ghe.FirstOrDefaultAsync(g =>
                        g.TenGhe == tenGhe &&
                        g.PhongId == lichChieu.PhongId);

                    if (ghe == null)
                        throw new Exception($"Ghế {tenGhe} không tồn tại");

                    decimal gia = lichChieu.GiaVeCoBan;
                    if (ghe.LoaiGhe == 2) gia += 20000;
                    if (ghe.LoaiGhe == 3) gia += 40000;

                    _context.DatVeChiTiet.Add(new DatVeChiTiet
                    {
                        DatVeId = datVe.Id,
                        GheId = ghe.Id,
                        GiaVe = gia,
                        LichChieuId = lichChieuId 
                    });
                }

                // 5 CỘNG ĐIỂM
                var nguoiDung = await _context.NguoiDung.FindAsync(userId.Value);
                if (nguoiDung == null)
                    throw new Exception("Không tìm thấy người dùng");

                int diemCong = (int)(tongTien / 10000);
                if (diemCong > 0)
                {
                    nguoiDung.DiemThuong = (nguoiDung.DiemThuong ?? 0) + diemCong;

                    _context.LichSuDiemThuong.Add(new LichSuDiemThuong
                    {
                        NguoiDungId = nguoiDung.Id,
                        DiemThayDoi = diemCong,
                        ThoiGian = DateTime.Now,
                        MoTa = $"Tích điểm từ vé xem phim (#{datVe.Id})"
                    });
                }

                await _context.SaveChangesAsync();
                await tran.CommitAsync();

                return Json(new
                {
                    success = true,
                    diemCong
                });
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return Json(new { success = false, message = ex.Message });
            }
        }
        // ==========================================
        // BƯỚC 4: GIỮ GHẾ
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> GiuGhe(int lichChieuId, List<string> dsGhe)
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            if (userId == null)
                return Json(new { success = false, requireLogin = true });

            using var tran = await _context.Database.BeginTransactionAsync();
            try
            {
                var lichChieu = await _context.LichChieu.FindAsync(lichChieuId);
                if (lichChieu == null)
                    return Json(new { success = false, message = "Lịch chiếu không tồn tại" });

                // Kiểm tra ghế đã bị giữ / bán
                var gheDaCo = await _context.DatVeChiTiet
                    .Include(ct => ct.Ghe)
                    .Include(ct => ct.DatVe)
                    .Where(ct =>
                        ct.DatVe.LichChieuId == lichChieuId &&
                        ct.DatVe.TrangThai != -1 &&
                        dsGhe.Contains(ct.Ghe.TenGhe))
                    .Select(ct => ct.Ghe.TenGhe)
                    .ToListAsync();

                if (gheDaCo.Any())
                {
                    await tran.RollbackAsync();
                    return Json(new
                    {
                        success = false,
                        message = $"Ghế {string.Join(", ", gheDaCo)} đã được chọn"
                    });
                }

                var datVe = new DatVe
                {
                    NguoiDungId = userId.Value,
                    LichChieuId = lichChieuId,
                    TrangThai = 0,
                    NgayDat = DateTime.Now
                };

                _context.DatVe.Add(datVe);
                await _context.SaveChangesAsync();

                foreach (var tenGhe in dsGhe)
                {
                    var ghe = await _context.Ghe.FirstOrDefaultAsync(g =>
                        g.TenGhe == tenGhe &&
                        g.PhongId == lichChieu.PhongId); 
                    if (ghe == null)
                        throw new Exception($"Ghế {tenGhe} không hợp lệ");

                    _context.DatVeChiTiet.Add(new DatVeChiTiet
                    {
                        DatVeId = datVe.Id,
                        GheId = ghe.Id,
                        LichChieuId = lichChieuId
                    });
                }

                await _context.SaveChangesAsync();
                await tran.CommitAsync();

                return Json(new { success = true, datVeId = datVe.Id });
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
