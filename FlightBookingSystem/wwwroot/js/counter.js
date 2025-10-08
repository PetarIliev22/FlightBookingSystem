document.addEventListener("DOMContentLoaded", function () {
    const counters = document.querySelectorAll('.stat-counter');

    const startCounter = (counter) => {
        const updateCount = () => {
            const target = +counter.getAttribute('data-count');
            const count = +counter.innerText;
            const increment = target / 100;

            if (count < target) {
                counter.innerText = Math.ceil(count + increment);
                setTimeout(updateCount, 10);
            } else {
                counter.innerText = target;
            }
        };
        updateCount();
    };

    // Intersection Observer за да проверим дали елементът е видим
    const observer = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                startCounter(entry.target);
                observer.unobserve(entry.target); // Спираме да следим елемента след като започне анимацията
            }
        });
    }, { threshold: 0.5 }); // Става видим на 50%

    counters.forEach(counter => {
        observer.observe(counter); // Наблюдаваме всеки статистически брояч
    });
});
