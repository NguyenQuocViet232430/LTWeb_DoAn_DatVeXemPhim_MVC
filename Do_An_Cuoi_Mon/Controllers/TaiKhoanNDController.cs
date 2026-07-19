using Microsoft.AspNetCore.Mvc;
using Do_An_Cuoi_Mon.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.EntityFrameworkCore;
using Do_An_Cuoi_Mon.Services;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace Do_An_Cuoi_Mon.Controllers
{
    public class TaiKhoanNDController : Controller
    {
        private readonly CinemaDbContext _context;
        private readonly EmailService _email;
        private bool DaDenGioChieu(LichChieu lc)
        {
            var thoiDiemChieu = lc.NgayChieu.Add(lc.GioChieu);
            return DateTime.Now >= thoiDiemChieu;
        }

        public TaiKhoanNDController(CinemaDbContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        // ==========================================
        // 1. ĐĂNG KÝ & ĐĂNG NHẬP (AJAX)
        // ==========================================
        [HttpGet]
        public IActionResult KiemTraEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Json(new { exists = false });

            email = email.Trim().ToLower();

            bool exists = _context.NguoiDung.Any(x => x.Email.ToLower() == email);
            return Json(new { exists });
        }
        [HttpPost]
        public IActionResult DangKy(string Ho, string Ten, string Email, string SoDienThoai, string MatKhau)
        {
            if (string.IsNullOrWhiteSpace(Ho) || string.IsNullOrWhiteSpace(Ten) ||
                string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(MatKhau))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin" });
            }

            //  Chuẩn hóa Email
            Email = Email.Trim().ToLower();

            //  Kiểm tra định dạng Email
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                Email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return Json(new { success = false, message = "Email không hợp lệ" });
            }

            //  Kiểm tra Email tồn tại
            if (_context.NguoiDung.Any(x => x.Email.ToLower() == Email))
            {
                return Json(new { success = false, message = "Email đã tồn tại trong hệ thống" });
            }

            var nd = new NguoiDung()
            {
                HoTen = Ho + " " + Ten,
                Email = Email,
                SoDienThoai = SoDienThoai,
                TaiKhoan = Email,
                MatKhau = MatKhau,
                LoaiTaiKhoan = 0
            };

            _context.NguoiDung.Add(nd);
            _context.SaveChanges();

            return Json(new { success = true, message = "Đăng ký thành công" });
        }


        [HttpPost]
        public IActionResult DangNhap(string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin" });

            var nd = _context.NguoiDung.FirstOrDefault(x => x.Email == email && x.MatKhau == matKhau);
            if (nd == null)
                return Json(new { success = false, message = "Email hoặc mật khẩu không đúng" });

            // Lưu Session
            HttpContext.Session.SetInt32("NguoiDungId", nd.Id);
            HttpContext.Session.SetString("HoTen", nd.HoTen);
            HttpContext.Session.SetInt32("LoaiTaiKhoan", (int)nd.LoaiTaiKhoan);

            return Json(new { success = true, message = "Đăng nhập thành công", hoTen = nd.HoTen });
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 2. QUẢN LÝ TÀI KHOẢN
        // ==========================================

        // GET: Trang Thông tin cá nhân (Chứa cả 4 tab: Info, Thẻ, Lịch sử vé, Điểm)
        public async Task<IActionResult> ThongTinCaNhan()
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");

            // Kiểm tra đăng nhập
            if (userId == null) return RedirectToAction("Index", "Home");

            // Lấy thông tin người dùng và lịch sử mua vé
            var user = await _context.NguoiDung.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return RedirectToAction("Logout", "TaiKhoanND");

            var lichSuMuaVe = await _context.DatVe
                .Where(d => d.NguoiDungId == userId)
              
                .Include(d => d.LichChieu).ThenInclude(lc => lc.Phim)
               
                .Include(d => d.LichChieu).ThenInclude(lc => lc.PhongChieu)
              
                .Include(d => d.ChiTiet).ThenInclude(ct => ct.Ghe)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            ViewBag.LichSuMuaVe = lichSuMuaVe;


            // --- BỔ SUNG: Điểm Thưởng và Quà tặng ---
            ViewBag.DiemHienTai = user.DiemThuong; // Lấy điểm từ Model NguoiDung

            // Lấy danh sách quà tặng đang hoạt động (TrangThai = true)
            ViewBag.DanhSachQuaTang = await _context.QuaTang
                .Where(q => q.TrangThai == true)
                .OrderBy(q => q.DiemCanThiet)
                .ToListAsync();

            // Lấy lịch sử điểm thưởng
            ViewBag.LichSuDiemThuong = await _context.LichSuDiemThuong
                .Where(l => l.NguoiDungId == userId)
                .OrderByDescending(l => l.ThoiGian)
                .Take(20) // Lấy 20 giao dịch gần nhất
                .ToListAsync();
            // ----------------------------------------

            return View(user);
        }

        // POST: Cập nhật thông tin cơ bản (Tab 1)
        [HttpPost]
        public IActionResult CapNhatThongTin(string HoTen, string SoDienThoai, string DiaChi, DateTime? NgaySinh, string GioiTinh)
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            if (userId == null) return RedirectToAction("Index", "Home");

            var user = _context.NguoiDung.Find(userId);
            if (user != null)
            {
                user.HoTen = HoTen;
                user.SoDienThoai = SoDienThoai;


                user.DiaChi = DiaChi;
                user.NgaySinh = NgaySinh;
                user.GioiTinh = GioiTinh;


                _context.SaveChanges();
                HttpContext.Session.SetString("HoTen", user.HoTen);
                TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";
            }
            return RedirectToAction("ThongTinCaNhan");
        }

        // 2. Action Đăng ký thẻ thành viên (Tab 2)
        [HttpPost]
        public IActionResult DangKyThanhVien(string Ho, string Ten, string SoDienThoai, string DiaChi, DateTime? NgaySinh, string GioiTinh, string CCCD)
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            if (userId == null) return RedirectToAction("Index", "Home");

            var user = _context.NguoiDung.Find(userId);
            if (user != null)
            {
                user.HoTen = Ho + " " + Ten;
                user.SoDienThoai = SoDienThoai;

                //  Lưu các thông tin này để tính là "Đã đăng ký" ---
                user.DiaChi = DiaChi;
                user.NgaySinh = NgaySinh;
                user.GioiTinh = GioiTinh;
                user.CCCD = CCCD;

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đăng ký thẻ thành viên U22 thành công!";
            }
            // Chuyển hướng về Tab Thẻ thành viên
            return RedirectToAction("ThongTinCaNhan", "TaiKhoanND", new { fragment = "pills-card" }); // Mẹo nhỏ: logic fragment xử lý ở JS bên view
        }

        // ==========================================
        // 3. TRANG GIỚI THIỆU THẺ
        // ==========================================

    
        public IActionResult TheThanhVien()
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            bool daDangKy = false;

            if (userId.HasValue)
            {
                var user = _context.NguoiDung.Find(userId.Value);

                // KIỂM TRA TRẠNG THÁI: Nếu CCCD tồn tại và không rỗng, xem như đã đăng ký thành công
                if (user != null && !string.IsNullOrEmpty(user.CCCD))
                {
                    daDangKy = true;
                }
            }

            // Truyền trạng thái sang View
            ViewBag.DaDangKyTheU22 = daDangKy;

            return View();
        }

        // 1. Hàm sinh mã ngẫu nhiên (Thêm vào trong Class Controller)
        private string GenerateRandomCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // 2. Cập nhật Action QuyDoiQua
        [HttpPost]
        public async Task<IActionResult> QuyDoiQua(int rewardId)
        {
            var userId = HttpContext.Session.GetInt32("NguoiDungId");
            if (userId == null) return Json(new { success = false, message = "Vui lòng đăng nhập." });

            var user = await _context.NguoiDung.FindAsync(userId);
            var reward = await _context.QuaTang.FindAsync(rewardId);

            if (user == null || reward == null)
                return Json(new { success = false, message = "Thông tin không hợp lệ." });

            if (user.DiemThuong < reward.DiemCanThiet)
                return Json(new { success = false, message = "Không đủ điểm thưởng để quy đổi." });

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Trừ điểm
                    user.DiemThuong -= reward.DiemCanThiet;
                    _context.NguoiDung.Update(user);

                    // --- SINH MÃ VOUCHER ---
                    string voucherCode = GenerateRandomCode(5); // Tạo mã 5 ký tự (VD: A1B2C)

                    // Ghi lịch sử kèm Mã Giao Dịch
                    var lichSu = new LichSuDiemThuong
                    {
                        NguoiDungId = user.Id,
                        DiemThayDoi = -reward.DiemCanThiet,
                        MoTa = $"Đổi quà: {reward.TenQua}",
                        ThoiGian = DateTime.Now,
                        MaGiaoDich = voucherCode // Lưu mã vào DB
                    };
                    _context.LichSuDiemThuong.Add(lichSu);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Trả về Mã Voucher cho View hiển thị
                    return Json(new
                    {
                        success = true,
                        message = $"Đổi thành công! Mã nhận quà của bạn là: {voucherCode}",
                        voucherCode = voucherCode,
                        newPoints = user.DiemThuong
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, message = "Lỗi: " + ex.Message });
                }
            }
        }

        // ==========================================
        // QUÊN MẬT KHẨU - OTP
        // ==========================================

        public IActionResult QuenMatKhau()
        {
            return View();
        }

        // 1. Gửi OTP
        [HttpPost]
        public IActionResult GuiOTP(string email)
        {
            if (string.IsNullOrEmpty(email))
                return Json(new { success = false, message = "Vui lòng nhập Email" });

            var user = _context.NguoiDung.FirstOrDefault(x => x.Email == email);
            if (user == null)
                return Json(new { success = false, message = "Email không tồn tại trong hệ thống" });

            // Sinh OTP 6 số
            var otp = new Random().Next(100000, 999999).ToString();

            var otpEntity = new QuenMatKhauOTP
            {
                NguoiDungId = user.Id,
                MaOTP = otp,
                HetHan = DateTime.Now.AddMinutes(5),
                DaSuDung = false
            };

            _context.QuenMatKhauOTP.Add(otpEntity);
            _context.SaveChanges();

            // Gửi email
            _email.Send(
                email,
                "Mã OTP đặt lại mật khẩu",
                $@"
                    <h2>NCC Cinema</h2>
                    <p>Mã OTP của bạn là:</p>
                    <h1 style='color:#e74c3c'>{otp}</h1>
                    <p>Mã có hiệu lực trong <b>5 phút</b></p>
                "
            );

            return Json(new { success = true, message = "Đã gửi mã OTP qua Email" });
        }

        // 2. Xác nhận OTP + đổi mật khẩu
        [HttpPost]
        public IActionResult XacNhanOTP(string email, string otp, string matKhauMoi)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(otp) || string.IsNullOrEmpty(matKhauMoi))
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin" });

            if (matKhauMoi.Length < 6)
                return Json(new { success = false, message = "Mật khẩu tối thiểu 6 ký tự" });

            var user = _context.NguoiDung.FirstOrDefault(x => x.Email == email);
            if (user == null)
                return Json(new { success = false, message = "Email không hợp lệ" });

            var otpDB = _context.QuenMatKhauOTP
                .Where(x => x.NguoiDungId == user.Id && x.MaOTP == otp && x.DaSuDung == false)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (otpDB == null)
                return Json(new { success = false, message = "OTP không đúng" });

            if (otpDB.HetHan < DateTime.Now)
                return Json(new { success = false, message = "OTP đã hết hạn" });


            user.MatKhau = matKhauMoi;

            otpDB.DaSuDung = true;

            _context.SaveChanges();

            return Json(new { success = true, message = "Đổi mật khẩu thành công" });
        }

        // ================= XỬ LÝ YÊU CẦU HỦY VÉ  =================
        [HttpPost]
        public async Task<IActionResult> YeuCauHuyVe(int id, string lyDo)
        {
            
            int userId = 0;
            var sessIdInt = HttpContext.Session.GetInt32("NguoiDungId"); 

            if (sessIdInt != null)
            {
                userId = sessIdInt.Value;
            }
            else
            {
               
                TempData["Error"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("ThongTinCaNhan");
            }

            // 2. TÌM VÉ
            var ve = await _context.DatVe
                .Include(d => d.LichChieu)
                .FirstOrDefaultAsync(d => d.Id == id);

            // 3. KIỂM TRA HỢP LỆ
            if (ve == null || ve.NguoiDungId != userId)
            {
                TempData["Error"] = "❌ Vé không tồn tại hoặc không chính chủ!";
                return RedirectToAction("ThongTinCaNhan", new { activeTab = "pills-history" });
            }

            if (ve.TrangThai != 1)
            {
                TempData["Error"] = "⚠️ Vé này không thể hủy.";
                return RedirectToAction("ThongTinCaNhan", new { activeTab = "pills-history" });
            }

            // Kiểm tra giờ chiếu
            if (ve.LichChieu != null)
            {
                var thoiGianChieu = ve.LichChieu.NgayChieu.Date.Add(ve.LichChieu.GioChieu);
                if (DateTime.Now >= thoiGianChieu)
                {
                    TempData["Error"] = "🚫 Phim đã chiếu, không thể hủy vé!";
                    return RedirectToAction("ThongTinCaNhan", new { activeTab = "pills-history" });
                }
            }

            // 4. CẬP NHẬT
            try
            {
                ve.TrangThai = 2; // Chuyển sang trạng thái "Chờ duyệt"
                ve.LyDoHuy = lyDo;

                await _context.SaveChangesAsync();

                
                TempData["SuccessMessage"] = "✅ Gửi yêu cầu thành công! Quản trị viên sẽ sớm duyệt đơn của bạn.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi hệ thống: " + ex.Message;
            }

           
            return RedirectToAction("ThongTinCaNhan", new { activeTab = "pills-history" });
        }


    }
}