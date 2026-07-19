let header = document.querySelector("#header");

header.innerHTML = `
    <div class="container">
      <div class="inner-wrap">
        <div class="inner-logo">
          <a href="Trangchu.html">
            <img src="assets/images/logo-text-new.svg" alt="Logo" />
          </a>
        </div>

        <ul>
          <li>
            <a href="Trangchu.html" class="active">Trang Chủ</a>
          </li>
          <li>
            <a href="lich-chieu.html">Lịch chiếu</a>
          </li>
          <li>
            <a href="Tin_tuc.html">Tin tức</a>
          </li>
          <li>
            <a href="khuyen_mai.html">Khuyến mãi</a>
          </li>
          <li>
            <a href="Gia_ve.html">Giá vé</a>
          </li>
          <li>
            <a href="lien-hoan-phim-tuan.html">Liên hoan phim, Tuần phim</a>
          </li>
          <li>
            <a href="GioiThieu.html">Giới thiệu</a>
          </li>
        </ul>

        <div class="inner-login">
          <button type="button" class="btn button" data-toggle="modal" data-target="#exampleModal">
            Đăng ký
          </button>
          <button type="button" class="btn button-two button" data-toggle="modal" data-target="#exampleModal-2">
            Đăng nhập
          </button>
        </div>

        <i class="fa-solid fa-bars"></i>

      </div>
    </div>
`;

let footer = document.querySelector("#footer");

footer.innerHTML = `
  <div class="footer-links">
            <a href="chinh-sach.html">Chính sách</a>
            <a href="lich-chieu.html">Lịch chiếu</a>
            <a href="Tin_tuc.html">Tin tức</a>
            <a href="Gia_ve.html">Giá vé</a>
            <a href="HoiDap.html">Hỏi đáp</a>
            <a href="lien_he.html">Liên hệ</a>
        </div>
        <div class="social-icons mt-3">
            <a href="#"><img src="assets/images/logofb.png" width="30px" height="30px" alt="Facebook"></a>
            <a href="#"><img src="assets/images/logozalo.png" width="30px" height="30px" alt="Zalo"></a>
            <a href="#"><img src="assets/images/logoyoutube.png" width="30px" height="30px" alt="YouTube"></a>
            <a href="#"><img src="assets/images/ggplay.png" width="100px" height="50px" alt="Google Play"></a>
            <a href="#"><img src="assets/images/appstore.png" width="100px" height="50px" alt="App Store"></a>
            <a href="#"><img src="assets/images/bocongthuong.png" width="100px" height="50px" alt="Bộ Thông báo"></a>
        </div>
        <div class="contact-info mt-3">
            <p>Cơ quan chủ quản: BỘ VĂN HÓA, THỂ THAO VÀ DU LỊCH</p>
            <p>Bản quyền thuộc Trung tâm Chiếu phim Quốc gia</p>
            <p>Giấy phép số: 224/GP-TTDT ngày 31/8/2010 - Chủ trách nhiệm: Vũ Đức Trung - Giám đốc</p>
            <p>Địa chỉ: 87 Láng Hạ, Quận Ba Đình, TP. Hà Nội - Điện thoại: 024.35147191</p>
        </div>
        <div class="copyright mt-3">
            <p>Copyright 2023, NCC All Rights Reserved. Dev by Anvuivn</p>
        </div>
`;
