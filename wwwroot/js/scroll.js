// Funksioni scrollToSection
export function scrollToSection(sectionSelector) {
    const targetSection = document.querySelector(sectionSelector);
    const navbar = document.querySelector('.navbar');
    if (!targetSection || !navbar) return;

    const navbarHeight = navbar.offsetHeight;
    const targetPosition = targetSection.getBoundingClientRect().top + window.pageYOffset - navbarHeight - 10;

    window.scrollTo({
        top: targetPosition,
        behavior: 'smooth'
    });
}

export function initScrollAnimations() {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll('.card, .section, [data-animate]').forEach(el => {
        observer.observe(el);
    });
}