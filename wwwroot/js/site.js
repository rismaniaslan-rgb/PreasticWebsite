// ============================================
// PREASTIC.IR — MAIN JAVASCRIPT
// ============================================

// ============================================
// 1. FADE-UP SCROLL ANIMATIONS
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
            }
        });
    }, { threshold: 0.15 });

    document.querySelectorAll('.fade-up').forEach(el => observer.observe(el));
});

// ============================================
// 2. NAVBAR SHRINK ON SCROLL
// ============================================
window.addEventListener('scroll', function () {
    const navbar = document.querySelector('.navbar');
    if (navbar) {
        if (window.scrollY > 50) {
            navbar.style.boxShadow = '0 8px 30px rgba(0,0,0,0.06)';
        } else {
            navbar.style.boxShadow = 'none';
        }
    }
});

// ============================================
// 3. PREMIUM VISUAL EFFECTS
// ============================================
document.addEventListener('DOMContentLoaded', function () {

    // --- 3A. CUSTOM CURSOR ---
    const dot = document.getElementById('cursorDot');
    const glow = document.getElementById('cursorGlow');

    if (dot && glow && window.innerWidth >= 992) {
        let mouseX = 0, mouseY = 0;
        let glowX = 0, glowY = 0;

        document.addEventListener('mousemove', function (e) {
            mouseX = e.clientX;
            mouseY = e.clientY;
            dot.style.left = mouseX + 'px';
            dot.style.top = mouseY + 'px';
        });

        function animateGlow() {
            glowX += (mouseX - glowX) * 0.15;
            glowY += (mouseY - glowY) * 0.15;
            glow.style.left = glowX + 'px';
            glow.style.top = glowY + 'px';
            requestAnimationFrame(animateGlow);
        }
        animateGlow();

        const hoverTargets = document.querySelectorAll('a, button, .btn, .card, .hover-lift');
        hoverTargets.forEach(el => {
            el.addEventListener('mouseenter', () => glow.classList.add('cursor-hover'));
            el.addEventListener('mouseleave', () => glow.classList.remove('cursor-hover'));
        });
    }

    // --- 3B. SCROLL PROGRESS BAR ---
    const progressBar = document.getElementById('scrollProgress');
    if (progressBar) {
        window.addEventListener('scroll', function () {
            const scrollTop = window.pageYOffset;
            const docHeight = document.documentElement.scrollHeight - window.innerHeight;
            const percent = docHeight > 0 ? (scrollTop / docHeight) * 100 : 0;
            progressBar.style.width = percent + '%';
        });
    }

    // --- 3C. STAGGERED SCROLL REVEAL ---
    const revealObserver = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('reveal-visible');
                revealObserver.unobserve(entry.target);
            }
        });
    }, { threshold: 0.12, rootMargin: '0px 0px -60px 0px' });

    document.querySelectorAll('.reveal').forEach(el => revealObserver.observe(el));

    // --- 3D. MAGNETIC BUTTONS ---
    document.querySelectorAll('.magnetic-btn').forEach(btn => {
        btn.addEventListener('mousemove', function (e) {
            const rect = btn.getBoundingClientRect();
            const x = e.clientX - rect.left - rect.width / 2;
            const y = e.clientY - rect.top - rect.height / 2;
            btn.style.transform = `translate(${x * 0.25}px, ${y * 0.35}px)`;
        });

        btn.addEventListener('mouseleave', function () {
            btn.style.transform = 'translate(0, 0)';
        });
    });

    // --- 3E. 3D TILT CARDS ---
    document.querySelectorAll('.tilt-card').forEach(card => {
        card.addEventListener('mousemove', function (e) {
            const rect = card.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            const centerX = rect.width / 2;
            const centerY = rect.height / 2;
            const rotateX = ((y - centerY) / centerY) * -6;
            const rotateY = ((x - centerX) / centerX) * 6;
            card.style.transform = `perspective(900px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) translateY(-6px)`;
        });

        card.addEventListener('mouseleave', function () {
            card.style.transform = 'perspective(900px) rotateX(0) rotateY(0) translateY(0)';
        });
    });
});

