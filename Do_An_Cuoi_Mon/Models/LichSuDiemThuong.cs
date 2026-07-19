using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Do_An_Cuoi_Mon.Models
{
    public class LichSuDiemThuong
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        public int DiemThayDoi { get; set; } // Số điểm được cộng (dương) hoặc bị trừ (âm)

        public DateTime ThoiGian { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? MoTa { get; set; } // VD: "Mua vé", "Quy đổi vé xem phim", "Đăng ký thành viên"

        [StringLength(10)]
        public string? MaGiaoDich { get; set; }

        // Navigation property
        [ForeignKey("NguoiDungId")]
        public NguoiDung NguoiDung { get; set; }
    }
}
