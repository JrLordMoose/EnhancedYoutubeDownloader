// Enhanced YouTube Downloader - Landing Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    // Smooth scroll for navigation links
    const navLinks = document.querySelectorAll('a[href^="#"]');
    navLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
            const targetId = this.getAttribute('href');
            if (targetId === '#') return;

            const targetElement = document.querySelector(targetId);
            if (targetElement) {
                const headerOffset = 80;
                const elementPosition = targetElement.getBoundingClientRect().top;
                const offsetPosition = elementPosition + window.pageYOffset - headerOffset;

                window.scrollTo({
                    top: offsetPosition,
                    behavior: 'smooth'
                });
            }
        });
    });

    // Add active class to nav links on scroll
    const sections = document.querySelectorAll('section[id]');
    window.addEventListener('scroll', debounce(highlightNav, 100));

    function highlightNav() {
        const scrollY = window.pageYOffset;

        sections.forEach(section => {
            const sectionHeight = section.offsetHeight;
            const sectionTop = section.offsetTop - 100;
            const sectionId = section.getAttribute('id');
            const navLink = document.querySelector(`.nav-links a[href="#${sectionId}"]`);

            if (navLink && scrollY > sectionTop && scrollY <= sectionTop + sectionHeight) {
                document.querySelectorAll('.nav-links a').forEach(link => {
                    link.classList.remove('active');
                });
                navLink.classList.add('active');
            }
        });
    }

    // Animate elements on scroll
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver(function(entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('fade-in');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    // Observe elements for animation
    const animateElements = document.querySelectorAll('.feature-card, .screenshot-card, .step, .tech-item');
    animateElements.forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(20px)';
        el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(el);
    });

    // Add CSS class for fade-in animation
    const style = document.createElement('style');
    style.textContent = `
        .fade-in {
            opacity: 1 !important;
            transform: translateY(0) !important;
        }
    `;
    document.head.appendChild(style);

    // Download button click tracking (optional - for analytics)
    const downloadButtons = document.querySelectorAll('a[href*="releases/download"]');
    downloadButtons.forEach(button => {
        button.addEventListener('click', function() {
            // Add analytics tracking here if needed
        });
    });

    // Lazy load images
    if ('loading' in HTMLImageElement.prototype) {
        const images = document.querySelectorAll('img[loading="lazy"]');
        images.forEach(img => {
            img.src = img.src;
        });
    } else {
        // Fallback for browsers that don't support lazy loading
        const script = document.createElement('script');
        script.src = 'https://cdnjs.cloudflare.com/ajax/libs/lazysizes/5.3.2/lazysizes.min.js';
        document.body.appendChild(script);
    }

    // Hamburger menu toggle
    const navToggle = document.querySelector('.nav-toggle');
    const navMenu = document.querySelector('.nav-links');
    const nav = document.querySelector('.nav');
    if (navToggle && navMenu) {
        // Toggle menu function
        let menuToggling = false;
        function toggleMenu(e) {
            if (menuToggling) return; // Prevent double-firing
            menuToggling = true;
            e.preventDefault();
            e.stopPropagation();
            const isActive = navMenu.classList.toggle('active');
            navToggle.classList.toggle('active');
            navToggle.setAttribute('aria-expanded', isActive);
            setTimeout(() => { menuToggling = false; }, 300); // Reset after animation
        }

        // Click works for mouse, touch and keyboard (touch-only listeners broke mouse clicks on touchscreen laptops)
        navToggle.addEventListener('click', toggleMenu);

        // Close menu when clicking outside (with delay to prevent immediate close)
        document.addEventListener('click', function(e) {
            // Ignore clicks on the toggle button itself
            if (navToggle.contains(e.target)) {
                return;
            }
            if (!nav.contains(e.target) && navMenu.classList.contains('active')) {
                navMenu.classList.remove('active');
                navToggle.classList.remove('active');
                navToggle.setAttribute('aria-expanded', 'false');
            }
        });

        // Close menu when clicking a nav link
        navMenu.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', function() {
                navMenu.classList.remove('active');
                navToggle.classList.remove('active');
                navToggle.setAttribute('aria-expanded', 'false');
            });
        });

        // Close menu on Escape key
        document.addEventListener('keydown', function(e) {
            if (e.key === 'Escape' && navMenu.classList.contains('active')) {
                navMenu.classList.remove('active');
                navToggle.classList.remove('active');
                navToggle.setAttribute('aria-expanded', 'false');
            }
        });
    }

    // Debounce function for performance
    function debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

    // Add keyboard navigation support
    document.addEventListener('keydown', function(e) {
        // Escape key to close any modals (future feature)
        if (e.key === 'Escape') {
            // Close modal logic here
        }
    });

    // Performance optimization: Preload important images
    const preloadImages = [
        'images/ytd-main-app-screenshot(1).png'
    ];

    preloadImages.forEach(src => {
        const link = document.createElement('link');
        link.rel = 'preload';
        link.as = 'image';
        link.href = src;
        document.head.appendChild(link);
    });

    // FAQ Accordion functionality
    const faqQuestions = document.querySelectorAll('.faq-question');
    faqQuestions.forEach(button => {
        button.addEventListener('click', function() {
            const isExpanded = this.getAttribute('aria-expanded') === 'true';
            const answer = this.nextElementSibling;

            // Close all other FAQs
            faqQuestions.forEach(otherButton => {
                if (otherButton !== this) {
                    otherButton.setAttribute('aria-expanded', 'false');
                    otherButton.nextElementSibling.classList.remove('active');
                }
            });

            // Toggle current FAQ
            this.setAttribute('aria-expanded', !isExpanded);
            answer.classList.toggle('active');
        });

        // Keyboard accessibility
        button.addEventListener('keydown', function(e) {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                this.click();
            }
        });
    });

    // Observe FAQ items for animation
    const faqItems = document.querySelectorAll('.faq-item');
    faqItems.forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(20px)';
        el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(el);
    });

    // Log page load time (for debugging)
    window.addEventListener('load', function() {
        const loadTime = window.performance.timing.domContentLoadedEventEnd -
                        window.performance.timing.navigationStart;
    });

    // Initialize
});


