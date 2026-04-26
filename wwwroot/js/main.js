// main.js
import { initModalClose } from './modal.js';
import { initAuthForms } from './auth.js';
import { initHamburgerMenu, initResponsiveAuth } from './menu.js';
import { initForms } from './forms.js';
import { initAnimalFilter } from './filter.js';
import { initFavorites } from './favorites.js';
import { initSearch } from './search.js';
import { initScrollAnimations } from './scroll.js';
import { initNavi } from './nav.js';
import { initReviews } from './reviews.js';
import { syncFromAdmin } from './sync.js';

document.addEventListener('DOMContentLoaded', async () => {
    // 1. Sync kujdestarët dhe kafshët nga API
    await syncFromAdmin();

    // 2. Init të gjitha modulet
    initModalClose();
    initAuthForms();
    initHamburgerMenu();
    initResponsiveAuth();
    initForms();
    initAnimalFilter();
    initFavorites();
    initSearch();
    initScrollAnimations();
    initNavi();
    initReviews(); // punon mbi kartat e Razor-it — pa async
});