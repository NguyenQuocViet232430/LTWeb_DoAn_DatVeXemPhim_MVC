using System.ComponentModel.DataAnnotations;
namespace Do_An_Cuoi_Mon.Models
{
    public class QuaTang
    {
        public int Id { get; set; }

        [Required]
        public string TenQua { get; set; }

        public int DiemCanThiet { get; set; } // Số điểm cần để đổi

        public string MoTa { get; set; }

        public string HinhAnh { get; set; }

        public bool TrangThai { get; set; } = true; // Quà còn/hết
    }
}
