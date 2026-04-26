// sync.js — lexon nga DB përmes API dhe shfaq kartat

const LIMIT_CARETAKERS = 3;
const LIMIT_ANIMALS = 3;

// ── Ndërtimi i kartës së kujdestarit ─────────────────────────────────────────
function buildCaretakerCard(c, idx) {
    const img = c.imagePath || '/images/placeholder-caretaker.jpg';
    const avatar = c.avatarPath || `https://ui-avatars.com/api/?name=${encodeURIComponent(c.name)}&background=7b4bc4&color=fff`;
    const tags = (c.animalTags || '').split(',').filter(t => t.trim()).map(t => `<li>${t.trim()}</li>`).join('');

    const article = document.createElement('article');
    article.className = 'card';
    article.dataset.name = c.name.toLowerCase();
    article.dataset.city = c.city.toLowerCase();
    article.innerHTML = `
        <div class="card-media">
            <img src="${img}" alt="${c.name}" loading="lazy">
            <span class="badge">✓ Verified</span>
        </div>
        <div class="card-body">
            <div class="card-meta">
                <img class="avatar" src="${avatar}" alt="${c.name}">
                <div class="who">
                    <h3 class="name">${c.name}</h3>
                    <p class="location">${c.city}</p>
                </div>
            </div>
            <div class="rating-card">
                <span class="star-card">★</span>
                <span class="score-card">${Number(c.rating).toFixed(1)}</span>
            </div>
            <p class="desc">${c.description || ''}</p>
            <ul class="tags">${tags}</ul>
        </div>
        <div class="card-footer">
            <div class="price">
                <span class="dollar">$</span>
                <span class="amount">${c.pricePerDay}</span>
                <small>/dita</small>
            </div>
            <button class="btn" onclick="openBookingModal(${c.id},'${c.name}')">Rezervo</button>
        </div>`;
    return article;
}

// ── Ndërtimi i kartës së kafshës ──────────────────────────────────────────────
function buildAnimalCard(a) {
    const img = a.imagePath || '/images/placeholder-animal.jpg';

    const isFemale = a.gender?.toLowerCase() === 'femër' || a.gender?.toLowerCase() === 'femer';
    const genderIcon = isFemale ? 'fa-venus' : 'fa-mars';
    const genderClass = isFemale ? 'badge-gender-femer' : 'badge-gender-mashkull';
    const desc = a.description ? `<p class="pershkrimi">${a.description}</p>` : '';

    const article = document.createElement('article');
    article.className = 'card-adopt';
    article.innerHTML = `
        <div class="card-photo">
            <img src="${img}" alt="${a.name}" loading="lazy">
            <span class="fav"></span>
        </div>
        <div class="card-body">
            <div class="kush">
                <h3 class="name">${a.name}</h3>
                <div class="adopt-badges">
                    <span class="adopt-badge badge-breed">
                        <i class="fa-solid fa-paw"></i> ${a.breed}
                    </span>
                    <span class="adopt-badge badge-age">
                        <i class="fa-regular fa-calendar"></i> ${a.age}
                    </span>
                    <span class="adopt-badge ${genderClass}">
                        <i class="fa-solid ${genderIcon}"></i> ${a.gender}
                    </span>
                </div>
                ${desc}
                <input type="button" value="Adopto ${a.name}"
                       onclick="openAdoptModal(${a.id},'${a.name}')">
            </div>
        </div>`;
    return article;
}

// ── Mesazh bosh ───────────────────────────────────────────────────────────────
function emptyMsg(text, icon = 'fa-box-open') {
    const div = document.createElement('div');
    div.style.cssText = 'grid-column:1/-1;text-align:center;padding:48px 20px;color:#888;font-size:1rem;';
    div.innerHTML = `<i class="fa-solid ${icon}" style="font-size:2.5rem;display:block;margin-bottom:14px;opacity:0.3;"></i>${text}`;
    return div;
}

// ── Show More / Less ──────────────────────────────────────────────────────────
function applyShowMore(wrap, cards, limit, btnId, label) {
    document.getElementById(btnId)?.remove();
    if (cards.length <= limit) return;

    const hidden = cards.slice(limit);
    hidden.forEach(c => {
        c.style.display = 'none';
        c.style.opacity = '0';
        c.style.transform = 'translateY(20px)';
        c.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
    });

    const btn = document.createElement('button');
    btn.id = btnId;
    btn.className = 'show-more-btn';
    btn.dataset.expanded = 'false';
    btn.innerHTML = `Shiko edhe ${hidden.length} ${label} <span class="arrow">↓</span>`;
    wrap.parentNode.insertBefore(btn, wrap.nextSibling);

    btn.addEventListener('click', () => {
        const expanded = btn.dataset.expanded === 'true';
        if (!expanded) {
            hidden.forEach((c, i) => setTimeout(() => {
                c.style.display = 'flex';
                requestAnimationFrame(() => { c.style.opacity = '1'; c.style.transform = 'translateY(0)'; });
            }, i * 80));
            btn.innerHTML = `Shiko më pak <span class="arrow">↑</span>`;
            btn.dataset.expanded = 'true';
        } else {
            hidden.forEach(c => {
                c.style.opacity = '0'; c.style.transform = 'translateY(20px)';
                setTimeout(() => c.style.display = 'none', 350);
            });
            btn.innerHTML = `Shiko edhe ${hidden.length} ${label} <span class="arrow">↓</span>`;
            btn.dataset.expanded = 'false';
            wrap.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
}

// ── SYNC KRYESOR — merr të dhënat nga API ────────────────────────────────────
export async function syncFromAdmin() {

    // ── Kujdestarët ───────────────────────────────────────────────────────────
    const caretakersWrap = document.querySelector('.cards-wrap');
    if (caretakersWrap) {
        caretakersWrap.innerHTML = '';
        document.getElementById('showMoreCaretakersBtn')?.remove();

        try {
            const res = await fetch('/api/caretakers');
            const list = await res.json();

            if (!list.length) {
                caretakersWrap.appendChild(emptyMsg('Nuk ka kujdestarë momentalisht.', 'fa-user-nurse'));
            } else {
                const cards = list.map((c, i) => {
                    const card = buildCaretakerCard(c, i);
                    caretakersWrap.appendChild(card);
                    return card;
                });
                applyShowMore(caretakersWrap, cards, LIMIT_CARETAKERS, 'showMoreCaretakersBtn', 'kujdestarë');
            }
        } catch {
            caretakersWrap.appendChild(emptyMsg('Gabim në ngarkimin e kujdestarëve.', 'fa-circle-exclamation'));
        }
    }

    // ── Kafshët ───────────────────────────────────────────────────────────────
    const animalsWrap = document.querySelector('.card-adoption');
    if (animalsWrap) {
        animalsWrap.innerHTML = '';
        document.getElementById('showMoreAnimalsBtn')?.remove();

        try {
            const res = await fetch('/api/animals');
            const list = await res.json();

            if (!list.length) {
                animalsWrap.appendChild(emptyMsg('Të gjitha kafshët janë adoptuar! 🎉', 'fa-paw'));
            } else {
                const cards = list.map(a => {
                    const card = buildAnimalCard(a);
                    animalsWrap.appendChild(card);
                    return card;
                });
                applyShowMore(animalsWrap, cards, LIMIT_ANIMALS, 'showMoreAnimalsBtn', 'kafshë');
            }
        } catch {
            animalsWrap.appendChild(emptyMsg('Gabim në ngarkimin e kafshëve.', 'fa-circle-exclamation'));
        }
    }
}