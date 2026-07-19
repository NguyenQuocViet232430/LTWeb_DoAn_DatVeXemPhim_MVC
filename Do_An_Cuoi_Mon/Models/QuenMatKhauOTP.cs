namespace Do_An_Cuoi_Mon.Models
{
    public class QuenMatKhauOTP
    {
        public int Id { get; set; }
        public int NguoiDungId { get; set; }
        public string MaOTP { get; set; }
        public DateTime HetHan { get; set; }
        public bool DaSuDung { get; set; }

        public NguoiDung NguoiDung { get; set; }
    }
}
