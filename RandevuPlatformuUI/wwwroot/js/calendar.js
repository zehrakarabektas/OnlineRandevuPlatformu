// Takvim — yalnızca arayüz: boş saat düğmeleri, çalışan filtresi, boş saate tıklayınca formu açma
(function () {
    function pad(n) { return (n < 10 ? '0' : '') + n; }
    function toTime(h) { return pad(Math.floor(h)) + ':' + pad(Math.round((h % 1) * 60)); }
    function num(el, name) { return parseFloat(getComputedStyle(el).getPropertyValue(name)); }

    // --- Her sütuna boş saat düğmeleri ekle (mesai dışı bloklara denk gelenler hariç) ---
    // data-slots="off" olan takvimlere boş saat düğmesi eklenmez (örn. çalışan takvimi)
    document.querySelectorAll('.cal:not([data-slots="off"])').forEach(function (cal) {
        var start = num(cal, '--day-start');
        var end = num(cal, '--day-end');
        var step = parseFloat(cal.dataset.step || '0.5');

        cal.querySelectorAll('.cal-col').forEach(function (col) {
            var offs = Array.prototype.map.call(col.querySelectorAll('.cal-off'), function (o) {
                return [num(o, '--start'), num(o, '--end')];
            });

            for (var h = start; h < end; h += step) {
                var blocked = offs.some(function (r) { return h >= r[0] && h < r[1]; });
                if (blocked) continue;

                var b = document.createElement('button');
                b.type = 'button';
                b.className = 'cal-slot';
                b.style.setProperty('--start', h);
                b.textContent = '+ ' + toTime(h);
                b.dataset.time = toTime(h);
                b.setAttribute('aria-label', toTime(h) + ' için randevu ekle');
                col.appendChild(b);
            }
        });
    });

    // --- Boş saate tıklanınca "Randevu ekle" penceresini doldurup aç ---
    document.addEventListener('click', function (e) {
        var slot = e.target.closest('.cal-slot');
        if (!slot) return;
        var col = slot.closest('.cal-col');
        var dlg = document.getElementById('newAppt');
        if (!dlg) return;

        var date = dlg.querySelector('#newDate');
        var time = dlg.querySelector('#newTime');
        var staff = dlg.querySelector('#newStaff');
        if (date && col.dataset.date) date.value = col.dataset.date;
        if (time) time.value = slot.dataset.time;
        if (staff) staff.value = col.dataset.staff || '';

        dlg.showModal();
        var first = dlg.querySelector('#newCustomer');
        if (first) first.focus();
    });

    // --- Çalışan filtresi ---
    var filters = document.querySelectorAll('[data-staff-filter]');
    function applyFilter() {
        var on = {};
        filters.forEach(function (f) { on[f.value] = f.checked; });

        // Günlük görünüm: çalışanın sütunu gizlenir
        var day = document.querySelector('#dayView');
        if (day) {
            var visible = 0;
            day.querySelectorAll('[data-staff]').forEach(function (el) {
                var show = on[el.dataset.staff] !== false;
                el.hidden = !show;
                if (show && el.classList.contains('cal-col')) visible++;
            });
            day.querySelectorAll('[style*="--cols"]').forEach(function (g) { g.style.setProperty('--cols', Math.max(visible, 1)); });
        }

        // Haftalık görünüm: çalışanın randevuları gizlenir
        document.querySelectorAll('#weekView .cal-event[data-staff]').forEach(function (ev) {
            ev.hidden = on[ev.dataset.staff] === false;
        });
    }
    filters.forEach(function (f) { f.addEventListener('change', applyFilter); });

    // --- Görünüm değişince başlıktaki tarihi değiştir (örnek metin) ---
    var label = document.getElementById('calLabel');
    document.querySelectorAll('.seg [data-target]').forEach(function (b) {
        b.addEventListener('click', function () {
            if (!label) return;
            label.textContent = b.dataset.target === '#weekView' ? '9–15 Kasım' : 'Salı, 10 Kasım';
        });
    });
})();
