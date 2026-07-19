using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Do_An_Cuoi_Mon.Models
{
    public class LichChieu
    {
        [Key] public int Id { get; set; }
        public int PhimId { get; set; }
        public int PhongId { get; set; }
        public DateTime NgayChieu { get; set; }
        public TimeSpan GioChieu { get; set; }
        public decimal GiaVeCoBan { get; set; }

        [ForeignKey("PhimId")] public virtual Phim? Phim { get; set; }
        [ForeignKey("PhongId")] public virtual PhongChieu? PhongChieu { get; set; }
    }
}
