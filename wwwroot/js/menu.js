// menu.js
import { openModal } from './modal.js';


// ✅ querySelector është BRENDA funksioneve — DOM nuk është gati kur importohet moduli
export function initHamburgerMenu() {
    const hamburger = document.querySelector('.hamburger');
    const menu = document.querySelector('.menu');
    if (!hamburger || !menu) return;

    hamburger.addEventListener('click', () => {
        menu.classList.toggle('active');
        hamburger.textContent = menu.classList.contains('active') ? '✕' : '☰';
    });

    document.addEventListener('click', e => {
        if (!menu.contains(e.target) && !hamburger.contains(e.target)) {
            menu.classList.remove('active');
            hamburger.textContent = '☰';
        }
    });
}

export function initResponsiveAuth() {
    const hamburger = document.querySelector('.hamburger');
    const menu = document.querySelector('.menu');
    const authButtons = document.querySelector('.auth-buttons');
    if (!authButtons || !menu || !hamburger) return;

    function moveAuthButtons() {
        if (window.innerWidth <= 480) {
            if (!menu.querySelector('.mobile-auth-buttons')) {
                const mobileDiv = document.createElement('div');
                mobileDiv.className = 'mobile-auth-buttons';
                // Klon të dhënat aktuale të auth-buttons (mund të jenë user-menu ose butona)
                mobileDiv.appendChild(authButtons.cloneNode(true));
                menu.appendChild(mobileDiv);

                // Lidh butonat vetëm nëse janë login/signup (jo user-menu)
                mobileDiv.querySelector('#loginBtn')?.addEventListener('click', () => {
                    openModal('loginModal');
                    menu.classList.remove('active');
                    hamburger.textContent = '☰';
                });
                mobileDiv.querySelector('#signupBtn')?.addEventListener('click', () => {
                    openModal('signupModal');
                    menu.classList.remove('active');
                    hamburger.textContent = '☰';
                });
                mobileDiv.querySelector('#logoutBtn')?.addEventListener('click', () => {
                    menu.classList.remove('active');
                    hamburger.textContent = '☰';
                });
            }
        } else {
            menu.querySelector('.mobile-auth-buttons')?.remove();
        }
    }

    window.addEventListener('resize', moveAuthButtons);
    moveAuthButtons(); // thirr menjëherë — DOMContentLoaded ka kaluar tashmë
}