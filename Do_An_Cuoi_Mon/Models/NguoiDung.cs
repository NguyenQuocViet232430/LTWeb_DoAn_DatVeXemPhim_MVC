using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Do_An_Cuoi_Mon.Models
{
    public class NguoiDung
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(50)]
        public string TaiKhoan { get; set; }

        [Required]
        [ValidateNever]
        public string MatKhau { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string SoDienThoai { get; set; }

        public int? LoaiTaiKhoan { get; set; } = 0; // 0: User, 1: Admin

        [StringLength(10)]
        public string? CCCD { get; set; }

        public int? DiemThuong { get; set; } = 0;

        [StringLength(255)]
        public string? DiaChi { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; }
    }
}
