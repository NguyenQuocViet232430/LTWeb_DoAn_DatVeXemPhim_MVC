 // Lấy dữ liệu từ localStorage
    const thongTinVeRaw = localStorage.getItem("thongTinVe");

    if (!thongTinVeRaw) {
      alert("Không có thông tin vé!");
      window.location.href = "index.html";
    } else {
      const thongTinVe = JSON.parse(thongTinVeRaw);

      console.log("Dữ liệu vé:", thongTinVe);

      document.getElementById("phim").textContent = thongTinVe.phim || "";
      document.getElementById("dinhDang").textContent = thongTinVe.dinhDang || "";
      document.getElementById("ngayChieu").textContent = thongTinVe.ngayChieu || "";
      document.getElementById("gioChieu").textContent = thongTinVe.gioChieu || "";
      document.getElementById("phong").textContent = thongTinVe.phong || "";

      // Kiểm tra ghe có phải là mảng không
      let gheArr = [];
      if (Array.isArray(thongTinVe.ghe)) {
        gheArr = thongTinVe.ghe;
      }
      document.getElementById("ghe").textContent = gheArr.join(", ");

      const soLuong = gheArr.length;
      const tongTien = thongTinVe.tongTien || 0;

      const tbody = document.getElementById("cart-table-body");
      tbody.innerHTML = `
        <tr>
          <td>Ghế (${gheArr.join(", ")})</td>
          <td>${soLuong}</td>
          <td class="text-end">${tongTien.toLocaleString("vi-VN")} đ</td>
        </tr>
      `;

      document.getElementById("tongTienTable").textContent =
        tongTien.toLocaleString("vi-VN") + " đ";
      document.getElementById("tongTienPhuongThuc").textContent =
        tongTien.toLocaleString("vi-VN") + " đ";
      document.getElementById("tongTienAll").textContent =
        tongTien.toLocaleString("vi-VN") + " đ";
    }

    function thanhToan() {
      alert("🎉 Thanh toán thành công! Cảm ơn bạn đã đặt vé.");
      localStorage.removeItem("thongTinVe");
      // Có thể chuyển hướng về trang khác nếu cần, ví dụ:
      // window.location.href = "index.html";
    }

    // Gán sự kiện click cho nút thanh toán
    document.getElementById("payButton").addEventListener("click", function () {
      thanhToan();
    });