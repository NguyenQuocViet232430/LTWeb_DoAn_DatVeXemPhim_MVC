using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Do_An_Cuoi_Mon.Models
{
    public class Phim
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên phim không được để trống")]
        [StringLength(200, ErrorMessage = "Tên phim không quá 200 ký tự")]
        public string TenPhim { get; set; } = string.Empty;

        public string? MoTa { get; set; }
        public string? DaoDien { get; set; }
        public string? DienVien { get; set; }
        public string? TheLoai { get; set; }
        public int? ThoiLuong { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKhoiChieu { get; set; }

        public string? QuocGia { get; set; }
        public string? HinhAnh { get; set; }
        public string? TrailerURL { get; set; }
        public string? GioiHanDoTuoi { get; set; }
        public string? LoaiPhim { get; set; }
        public bool? TrangThai { get; set; } = true;
        public string? HinhAnhBanner { get; set; }

        [ValidateNever]
        public virtual ICollection<LichChieu>? LichChieus { get; set; }
    }
}