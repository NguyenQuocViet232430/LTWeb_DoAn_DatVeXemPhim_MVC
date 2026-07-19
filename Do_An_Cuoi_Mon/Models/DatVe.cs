using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Do_An_Cuoi_Mon.Models
{
    [Table("DatVe")]
    public class DatVe
    {
        [Key]
        public int Id { get; set; }
        public int NguoiDungId { get; set; }
        public int LichChieuId { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongTien { get; set; }
        
        public string PhuongThucThanhToan { get; set; }
        public int TrangThai { get; set; } // 1: Đã thanh toán

        // Khóa ngoại (Foreign Keys)
        [ForeignKey("NguoiDungId")]
        public virtual NguoiDung NguoiDung { get; set; }

        [ForeignKey("LichChieuId")]
        public virtual LichChieu LichChieu { get; set; }

        public virtual ICollection<DatVeChiTiet> ChiTiet { get; set; }
        public string? LyDoHuy { get; set; }
    }
}