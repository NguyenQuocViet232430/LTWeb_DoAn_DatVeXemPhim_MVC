document.querySelectorAll('.card').forEach(card => {
    card.style.cursor = 'pointer';
    card.addEventListener('click', function () {
        const url = this.getAttribute('data-url');
        if (url) {
            window.location.href = url;  // Mở trong tab hiện tại
        }
    });
});


document.addEventListener("DOMContentLoaded", function () {
    const cards = Array.from(document.querySelectorAll(".row > .col-xl-3, .row > .col-lg-4, .row > .col-md-6"));
    const cardsPerPage = 8;
    let currentPage = 1;

    const btnTiepTheo = document.getElementById("btn-tiep-theo");
    const btnQuayLai = document.getElementById("btn-quay-lai");

    function showPage(page) {
        const startIndex = (page - 1) * cardsPerPage;
        const endIndex = startIndex + cardsPerPage;

        cards.forEach((card, index) => {
            if (index >= startIndex && index < endIndex) {
                card.classList.remove("d-none");
            } else {
                card.classList.add("d-none");
            }
        });

        // Cập nhật trạng thái nút
        btnQuayLai.parentElement.classList.toggle("disabled", page === 1);
        btnTiepTheo.parentElement.classList.toggle("disabled", endIndex >= cards.length);
    }

    btnTiepTheo.addEventListener("click", function () {
        if ((currentPage * cardsPerPage) < cards.length) {
            currentPage++;
            showPage(currentPage);
        }
    });

    btnQuayLai.addEventListener("click", function () {
        if (currentPage > 1) {
            currentPage--;
            showPage(currentPage);
        }
    });

    // Gắn sự kiện click cho card có data-url
    document.querySelectorAll(".card[data-url]").forEach(card => {
        card.style.cursor = "pointer";
        card.addEventListener("click", () => {
            const url = card.getAttribute("data-url");
            if (url) window.location.href = url;
        });
    });

    // Hiển thị trang đầu tiên khi tải
    showPage(currentPage);
});
