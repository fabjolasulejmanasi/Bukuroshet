// nav.js
import { scrollToSection } from './scroll.js';

const navigationMap = {
    'Strehim': '.gjej-kujdestar',
    'Adoptim': '.kafshe-adoptim',
    'Veteriner': '.gjej-klinik',
    'Artikuj': '.kujdesi-kafsheve',
    'Vlerësime': '.review-text',
    'Kontakt': '.footer'
};

export function initNavi() {
    // Linket e menusë
    document.querySelectorAll('.menu a').forEach(link => {
        link.addEventListener('click', e => {
            e.preventDefault();
            const sectionSelector = navigationMap[link.textContent.trim()];
            if (sectionSelector) scrollToSection(sectionSelector);

            const menu = document.querySelector('.menu');
            const hamburger = document.querySelector('.hamburger');
            if (menu) menu.classList.remove('active');
            if (hamburger) hamburger.textContent = '☰';
        });
    });

    // ✅ Butoni "Kërko një kujdestar" në banner
    document.querySelector('.baner button')?.addEventListener('click', () => {
        scrollToSection('.gjej-kujdestar');
    });
}