// ============================================
// 4. PASSWORD STRENGTH METER + SHOW/HIDE TOGGLE
// ============================================
document.addEventListener('DOMContentLoaded', function () {

    // ===== SHOW/HIDE TOGGLE =====
    document.querySelectorAll('.password-toggle').forEach(btn => {
        btn.addEventListener('click', function () {
            const targetId = this.getAttribute('data-target');
            const input = document.getElementById(targetId);
            const icon = this.querySelector('i');
            if (!input) return;

            if (input.type === 'password') {
                input.type = 'text';
                this.classList.add('active');
                icon.classList.remove('fa-eye');
                icon.classList.add('fa-eye-slash');
            } else {
                input.type = 'password';
                this.classList.remove('active');
                icon.classList.remove('fa-eye-slash');
                icon.classList.add('fa-eye');
            }
        });
    });

    // ===== STRENGTH METER =====
    function scorePassword(pwd) {
        if (!pwd) return 0;
        let score = 0;
        if (pwd.length >= 6) score++;
        if (pwd.length >= 10) score++;
        if (/[a-z]/.test(pwd) && /[A-Z]/.test(pwd)) score++;
        if (/\d/.test(pwd)) score++;
        if (/[^A-Za-z0-9]/.test(pwd)) score++;
        return Math.min(score, 4);
    }

    function labelFor(score) {
        switch (score) {
            case 0: return 'رمز عبور را وارد کنید';
            case 1: return 'ضعیف';
            case 2: return 'متوسط';
            case 3: return 'خوب';
            case 4: return 'بسیار قوی';
        }
        return '';
    }

    document.querySelectorAll('input[data-password-strength]').forEach(input => {
        const meter = document.getElementById(input.getAttribute('data-password-strength'));
        if (!meter) return;

        const label = meter.querySelector('.password-strength-label');

        input.addEventListener('input', function () {
            const score = scorePassword(this.value);
            meter.setAttribute('data-score', score);
            if (label) label.textContent = labelFor(score);
        });
    });
});

