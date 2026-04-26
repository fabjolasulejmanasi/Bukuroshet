export function initSearch() {
    const gjejKujdestarSection = document.querySelector('.gjej-kujdestar');

    const searchHTML = `
        <div class="search-container">
            <input type="text" class="search-input" placeholder="🔍 Kërko sipas emrit ose qytetit...">
        </div>`;
    if (gjejKujdestarSection && !document.querySelector('.search-container')) {
        gjejKujdestarSection.insertAdjacentHTML('afterend', searchHTML);
    }

    const searchInput = document.querySelector('.search-input');
    searchInput?.addEventListener('input', e => {
        const term = e.target.value.toLowerCase().trim();
        // ✅ Merr kartat dinamikisht në çdo input — sync.js mund t'i ketë shtuar pas init
        document.querySelectorAll('.cards-wrap .card').forEach(card => {
            const name = card.querySelector('.name')?.textContent.toLowerCase() || '';
            const location = card.querySelector('.location')?.textContent.toLowerCase() || '';
            const desc = card.querySelector('.desc')?.textContent.toLowerCase() || '';
            const match = name.includes(term) || location.includes(term) || desc.includes(term);
            if (match || term === '') {
                card.style.display = 'flex';
                card.style.opacity = '1';
            } else {
                card.style.opacity = '0';
                setTimeout(() => { card.style.display = 'none'; }, 300);
            }
        });
    });
}