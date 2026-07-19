using System.ComponentModel.DataAnnotations;

namespace Do_An_Cuoi_Mon.Models
{
    public class Ghe
    {
        [Key] public int Id { get; set; }
        public int PhongId { get; set; }
        public string TenGhe { get; set; }
        public string HangGhe { get; set; }
        public int SoGhe { get; set; }
        public int LoaiGhe { get; set; } // 1: Thuong, 2: VIP, 3: Doi
    }
}