// ============================================
// 5. EMAIL VERIFICATION MODAL
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('emailVerifyModal');
    if (!modal) return;

    const backdrop = modal.querySelector('.evm-backdrop');
    const closeBtn = document.getElementById('evmClose');
    const stepSend = document.getElementById('evmStepSend');
    const stepVerify = document.getElementById('evmStepVerify');
    const sendBtn = document.getElementById('evmSendBtn');
    const verifyBtn = document.getElementById('evmVerifyBtn');
    const resendBtn = document.getElementById('evmResendBtn');
    const msgBox = document.getElementById('evmMessage');
    const codeBoxes = modal.querySelectorAll('.evm-code-box');
    const subtitle = document.getElementById('evmSubtitle');
    const title = document.getElementById('evmTitle');

    function openModal() {
        modal.classList.add('active');
        modal.setAttribute('aria-hidden', 'false');
        document.body.style.overflow = 'hidden';
        resetModal();
    }

    function closeModal() {
        modal.classList.remove('active');
        modal.setAttribute('aria-hidden', 'true');
        document.body.style.overflow = '';
    }

    function resetModal() {
        stepSend.style.display = 'block';
        stepVerify.style.display = 'none';
        msgBox.style.display = 'none';
        msgBox.textContent = '';
        subtitle.textContent = 'برای تایید ایمیل خود، روی دکمه زیر کلیک کنید تا کد ۶ رقمی به شما ارسال شود.';
        title.textContent = 'تایید ایمیل';
        sendBtn.disabled = false;
        sendBtn.innerHTML = '<i class="fas fa-paper-plane me-2"></i>ارسال کد تایید';
        codeBoxes.forEach(b => b.value = '');
    }

    function showMessage(text, type) {
        msgBox.className = 'evm-message ' + type;
        msgBox.textContent = text;
        msgBox.style.display = 'block';
    }

    // ===== Open triggers =====
    document.querySelectorAll('[data-verify-email]').forEach(el => {
        el.addEventListener('click', function (e) {
            e.preventDefault();
            openModal();
        });
    });

    // ===== Close =====
    closeBtn.addEventListener('click', closeModal);
    backdrop.addEventListener('click', closeModal);
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && modal.classList.contains('active')) closeModal();
    });

    // ===== Send code =====
    sendBtn.addEventListener('click', async function () {
        sendBtn.disabled = true;
        sendBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>در حال ارسال...';

        try {
            const res = await fetch('/VerifyEmail?handler=SendCode', {
                method: 'POST',
                headers: { 'RequestVerificationToken': getToken() }
            });
            const data = await res.json();

            if (data.success) {
                stepSend.style.display = 'none';
                stepVerify.style.display = 'block';
                subtitle.textContent = 'کد ۶ رقمی به ایمیل شما ارسال شد. لطفاً آن را وارد کنید.';
                title.textContent = 'کد تایید را وارد کنید';
                showMessage(data.message, 'success');
                codeBoxes[0].focus();
            } else {
                showMessage(data.message, 'error');
                sendBtn.disabled = false;
                sendBtn.innerHTML = '<i class="fas fa-paper-plane me-2"></i>ارسال کد تایید';
            }
        } catch (err) {
            showMessage('خطا در ارتباط با سرور.', 'error');
            sendBtn.disabled = false;
            sendBtn.innerHTML = '<i class="fas fa-paper-plane me-2"></i>ارسال کد تایید';
        }
    });

    // ===== Resend =====
    resendBtn.addEventListener('click', function () {
        resetModal();
    });

    // ===== Verify code =====
    verifyBtn.addEventListener('click', async function () {
        const code = Array.from(codeBoxes).map(b => b.value).join('');

        if (code.length !== 6) {
            showMessage('لطفاً کد ۶ رقمی را کامل وارد کنید.', 'error');
            return;
        }

        verifyBtn.disabled = true;
        verifyBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>در حال بررسی...';

        try {
            const res = await fetch('/VerifyEmail?handler=VerifyCode', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': getToken()
                },
                body: JSON.stringify({ code: code })
            });
            const data = await res.json();

            if (data.success) {
                showMessage(data.message, 'success');
                document.querySelectorAll('[data-verify-email]').forEach(el => {
                    el.classList.add('verified');
                    el.removeAttribute('data-verify-email');
                    el.innerHTML = '<i class="fas fa-check-circle"></i>تایید شده';
                });
                setTimeout(() => window.location.reload(), 1500);
            } else {
                showMessage(data.message, 'error');
                verifyBtn.disabled = false;
                verifyBtn.innerHTML = '<i class="fas fa-check me-2"></i>تایید کد';
            }
        } catch (err) {
            showMessage('خطا در ارتباط با سرور.', 'error');
            verifyBtn.disabled = false;
            verifyBtn.innerHTML = '<i class="fas fa-check me-2"></i>تایید کد';
        }
    });

    // ===== Code box navigation =====
    codeBoxes.forEach((box, i) => {
        box.addEventListener('input', function () {
            this.value = this.value.replace(/[^0-9]/g, '');
            if (this.value && i < codeBoxes.length - 1) codeBoxes[i + 1].focus();
        });

        box.addEventListener('keydown', function (e) {
            if (e.key === 'Backspace' && !this.value && i > 0) codeBoxes[i - 1].focus();
        });

        box.addEventListener('paste', function (e) {
            e.preventDefault();
            const paste = (e.clipboardData.getData('text') || '').replace(/[^0-9]/g, '').slice(0, 6);
            paste.split('').forEach((ch, idx) => {
                if (codeBoxes[idx]) codeBoxes[idx].value = ch;
            });
            const next = Math.min(paste.length, codeBoxes.length - 1);
            codeBoxes[next].focus();
        });
    });

    // ===== CSRF token helper =====
    function getToken() {
        const hiddenForm = document.querySelector('#__AjaxAntiForgeryForm input[name="__RequestVerificationToken"]');
        if (hiddenForm) return hiddenForm.value;

        const input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : '';
    }
});

