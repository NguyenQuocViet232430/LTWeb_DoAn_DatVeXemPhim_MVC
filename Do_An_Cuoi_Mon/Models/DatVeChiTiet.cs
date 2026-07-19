using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Do_An_Cuoi_Mon.Models
{
    [Table("DatVeChiTiet")]
    public class DatVeChiTiet
    {
        [Key]
        public int Id { get; set; }
        public int DatVeId { get; set; }
        public int GheId { get; set; }
        public decimal GiaVe { get; set; }
        public int LichChieuId { get; set; }
        [ForeignKey("DatVeId")]
        public virtual DatVe DatVe { get; set; }

        [ForeignKey("GheId")]
        public virtual Ghe Ghe { get; set; }
        [ForeignKey("LichChieuId")]
        public virtual LichChieu LichChieu { get; set; }
    }
}