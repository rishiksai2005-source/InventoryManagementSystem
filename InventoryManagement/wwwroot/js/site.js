/**
 * StockFlow IMS — Main JS
 * Handles: dark mode, panels, search, animations
 */

document.addEventListener('DOMContentLoaded', function () {

    // ── Helpers ───────────────────────────────────────────────────────────────
    function $(id) { return document.getElementById(id); }

    function openPanel(panelId) {
        closeAllPanels();
        var panel = $(panelId);
        var overlay = $('panelOverlay');
        if (panel)   panel.classList.add('open');
        if (overlay) overlay.classList.add('open');
    }

    function closeAllPanels() {
        document.querySelectorAll('.side-panel').forEach(function (p) {
            p.classList.remove('open');
        });
        var overlay = $('panelOverlay');
        if (overlay) overlay.classList.remove('open');
    }

    // ── Dark / Light Mode ─────────────────────────────────────────────────────
    var html        = document.documentElement;
    var savedTheme  = localStorage.getItem('sf-theme') || 'light';
    html.setAttribute('data-theme', savedTheme);

    function applyTheme(theme) {
        html.setAttribute('data-theme', theme);
        localStorage.setItem('sf-theme', theme);
        var topbarBtn    = $('themeToggle');
        var settingsChk  = $('darkModeToggle');
        if (topbarBtn)   topbarBtn.textContent   = theme === 'dark' ? '☀️' : '🌙';
        if (settingsChk) settingsChk.checked     = theme === 'dark';
    }

    applyTheme(savedTheme);

    // Topbar theme toggle button
    var themeToggle = $('themeToggle');
    if (themeToggle) {
        themeToggle.addEventListener('click', function () {
            applyTheme(html.getAttribute('data-theme') === 'dark' ? 'light' : 'dark');
        });
    }

    // Settings panel dark mode toggle
    var darkModeToggle = $('darkModeToggle');
    if (darkModeToggle) {
        darkModeToggle.checked = savedTheme === 'dark';
        darkModeToggle.addEventListener('change', function () {
            applyTheme(this.checked ? 'dark' : 'light');
        });
    }

    // ── Notifications Panel ───────────────────────────────────────────────────
    var notifBtn   = $('notifBtn');
    var notifClose = $('notifClose');
    if (notifBtn)   notifBtn.addEventListener('click',   function () { openPanel('notifPanel'); });
    if (notifClose) notifClose.addEventListener('click', closeAllPanels);

    // ── Profile Panel (topbar avatar) ─────────────────────────────────────────
    var topbarProfileBtn = $('topbarProfileBtn');
    var profileClose     = $('profileClose');
    if (topbarProfileBtn) topbarProfileBtn.addEventListener('click', function () { openPanel('profilePanel'); });
    if (profileClose)     profileClose.addEventListener('click', closeAllPanels);

    // ── Profile Panel (sidebar footer) ────────────────────────────────────────
    var sidebarProfileBtn = $('profileBtn');
    if (sidebarProfileBtn) sidebarProfileBtn.addEventListener('click', function () { openPanel('profilePanel'); });

    // ── Settings Panel ────────────────────────────────────────────────────────
    var settingsBtn   = $('settingsBtn');
    var settingsClose = $('settingsClose');
    if (settingsBtn)   settingsBtn.addEventListener('click',   function (e) { e.preventDefault(); openPanel('settingsPanel'); });
    if (settingsClose) settingsClose.addEventListener('click', closeAllPanels);

    // Close panels on overlay click
    var overlay = $('panelOverlay');
    if (overlay) overlay.addEventListener('click', closeAllPanels);

    // Close panels on Escape key
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') closeAllPanels();
    });

    // ── Global Search ─────────────────────────────────────────────────────────
    var searchInput   = $('globalSearch');
    var searchResults = $('searchResults');

    // Build a searchable index from the current page's table rows
    var searchIndex = [];
    document.querySelectorAll('.table tbody tr').forEach(function (row) {
        var cells = row.querySelectorAll('td');
        if (cells.length > 0) {
            var name = row.querySelector('.product-name, .supplier-name');
            var sub  = row.querySelector('.product-sku,  .supplier-contact');
            var link = row.querySelector('a[href]');
            searchIndex.push({
                text:  row.textContent.toLowerCase(),
                name:  name ? name.textContent.trim() : cells[0].textContent.trim(),
                sub:   sub  ? sub.textContent.trim()  : '',
                href:  link ? link.getAttribute('href') : '#',
                icon:  row.querySelector('.product-img') ? row.querySelector('.product-img').textContent.trim() : '📄'
            });
        }
    });

    if (searchInput && searchResults) {
        searchInput.addEventListener('input', function () {
            var q = this.value.trim().toLowerCase();
            if (!q) { searchResults.classList.remove('open'); return; }

            var matches = searchIndex.filter(function (item) {
                return item.text.includes(q);
            }).slice(0, 8);

            if (matches.length === 0) {
                searchResults.innerHTML = '<div class="search-empty">No results for "<strong>' + this.value + '</strong>"</div>';
            } else {
                var html2 = '<div class="search-result-section">Results</div>';
                matches.forEach(function (item) {
                    html2 += '<a class="search-result-item" href="' + item.href + '">' +
                        '<div class="search-result-icon">' + item.icon + '</div>' +
                        '<div><div class="search-result-name">' + item.name + '</div>' +
                        '<div class="search-result-sub">' + item.sub + '</div></div>' +
                        '</a>';
                });
                searchResults.innerHTML = html2;
            }
            searchResults.classList.add('open');
        });

        // Close search on outside click
        document.addEventListener('click', function (e) {
            if (!searchInput.contains(e.target) && !searchResults.contains(e.target)) {
                searchResults.classList.remove('open');
            }
        });

        // Also filter the visible table rows live
        searchInput.addEventListener('input', function () {
            var q = this.value.trim().toLowerCase();
            document.querySelectorAll('.table tbody tr').forEach(function (row) {
                row.style.display = !q || row.textContent.toLowerCase().includes(q) ? '' : 'none';
            });
        });
    }

    // ── Auto-dismiss success alerts ───────────────────────────────────────────
    document.querySelectorAll('.alert-success').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity .5s, max-height .5s, padding .5s, margin .5s';
            el.style.opacity    = '0';
            el.style.maxHeight  = '0';
            el.style.padding    = '0';
            el.style.margin     = '0';
            setTimeout(function () { el.remove(); }, 500);
        }, 4000);
    });

    // ── KPI card entrance animation ───────────────────────────────────────────
    document.querySelectorAll('.kpi-card').forEach(function (card, i) {
        card.style.opacity    = '0';
        card.style.transform  = 'translateY(20px)';
        card.style.transition = 'opacity .4s ease, transform .4s ease';
        setTimeout(function () {
            card.style.opacity   = '1';
            card.style.transform = 'translateY(0)';
        }, 60 + i * 70);
    });

    // ── Supplier card entrance animation ─────────────────────────────────────
    document.querySelectorAll('.supplier-card').forEach(function (card, i) {
        card.style.opacity    = '0';
        card.style.transform  = 'translateY(16px)';
        card.style.transition = 'opacity .35s ease, transform .35s ease';
        setTimeout(function () {
            card.style.opacity   = '1';
            card.style.transform = 'translateY(0)';
        }, 40 + i * 60);
    });

    // ── Stock transaction type colour ─────────────────────────────────────────
    var typeSelect = document.querySelector('select[name="TransactionType"]');
    if (typeSelect) {
        function updateTypeStyle() {
            typeSelect.style.borderColor = typeSelect.value === 'IN'
                ? 'var(--info)' : 'var(--success)';
            typeSelect.style.fontWeight = '600';
        }
        typeSelect.addEventListener('change', updateTypeStyle);
        updateTypeStyle();
    }

    // ── Category filter — auto-submit form on change ─────────────────────────
    var catSelect = document.querySelector('select[name="category"]');
    if (catSelect) {
        catSelect.addEventListener('change', function () {
            var form = this.closest('form');
            if (form) form.submit();
        });
    }

});
