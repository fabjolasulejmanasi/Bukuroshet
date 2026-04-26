// modal.js — PA NDRYSHIME (funksionon mirë)
export function openModal(modalId, cardData = {}) {
    const modal = document.getElementById(modalId);
    if (!modal) return;
    modal.style.display = 'flex';
    document.body.style.overflow = 'hidden';
    if (cardData.name) {
        const nameInput = modal.querySelector('input[name="petName"]');
        if (nameInput) nameInput.value = cardData.name;
    }
}

export function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (!modal) return;
    modal.style.display = 'none';
    document.body.style.overflow = 'auto';
}

// Mbyll modalet statike (login, signup).
// bookingModal/adoptModal injektohen nga forms.js me listeners e tyre.
export function initModalClose() {
    document.querySelectorAll('.modal-close').forEach(btn => {
        btn.addEventListener('click', e => {
            const modal = e.target.closest('.modal');
            if (modal) closeModal(modal.id);
        });
    });
    ['loginModal', 'signupModal'].forEach(id => {
        document.getElementById(id)?.addEventListener('click', e => {
            if (e.target.id === id) closeModal(id);
        });
    });
}