using System.ComponentModel.DataAnnotations;

namespace Do_An_Cuoi_Mon.Models
{
    public class PhongChieu
    {
        [Key] public int Id { get; set; }
        public string TenPhong { get; set; }
    }
}
