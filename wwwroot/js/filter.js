// filter.js
export function initAnimalFilter() {
    const animalButtons = document.querySelectorAll('.animal-btn');

    animalButtons.forEach(btn => {
        btn.addEventListener('click', () => {
            animalButtons.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');

            const selected = btn.querySelector('span').textContent.trim().toLowerCase();

            // ✅ Merr kartat dinamikisht në çdo klik (sync.js mund t'i ketë shtuar pas init)
            const caretakerCards = document.querySelectorAll('.cards-wrap .card');

            // Gjithashtu fshih/shfaq butonin show-more nëse ekziston
            const showMoreBtn = document.getElementById('showMoreCaretakersBtn');

            caretakerCards.forEach(card => {
                const tags = Array.from(card.querySelectorAll('.tags li'))
                    .map(tag => tag.textContent.trim().toLowerCase());
                const match = tags.includes(selected) || selected === 'te gjitha';

                if (match) {
                    card.style.display = 'flex';
                    setTimeout(() => {
                        card.style.opacity = '1';
                        card.style.transform = 'scale(1)';
                    }, 10);
                } else {
                    card.style.opacity = '0';
                    card.style.transform = 'scale(0.9)';
                    setTimeout(() => card.style.display = 'none', 300);
                }
            });

            // Fshih butonin show-more kur filtrohet (nuk ka kuptim me filter aktiv)
            if (showMoreBtn) {
                showMoreBtn.style.display = selected === 'te gjitha' ? '' : 'none';
            }
        });
    });
}