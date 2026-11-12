// Panel — yalnızca arayüz yardımcıları (veri çekme / bağlantı yok)

/**
 * Sağ üstte (telefonda üstte) kısa bir bildirim gösterir, birkaç saniye sonra kapanır.
 * Örnek: showToast('Yeni randevu', 'Ece Çelik, 17:00, Keratin bakım');
 */
function showToast(title, text, duration) {
    var area = document.getElementById('toastArea');
    if (!area) return;

    var toast = document.createElement('div');
    toast.className = 'toast';
    toast.setAttribute('role', 'status');
    toast.innerHTML =
        '<div class="flex items-start gap-3">' +
            '<div class="min-w-0 flex-1">' +
                '<p class="font-bold"></p>' +
                '<p class="mt-0.5 text-[15px] text-white/60"></p>' +
            '</div>' +
            '<button type="button" class="-mr-2 -mt-1.5 grid size-8 shrink-0 cursor-pointer place-items-center rounded-md text-white/50 hover:bg-white/10 hover:text-white" aria-label="Kapat">' +
                '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"><path d="M18 6 6 18M6 6l12 12"/></svg>' +
            '</button>' +
        '</div>';

    // Metinler textContent ile yazılır (HTML olarak yorumlanmaz)
    var ps = toast.querySelectorAll('p');
    ps[0].textContent = title || '';
    ps[1].textContent = text || '';

    function close() {
        toast.classList.add('is-leaving');
        setTimeout(function () { toast.remove(); }, 250);
    }
    toast.querySelector('button').addEventListener('click', close);
    setTimeout(close, duration || 5000);

    area.prepend(toast);
}

/**
 * Bir özet kartındaki sayıyı değiştirir ve kısa bir "büyüme" efekti verir.
 * Örnek: setStat('statToday', 8);  setStat('statRevenue', '₺13.200');
 */
function setStat(id, value) {
    var el = document.getElementById(id);
    if (!el) return;
    el.textContent = value;
    el.classList.remove('bump');
    void el.offsetWidth; // animasyonu yeniden başlatmak için
    el.classList.add('bump');
}

// ===== Ortak arayüz davranışları (veri / bağlantı yok) =====
(function () {
    // --- Açılır pencereler: data-open="pencereId", kapatmak için data-close ---
    document.addEventListener('click', function (e) {
        var opener = e.target.closest('[data-open]');
        if (opener) {
            var dlg = document.getElementById(opener.dataset.open);
            if (dlg && !dlg.open) dlg.showModal();
            return;
        }
        var closer = e.target.closest('[data-close]');
        if (closer) {
            var d = closer.closest('dialog');
            if (d) d.close();
            return;
        }
        // Pencerenin dışına (karartılmış alana) tıklanınca kapat
        if (e.target.tagName === 'DIALOG' && e.target.open) {
            var r = e.target.getBoundingClientRect();
            var inside = e.clientX >= r.left && e.clientX <= r.right && e.clientY >= r.top && e.clientY <= r.bottom;
            if (!inside) e.target.close();
        }
    });

    // --- Seçmeli düğme grubu: <div class="seg"><button data-target="#a"> ... ---
    document.querySelectorAll('.seg').forEach(function (seg) {
        var buttons = seg.querySelectorAll('button[data-target]');
        buttons.forEach(function (btn) {
            btn.addEventListener('click', function () {
                buttons.forEach(function (b) {
                    var on = b === btn;
                    b.classList.toggle('is-active', on);
                    b.setAttribute('aria-pressed', on);
                    var t = document.querySelector(b.dataset.target);
                    if (t) t.hidden = !on;
                });
            });
        });
    });

    // --- Göster/gizle: data-toggle="#id" ---
    document.querySelectorAll('[data-toggle]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var t = document.querySelector(btn.dataset.toggle);
            if (!t) return;
            t.classList.toggle('hidden');
            btn.setAttribute('aria-expanded', !t.classList.contains('hidden'));
        });
    });

    // --- Durum seçici: seçilen durumun rengini alır ---
    var statusClasses = ['status-pending', 'status-confirmed', 'status-completed', 'status-cancelled', 'status-noshow'];
    function paintStatus(sel) {
        var opt = sel.options[sel.selectedIndex];
        statusClasses.forEach(function (c) { sel.classList.remove(c); });
        if (opt && opt.dataset.class) sel.classList.add(opt.dataset.class);
    }
    document.querySelectorAll('select.status-select').forEach(function (sel) {
        paintStatus(sel);
        sel.addEventListener('change', function () { paintStatus(sel); });
    });

    // --- Kopyala düğmesi: data-copy="#id" ---
    document.querySelectorAll('[data-copy]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var src = document.querySelector(btn.dataset.copy);
            if (!src) return;
            var text = 'value' in src && src.value !== undefined ? src.value : src.textContent;
            var label = btn.querySelector('[data-label]') || btn;
            var old = label.textContent;
            function done() {
                label.textContent = 'Kopyalandı';
                setTimeout(function () { label.textContent = old; }, 1800);
            }
            if (navigator.clipboard) navigator.clipboard.writeText(text.trim()).then(done, done);
        });
    });

    // --- Anahtar kapalıyken bir alanı gizle ve pasifleştir: data-disables="#id" ---
    function syncDisable(input) {
        var t = document.querySelector(input.dataset.disables);
        if (!t) return;
        var off = !input.checked;
        t.hidden = off;
        t.querySelectorAll('input, select, button, textarea').forEach(function (el) { el.disabled = off; });
        var closed = input.closest('[data-row]') && input.closest('[data-row]').querySelector('[data-closed-label]');
        if (closed) closed.hidden = !off;
    }
    document.querySelectorAll('input[data-disables]').forEach(function (inp) {
        syncDisable(inp);
        inp.addEventListener('change', function () { syncDisable(inp); });
    });

    // --- Satır ekle / sil: data-add-row="sablonId" data-into="#kap", silmek için data-remove-row ---
    document.addEventListener('click', function (e) {
        var add = e.target.closest('[data-add-row]');
        if (add) {
            var tpl = document.getElementById(add.dataset.addRow);
            var into = document.querySelector(add.dataset.into);
            if (tpl && into) into.appendChild(tpl.content.cloneNode(true));
            return;
        }
        var rm = e.target.closest('[data-remove-row]');
        if (rm) {
            var row = rm.closest('[data-range]');
            if (row) row.remove();
        }
    });

    // --- Değer değişince uyarı göster: data-original="eski" data-warn="#uyari" ---
    document.querySelectorAll('[data-original][data-warn]').forEach(function (inp) {
        var warn = document.querySelector(inp.dataset.warn);
        function check() { if (warn) warn.hidden = inp.value.trim() === inp.dataset.original; }
        check();
        inp.addEventListener('input', check);
    });
})();