// ============================================
// 6. CAPTCHA REFRESH
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const refreshBtn = document.getElementById('captchaRefresh');
    const questionEl = document.getElementById('captchaQuestion');
    const idInput = document.getElementById('captchaId');
    const answerInput = document.getElementById('captchaAnswer');
    if (!refreshBtn || !questionEl || !idInput) return;

    refreshBtn.addEventListener('click', async function () {
        refreshBtn.disabled = true;
        const icon = refreshBtn.querySelector('i');
        if (icon) icon.classList.add('fa-spin');

        try {
            const res = await fetch('/Captcha?handler=Refresh', {
                method: 'GET',
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const data = await res.json();
            questionEl.textContent = data.question;
            idInput.value = data.id;
            if (answerInput) {
                answerInput.value = '';
                answerInput.focus();
            }
        } catch (err) {
            console.error('Captcha refresh failed', err);
        } finally {
            refreshBtn.disabled = false;
            if (icon) icon.classList.remove('fa-spin');
        }
    });
});

// ============================================
// 7. INSTANT PRICE CALCULATOR (Dimension-based)
// ============================================
document.addEventListener('DOMContentLoaded', function () {

    const picker = document.getElementById('materialPicker');
    if (!picker) return;

    const dataEl = document.getElementById('priceData');
    if (!dataEl) return;

    let prices;
    try { prices = JSON.parse(dataEl.textContent); }
    catch (e) { console.error('Price data invalid', e); return; }

    const GRAMS_PER_CM3 = 0.375;
    const CM3_PER_HOUR = 40;

    const dimLength = document.getElementById('dimLength');
    const dimWidth = document.getElementById('dimWidth');
    const dimHeight = document.getElementById('dimHeight');
    const weightInput = document.getElementById('weightInput');
    const qtyInput = document.getElementById('qtyInput');
    const volumeValue = document.getElementById('volumeValue');
    const weightHintValue = document.getElementById('weightHintValue');
    const amountEl = document.getElementById('priceAmount');
    const resultBox = document.getElementById('priceResultBox');
    const estimateBtn = document.getElementById('estimateBtn');

    let currentMaterial = 'PLA';

    function formatNumber(n) {
        return Math.round(n).toLocaleString('fa-IR');
    }

    function getVolume() {
        const L = parseFloat(dimLength.value) || 0;
        const W = parseFloat(dimWidth.value) || 0;
        const H = parseFloat(dimHeight.value) || 0;
        return L * W * H;
    }

    function calculate() {
        const material = prices[currentMaterial];
        if (!material) return 0;

        const volume = getVolume();
        const weight = Math.max(1, parseFloat(weightInput.value) || 0);
        const qty = Math.max(1, parseInt(qtyInput.value) || 1);

        const materialBase = (weight / 1000) * material.pricePerKg;
        const materialMarkup = materialBase * (1 + (prices.markup || 0) / 100);

        const estTime = Math.max(0.5, volume / CM3_PER_HOUR);
        const timeCost = estTime * (prices.hourlyRate || 0);

        const perItem = materialMarkup + timeCost;
        const setupFee = material.setupFee || 0;
        const total = (perItem * qty) + setupFee;

        return total;
    }

    function update() {
        const volume = getVolume();
        volumeValue.textContent = 'حجم: ' + formatNumber(volume) + ' cm³';

        const estTime = volume > 0 ? (volume / CM3_PER_HOUR) : 0;
        weightHintValue.textContent = estTime > 0
            ? 'زمان تخمینی: ' + formatNumber(estTime) + ' ساعت'
            : '—';

        const total = calculate();
        amountEl.textContent = formatNumber(total);

        resultBox.classList.add('pulse');
        setTimeout(() => resultBox.classList.remove('pulse'), 200);
    }

    picker.querySelectorAll('.material-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            picker.querySelectorAll('.material-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            currentMaterial = this.getAttribute('data-material');
            update();
        });
    });

    [dimLength, dimWidth, dimHeight].forEach(el => {
        el.addEventListener('input', update);
    });

    weightInput.addEventListener('input', update);

    estimateBtn.addEventListener('click', function () {
        const volume = getVolume();
        if (volume <= 0) {
            weightInput.value = 0;
            update();
            return;
        }

        const estimated = Math.max(1, Math.round(volume * GRAMS_PER_CM3));
        weightInput.value = estimated;

        estimateBtn.classList.add('done');
        setTimeout(() => estimateBtn.classList.remove('done'), 600);

        update();
    });

    document.querySelectorAll('.qty-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            const action = this.getAttribute('data-action');
            let val = parseInt(qtyInput.value) || 1;

            if (action === 'inc') val = Math.min(999, val + 1);
            if (action === 'dec') val = Math.max(1, val - 1);

            qtyInput.value = val;
            update();
        });
    });

    qtyInput.addEventListener('input', function () {
        let val = parseInt(this.value) || 1;
        if (val < 1) val = 1;
        if (val > 999) val = 999;
        this.value = val;
        update();
    });

    update();
});

