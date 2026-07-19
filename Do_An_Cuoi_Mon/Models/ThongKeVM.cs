namespace Do_An_Cuoi_Mon.Models
{
    public class ThongKeVM
    {
        public int TongVe { get; set; }
        public decimal TongDoanhThu { get; set; }

        public List<DoanhThuNgay> DoanhThuTheoNgay { get; set; }
        public List<TopPhimVM> TopPhim { get; set; }

    }
    public class DoanhThuNgay
    {
        public DateTime Ngay { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TopPhimVM
    {
        public string TenPhim { get; set; }
        public int SoVe { get; set; }
        public decimal DoanhThu { get; set; }
    }

}