// "Learn more for [system]" pop-up: one dialog, two guides (Help Center for everyone, GitHub for technical users)
(function () {
    var dialog = document.getElementById('guide-dialog');
    if (!dialog) return;
    var HC = 'https://whimsical-shock-d5d.notion.site/';
    var GH = 'https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/';
    var TECH = 'Commands, file locations and building from source. On GitHub.';
    var guides = {
        windows: { title: 'Windows guides', easy: HC + 'Install-on-Windows-432eeb9638a081588b38c38b1aa934e6', tech: GH + 'guides/windows.md',
                   techDesc: 'Silent install, file locations, cleanup and building from source. On GitHub.' },
        mac: { title: 'Mac guides', easy: HC + 'Install-on-Mac-432eeb9638a0813fbe51d80f8b6d854d', tech: GH + 'guides/macos.md', techDesc: TECH },
        linux: { title: 'Linux guides', easy: HC + 'Install-on-Linux-432eeb9638a0815cbcf3c4499072c5d6', tech: GH + 'guides/linux.md', techDesc: TECH },
        web: { title: 'Web app guides', easy: HC + 'Use-the-web-app-on-your-phone-432eeb9638a081749996e7fb047bc083', tech: GH + 'guides/web.md',
               techDesc: 'Supported sites, limits explained, privacy and running your own copy. On GitHub.' }
    };
    var title = dialog.querySelector('#guide-dialog-title');
    var easy = dialog.querySelector('[data-guide-link="easy"]');
    var tech = dialog.querySelector('[data-guide-link="tech"]');
    var techDesc = dialog.querySelector('[data-guide-tech-desc]');
    var opener = null;

    function close() {
        if (dialog.open) dialog.close();
    }
    document.querySelectorAll('[data-guide]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var g = guides[btn.getAttribute('data-guide')];
            if (!g) return;
            title.textContent = g.title;
            easy.href = g.easy;
            tech.href = g.tech;
            techDesc.textContent = g.techDesc;
            opener = btn;
            if (typeof dialog.showModal === 'function') dialog.showModal();
            else window.open(g.easy, '_blank', 'noopener');
        });
    });
    dialog.querySelector('.guide-dialog-close').addEventListener('click', close);
    // A tap on the dimmed backdrop (outside the inner panel) closes it
    dialog.addEventListener('click', function (e) {
        if (e.target === dialog) close();
    });
    // Choosing a guide opens it in a new tab and closes the pop-up
    [easy, tech].forEach(function (a) { a.addEventListener('click', function () { setTimeout(close, 0); }); });
    dialog.addEventListener('close', function () {
        if (opener) opener.focus();
    });
})();