// ============================================
// 8. UPLOAD LOADING OVERLAY (AUTO-DETECT VERSION)
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const overlay = document.getElementById('uploadOverlay');
    if (!overlay) return;

    // Auto-detect forms: any POST form that uploads files
    const forms = document.querySelectorAll('form[method="post"][enctype*="multipart"]');

    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            // Respect native validation — if it failed, do nothing
            if (e.defaultPrevented) return;

            overlay.classList.add('active');
            overlay.setAttribute('aria-hidden', 'false');

            // Prevent double-click via pointer-events (safe — doesn't cancel submit)
            setTimeout(() => {
                form.style.pointerEvents = 'none';
            }, 50);

            // Safety net: auto-hide after 60s
            setTimeout(() => {
                overlay.classList.remove('active');
                overlay.setAttribute('aria-hidden', 'true');
                form.style.pointerEvents = '';
            }, 60000);
        });
    });
});

// ============================================
// 9. SMOOTH SCROLL TO SERVICE DETAILS
// ============================================
function scrollToService(sectionId) {
    var element = document.getElementById(sectionId);
    if (element) {
        var navbarHeight = document.querySelector('.navbar')?.offsetHeight || 80;
        var targetPosition = element.getBoundingClientRect().top + window.pageYOffset - navbarHeight - 20;
        window.scrollTo({
            top: targetPosition,
            behavior: 'smooth'
        });
    }
}

// ============================================
// 10. PREMIUM NAVBAR — Scroll & Active State
// ============================================
document.addEventListener('DOMContentLoaded', function () {

    // Shrink navbar on scroll
    const nav = document.getElementById('mainNav');
    if (nav) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 40) {
                nav.classList.add('scrolled');
            } else {
                nav.classList.remove('scrolled');
            }
        });
    }

    // Highlight active nav pill
    const currentPath = window.location.pathname.toLowerCase().replace(/\/$/, '') || '/';
    const pills = document.querySelectorAll('.nav-pill');

    pills.forEach(pill => {
        const linkPath = (pill.getAttribute('href') || '').toLowerCase().replace(/\/$/, '') || '/';

        if (currentPath === linkPath || (linkPath !== '/' && currentPath.startsWith(linkPath))) {
            pill.classList.add('nav-pill-active');
        }
    });
});