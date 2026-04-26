export function initFavorites() {
    const favoriteButtons = document.querySelectorAll('.fav');

    favoriteButtons.forEach(btn => {
        btn.addEventListener('click', e => {
            e.preventDefault();
            btn.classList.toggle('active');
            btn.style.transform = 'scale(1.3)';
            setTimeout(() => btn.style.transform = 'scale(1)', 200);

            const card = btn.closest('.card-adopt');
            const petName = card?.querySelector('.name')?.textContent;
            if (!petName) return;

            let favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
            if (btn.classList.contains('active')) {
                if (!favorites.includes(petName)) favorites.push(petName);
            } else {
                favorites = favorites.filter(name => name !== petName);
            }
            localStorage.setItem('favorites', JSON.stringify(favorites));
        });
    });

    // Load favorites on page load

    const favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
    document.querySelectorAll('.card-adopt').forEach(card => {
        const petName = card.querySelector('.name')?.textContent;
        const favBtn = card.querySelector('.fav');
        if (petName && favorites.includes(petName) && favBtn) favBtn.classList.add('active');
    });

}