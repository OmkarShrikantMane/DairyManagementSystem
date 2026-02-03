document.addEventListener("DOMContentLoaded", function () {

    // Animate numbers in dashboard
    const counters = document.querySelectorAll(".counter");

    counters.forEach(counter => {
        let target = +counter.innerText;
        let count = 0;
        let step = Math.ceil(target / 30);

        let interval = setInterval(() => {
            count += step;
            if (count >= target) {
                counter.innerText = target;
                clearInterval(interval);
            } else {
                counter.innerText = count;
            }
        }, 30);
    });

});
function confirmDelete(url) {
    Swal.fire({
        title: 'Are you sure?',
        text: "This record will be permanently deleted!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {
            window.location.href = url;
        }
    });
}
