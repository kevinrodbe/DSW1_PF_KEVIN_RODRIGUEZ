document.querySelectorAll(".debt-check").forEach(function (check) {
    check.addEventListener("change", function () {
        let total = 0;
        document.querySelectorAll(".debt-check:checked").forEach(function (selected) {
            total += Number(selected.dataset.amount);
        });
        document.getElementById("selectedTotal").textContent = total.toFixed(2);
    });
});

const selectAll = document.getElementById("selectAll");
if (selectAll) {
    selectAll.addEventListener("change", function () {
        document.querySelectorAll(".stall-check").forEach(function (check) {
            check.checked = selectAll.checked;
        });
    });
}
