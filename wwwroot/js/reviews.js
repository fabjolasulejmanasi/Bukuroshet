// reviews.js — shfaq reviews nga DB (renderuar nga Razor) + Show More/Less

const INITIAL_LIMIT = 4;

// ── Ndihmuese ─────────────────────────────────────────────────────────────────
export function starsHTML(count) {
    return '★'.repeat(count) + '☆'.repeat(5 - count);
}

// ── Butoni Show More / Less ───────────────────────────────────────────────────
function renderShowMoreBtn(container, hiddenCards) {
    document.getElementById('showMoreReviewsBtn')?.remove();
    if (hiddenCards.length === 0) return;

    const btn = document.createElement('button');
    btn.id = 'showMoreReviewsBtn';
    btn.className = 'show-more-btn';
    btn.innerHTML = `Shfaq me shume <span class="arrow">↓</span>`;
    btn.dataset.expanded = 'false';

    container.parentNode.insertBefore(btn, container.nextSibling);

    btn.addEventListener('click', () => {
        const expanded = btn.dataset.expanded === 'true';
        if (!expanded) {
            hiddenCards.forEach((card, i) => {
                setTimeout(() => {
                    card.style.display = 'block';
                    requestAnimationFrame(() => {
                        card.style.opacity = '1';
                        card.style.transform = 'translateY(0)';
                    });
                }, i * 80);
            });
            btn.innerHTML = 'Shfaq më pak <span class="arrow">↑</span>';
            btn.dataset.expanded = 'true';
        } else {
            hiddenCards.forEach(card => {
                card.style.opacity = '0';
                card.style.transform = 'translateY(16px)';
                setTimeout(() => card.style.display = 'none', 300);
            });
            btn.innerHTML = `Shfaq me shume <span class="arrow">↓</span>`;
            btn.dataset.expanded = 'false';
            container.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
}

// ── INIT — punon mbi kartat e renderuara nga Razor (server-side) ──────────────
// NUK pastron container-in, NUK lexon nga localStorage.
// Thjesht shton Show More/Less mbi kartat ekzistuese të DB.
export async function initReviews() {
    const container = document.querySelector('.reviews-container');
    if (!container) return;

    // Merr kartat ekzistuese të renderuara nga Razor
    const existing = Array.from(container.querySelectorAll('.review-card'));

    if (existing.length === 0) return;

    // Fshih kartat pas limitit
    const hiddenCards = existing.slice(INITIAL_LIMIT);
    hiddenCards.forEach(card => {
        card.style.display = 'none';
        card.style.opacity = '0';
        card.style.transform = 'translateY(16px)';
        card.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
    });

    renderShowMoreBtn(container, hiddenCards);
}

// ── Eksporto addNewReview si no-op (faqja reload-on pas submit) ───────────────
export function addNewReview() { }
export function saveFeedback() { }
export function createReviewCard() { }