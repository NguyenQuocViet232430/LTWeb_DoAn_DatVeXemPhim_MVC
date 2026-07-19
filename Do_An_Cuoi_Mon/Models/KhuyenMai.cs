using System.ComponentModel.DataAnnotations;
namespace Do_An_Cuoi_Mon.Models
{
    public class KhuyenMai
    {
        [Key] public int Id { get; set; }
        public string TieuDe { get; set; }
        public string TomTat { get; set; }
        public string NoiDung { get; set; }
        public string HinhAnh { get; set; }
        public DateTime? NgayDang { get; set; }
    }
}
