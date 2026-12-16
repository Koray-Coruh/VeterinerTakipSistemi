document.addEventListener("DOMContentLoaded", function () {
    // 1. Otomatik kapanan TempData bildirimleri (5 saniye sonra yumusak kapanis)
    document.querySelectorAll(".alert.vet-auto-dismiss").forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap && bootstrap.Alert) {
                var alertInstance = bootstrap.Alert.getOrCreateInstance(el);
                alertInstance.close();
            } else {
                el.remove();
            }
        }, 5000);
    });

    // 2. Canli arama kutusu (data-vet-search="hedefSelector")
    document.querySelectorAll("[data-vet-search]").forEach(function (input) {
        var targetSelector = input.getAttribute("data-vet-search");
        input.addEventListener("input", function () {
            var q = input.value.toLowerCase().trim();
            document.querySelectorAll(targetSelector).forEach(function (item) {
                var text = item.textContent.toLowerCase();
                item.style.display = text.includes(q) ? "" : "none";
            });
        });
    });

    // 3. Durum filtre butonlari (data-vet-filter-group & data-vet-status)
    document.querySelectorAll("[data-vet-filter]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var group = btn.getAttribute("data-vet-filter-group");
            var filterVal = btn.getAttribute("data-vet-filter");

            document.querySelectorAll('[data-vet-filter-group="' + group + '"]').forEach(function (b) {
                b.classList.remove("active");
            });
            btn.classList.add("active");

            document.querySelectorAll('[data-vet-item-group="' + group + '"]').forEach(function (row) {
                var status = row.getAttribute("data-vet-status") || "";
                if (filterVal === "ALL" || status === filterVal) {
                    row.style.display = "";
                } else {
                    row.style.display = "none";
                }
            });
        });
    });

    // 4. Sifre goster / gizle butonlari
    document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var targetId = btn.getAttribute("data-toggle-password");
            var input = document.getElementById(targetId);
            if (!input) return;
            var isPass = input.type === "password";
            input.type = isPass ? "text" : "password";
            var icon = btn.querySelector("i");
            if (icon) {
                icon.className = isPass ? "bi bi-eye-slash" : "bi bi-eye";
            }
        });
    });
});