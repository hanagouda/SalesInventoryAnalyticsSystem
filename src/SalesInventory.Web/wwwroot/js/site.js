// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function updateTotals() {
    let grand = 0;

    document.querySelectorAll('.product-card').forEach(card => {
        const qty = Number(card.querySelector('.quantity-input').value);
        const price = Number(card.querySelector('input[name*="UnitPrice"]').value);

        const total = qty * price;
        card.querySelector('.item-total').innerText = total;

        grand += total;
    });

    document.getElementById('grandTotal').innerText = grand;
}

document.addEventListener('input', function (e) {
    if (e.target.classList.contains('quantity-input')) updateTotals();
});

document.addEventListener("DOMContentLoaded", function () {

    const canvas = document.getElementById("monthlySalesChart");
    if (!canvas) {
        console.error("monthlySalesChart not found");
        return;
    }

    // Read data from HTML attributes
    const labels = JSON.parse(canvas.dataset.labels);
    const values = JSON.parse(canvas.dataset.values);

    console.log("Chart Labels:", labels);
    console.log("Chart Values:", values);

    const ctx = canvas.getContext("2d");

    new Chart(ctx, {
        type: "line",
        data: {
            labels: labels,
            datasets: [{
                label: "Revenue",
                data: values,
                borderColor: "#4e73df",
                backgroundColor: "rgba(78, 115, 223, 0.2)",
                borderWidth: 2,
                tension: 0.3
            }]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
});



