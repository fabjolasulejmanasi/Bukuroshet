// forms.js
// Modalet bookingModal dhe adoptModal janë në _Layout.cshtml dhe dërgojnë
// te HomeController (server-side).
// Feedback form: Radio stars funksionojnë pa JS.
// Ky modul menaxhon vetëm: char count të textarea.

import { showToast } from './toast.js';

// ─── Feedback form — char count ───────────────────────────────────────────────
function initFeedbackForm() {
    const charCount = document.querySelector('.feedback-form small');
    const feedbackTextarea = document.querySelector('.feedback-form textarea');

    feedbackTextarea?.addEventListener('input', e => {
        const len = e.target.value.length;
        if (charCount) {
            charCount.textContent = `${len} / 500 karaktere`;
            charCount.style.color = len > 500 ? '#dc2626' : '#999';
        }
    });

    // Validim i lehtë para submit — forma dërgon te serveri
    document.querySelector('.feedback-form')?.addEventListener('submit', e => {
        const textarea = e.target.querySelector('textarea[name="Message"]');
        const ratingChecked = e.target.querySelector('input[name="Rating"]:checked');

        if (!ratingChecked) {
            e.preventDefault();
            showToast('Ju lutem zgjidhni një vlerësim me yje!', 'error');
            return;
        }
        if (!textarea?.value.trim()) {
            e.preventDefault();
            showToast('Ju lutem shkruani një përshtypje!', 'error');
            return;
        }
        if (textarea.value.length > 500) {
            e.preventDefault();
            showToast('Përshtypja nuk mund të jetë më shumë se 500 karaktere!', 'error');
            return;
        }
        // Lejo formën të dërgojë te HomeController/SubmitReview
    });
}

// ─── Eksporti kryesor ─────────────────────────────────────────────────────────
export function initForms() {
    initFeedbackForm();
}