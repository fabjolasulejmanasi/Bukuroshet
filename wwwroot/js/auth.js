// auth.js — lexon gjendjen e autentikimit nga DOM (server-side Identity)
// Formet e login/signup dërgojnë direkt te AccountController.
// Ky modul vetëm inicializon toggle-password dhe switch login↔signup.

import { openModal, closeModal } from './modal.js';

// ── Toggle password ───────────────────────────────────────────────────────────
function initTogglePassword() {
    document.querySelectorAll('.toggle-password').forEach(btn => {
        btn.addEventListener('click', () => {
            const input = document.getElementById(btn.dataset.target);
            if (!input) return;
            const isHidden = input.type === 'password';
            input.type = isHidden ? 'text' : 'password';
            const icon = btn.querySelector('i');
            if (icon) {
                icon.classList.toggle('fa-eye', !isHidden);
                icon.classList.toggle('fa-eye-slash', isHidden);
            }
        });
    });
}

// ── Ndërrimi login ↔ signup ───────────────────────────────────────────────────
function initAuthSwitchers() {
    document.getElementById('switchToSignup')?.addEventListener('click', e => {
        e.preventDefault();
        closeModal('loginModal');
        openModal('signupModal');
    });
    document.getElementById('switchToLogin')?.addEventListener('click', e => {
        e.preventDefault();
        closeModal('signupModal');
        openModal('loginModal');
    });
}

// ── Butonat Login / Sign Up në navbar ────────────────────────────────────────
function initNavAuthButtons() {
    document.getElementById('loginBtn')?.addEventListener('click', () => openModal('loginModal'));
    document.getElementById('signupBtn')?.addEventListener('click', () => openModal('signupModal'));
}

// ── INIT ──────────────────────────────────────────────────────────────────────
export function initAuthForms() {
    initTogglePassword();
    initAuthSwitchers();
    initNavAuthButtons();
}

// Eksporto updateNavbar si no-op (thirrur nga module të tjera — nuk duhet më)
export function updateNavbar() { }