// Müşteri randevu formu — yalnızca arayüz: adım geçişi, seçim özeti, uyarılar.
// Sunucuya istek atmaz; formun gönderilmesi ve boş saatlerin getirilmesi senin kodunda.
(function () {
    var form = document.getElementById('booking');
    if (!form) return;

    var sections = Array.prototype.slice.call(form.querySelectorAll('[data-step]'));
    var total = sections.length;
    var current = 1;

    var nextBtn = document.getElementById('nextBtn');
    var backBtn = document.getElementById('backBtn');
    var stepNo = document.getElementById('stepNo');
    var stepTitle = document.getElementById('stepTitle');
    var bars = form.querySelectorAll('.steps > span');
    var live = document.getElementById('liveSummary');

    function section(n) { return sections[n - 1]; }
    function picked(name) { return form.querySelector('input[name="' + name + '"]:checked'); }
    function label(name) { var i = picked(name); return i ? i.dataset.label : ''; }
    function val(id) { var el = document.getElementById(id); return el ? el.value.trim() : ''; }

    // Bu adım tamam mı?
    function stepReady(n) {
        if (n <= 4) return !!section(n).querySelector('input[type="radio"]:checked');
        return true; // 5. adım "Devam"a basınca kontrol edilir
    }

    function updateSummary() {
        var parts = [];
        var s = picked('ServiceId'); if (s) parts.push(s.dataset.label);
        var st = picked('StaffId'); if (st) parts.push(st.dataset.label);
        var d = picked('Date'); if (d) parts.push(d.dataset.label + (picked('Time') ? ' ' + label('Time') : ''));
        live.textContent = parts.length ? parts.join('. ') : 'Bir hizmet seçerek başlayın.';

        var when = d ? d.dataset.label + (picked('Time') ? ', ' + label('Time') : '') : '—';
        form.querySelectorAll('[data-sum="service"]').forEach(function (e) { e.textContent = label('ServiceId') || '—'; });
        form.querySelectorAll('[data-sum="staff"]').forEach(function (e) { e.textContent = label('StaffId') || '—'; });
        form.querySelectorAll('[data-sum="when"]').forEach(function (e) { e.textContent = when; });
        form.querySelectorAll('[data-sum-inline="date"]').forEach(function (e) { if (d) e.textContent = d.dataset.label; });
        var cust = form.querySelector('[data-sum="customer"]');
        if (cust) cust.textContent = [val('cName'), val('cPhone'), val('cEmail')].filter(Boolean).join(', ') || '—';
    }

    function render() {
        sections.forEach(function (s, i) { s.hidden = i + 1 !== current; });
        stepNo.textContent = current;
        stepTitle.textContent = section(current).dataset.title;
        bars.forEach(function (b, i) { b.classList.toggle('is-done', i < current); });
        backBtn.hidden = current === 1;

        var last = current === total;
        nextBtn.textContent = last ? 'Randevuyu onayla' : 'Devam';
        nextBtn.type = last ? 'submit' : 'button';
        nextBtn.classList.toggle('btn-lime', last);
        nextBtn.classList.toggle('btn-dark', !last);
        nextBtn.disabled = !stepReady(current);
        updateSummary();
        renderStepList();
    }

    // Masaüstündeki sol adım listesi: tamamlanan adımlar seçimi gösterir ve tıklanabilir
    var stepValues = {
        1: function () { return label('ServiceId'); },
        2: function () { return label('StaffId'); },
        3: function () { return label('Date'); },
        4: function () { return label('Time'); },
        5: function () { return val('cName'); },
        6: function () { return ''; }
    };
    function renderStepList() {
        document.querySelectorAll('[data-step-item]').forEach(function (item) {
            var n = parseInt(item.dataset.stepItem, 10);
            var done = n < current, now = n === current;
            item.classList.toggle('is-done', done);
            item.classList.toggle('is-current', now);
            item.disabled = !done;
            if (now) item.setAttribute('aria-current', 'step'); else item.removeAttribute('aria-current');
            var v = item.querySelector('[data-step-value]');
            if (v) v.textContent = done ? (stepValues[n]() || '') : '';
        });
    }
    document.querySelectorAll('[data-step-item]').forEach(function (item) {
        item.addEventListener('click', function () {
            if (item.classList.contains('is-done')) goTo(parseInt(item.dataset.stepItem, 10));
        });
    });

    function goTo(n) {
        current = Math.max(1, Math.min(total, n));
        render();
        form.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    nextBtn.addEventListener('click', function (e) {
        if (current === total) return; // son adımda form gönderilir
        e.preventDefault();
        if (current === 5) {
            // Bilgiler adımındaki zorunlu alanları tarayıcı uyarısıyla kontrol et
            var fields = section(5).querySelectorAll('input, textarea');
            for (var i = 0; i < fields.length; i++) {
                if (!fields[i].checkValidity()) { fields[i].reportValidity(); return; }
            }
        }
        if (stepReady(current)) goTo(current + 1);
    });
    backBtn.addEventListener('click', function () { goTo(current - 1); });

    form.addEventListener('change', function (e) {
        // Tarih ya da çalışan değişince eski saat seçimi geçersiz olur
        if (e.target.name === 'Date' || e.target.name === 'StaffId' || e.target.name === 'ServiceId') {
            var t = picked('Time'); if (t) t.checked = false;
        }
        if (e.target.name === 'Time') document.getElementById('slotTaken').hidden = true;
        nextBtn.disabled = !stepReady(current);
        updateSummary();
    });
    form.addEventListener('input', updateSummary);

    // Özet adımındaki "Değiştir" düğmeleri
    form.querySelectorAll('[data-goto]').forEach(function (b) {
        b.addEventListener('click', function () { goTo(parseInt(b.dataset.goto, 10)); });
    });

    // Sunucu "saat doldu" derse çağrılır: saati temizler, 4. adıma döner, uyarıyı gösterir
    window.showSlotTaken = function () {
        var t = picked('Time');
        if (t) { t.checked = false; t.closest('label').hidden = true; }
        document.getElementById('slotTaken').hidden = false;
        goTo(4);
    };
    // Yükleniyor iskeleti: setLoading('services' | 'staff' | 'slots', true/false)
    window.setLoading = function (name, on) {
        var sk = document.getElementById(name + 'Skeleton');
        var list = document.getElementById(name + 'List');
        if (sk) sk.hidden = !on;
        if (list) list.hidden = on;
        nextBtn.disabled = on ? true : !stepReady(current);
    };
    render();
})();
