let categoryChart;

window.renderCategoryChart = (labels, data, colors, canvasId = 'categoryChart') => {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    if (categoryChart) {
        categoryChart.destroy();
    }

    categoryChart = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                data: data,
                backgroundColor: colors,
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'right',
                    labels: {
                        color: '#00001A',
                        font: { size: 12 }
                    }
                }
            }
        }
    });
};

let monthlyChart;

window.renderMonthlyChart = (labels, data) => {
    const ctx = document.getElementById('monthlyChart');
    if (!ctx) return;

    if (monthlyChart) {
        monthlyChart.destroy();
    }

    monthlyChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Spending',
                data: data,
                backgroundColor: '#0000FF',
                borderRadius: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false }
            },
            scales: {
                x: {
                    ticks: { color: '#00001A' },
                    grid: { display: false }
                },
                y: {
                    ticks: { color: '#00001A' },
                    grid: { color: '#B8B8FF' }
                }
            }
        }
    });
};