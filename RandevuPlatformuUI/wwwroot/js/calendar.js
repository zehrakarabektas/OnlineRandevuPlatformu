// ===== Randevu kaynağı: müşteri paneli / panelden elle =====
// Müşteri paneli değeri sayfadan gelir: window.APPT_SOURCE_CUSTOMER (SourceType enum'u)
var APPT_SRC_ICON_CUSTOMER = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M12 21h-6a2 2 0 0 1-2-2v-12a2 2 0 0 1 2-2h12a2 2 0 0 1 2 2v4.5"/><path d="M16 3v4M8 3v4M4 11h16"/><circle cx="19" cy="17" r="2"/><path d="M22 22a2 2 0 0 0-2-2h-2a2 2 0 0 0-2 2"/></svg>';
var APPT_SRC_ICON_PANEL = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M12.5 21h-6.5a2 2 0 0 1-2-2v-12a2 2 0 0 1 2-2h12a2 2 0 0 1 2 2v5"/><path d="M16 3v4M8 3v4M4 11h16M16 19h6M19 16v6"/></svg>';

// mode: 'line' (çizgili alt satır), 'icon' (sadece ikon), 'inline' (listede ikon + yazı)
// mode: 'line' (uzun blok: tam yazı), 'icon' (kısa/orta blok: kısa yazı), 'inline' (listede)
function apptSourceHtml(source, mode) {
    if (source == null || source === '') return '';
    var isCustomer = Number(source) === Number(window.APPT_SOURCE_CUSTOMER);
    var icon = isCustomer ? APPT_SRC_ICON_CUSTOMER : APPT_SRC_ICON_PANEL;
    var full = isCustomer ? 'Müşteri paneli' : 'Panelden elle';
    //var text = mode === 'icon' ? (isCustomer ? 'Müşteri' : 'Panel') : full;
    return '<span class="appt-src' + (mode === 'inline' ? ' is-inline' : '') + '" title="' + full + '">' + icon + '</span>';
}

// Takvim — yalnızca arayüz: boş saat düğmeleri, çalışan filtresi, boş saate tıklayınca formu açma
(function () {
    function pad(n) { return (n < 10 ? '0' : '') + n; }
    function num(el, name) { return parseFloat(getComputedStyle(el).getPropertyValue(name)); }

    // Hesaplar dakika cinsinden yapılır; ondalık saatlerde biriken yuvarlama hatası olmasın
    function toMin(h) { return Math.round(h * 60); }
    function minToTime(m) { return pad(Math.floor(m / 60)) + ':' + pad(m % 60); }

    // Sütundaki dolu aralıklar (dakika): mesai dışı bloklar + iptal edilmemiş randevular.
    // Randevular sadece günlük görünümde (sütun tek bir çalışana aitse) dolu sayılır;
    // haftalık görünümde bir çalışanın randevusu diğerlerinin saatini kapatmamalı.
    function busyRanges(col) {
        var list = [];
        col.querySelectorAll('.cal-off').forEach(function (o) {
            list.push([toMin(num(o, '--start')), toMin(num(o, '--end'))]);
        });
        if (col.dataset.staff) {
            col.querySelectorAll('.cal-event:not(.is-cancelled)').forEach(function (ev) {
                list.push([toMin(num(ev, '--start')), toMin(num(ev, '--end'))]);
            });
        }
        return list
            .filter(function (r) { return r[1] > r[0]; })
            .sort(function (a, b) { return a[0] - b[0]; });
    }

    // [from, to) aralığı dolu aralıklardan biriyle kesişiyor mu?
    function overlaps(busy, from, to) {
        return busy.some(function (r) { return from < r[1] && to > r[0]; });
    }

    // "HH:mm" → dakika
    function parseTime(t) {
        var p = (t || '').split(':');
        return p.length === 2 ? parseInt(p[0], 10) * 60 + parseInt(p[1], 10) : NaN;
    }

    // --- Yönetici takvimi verisi (#calData varsa günlük ızgara ve hafta verisi burada çizilir) ---
    var Panel = (function () {
        var dataEl = document.getElementById('calData');
        if (!dataEl) return null;
        var C = JSON.parse(dataEl.textContent);
        var CANCELLED = 2;
        var DAYS = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
        var DAYS_SHORT = ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'];
        var MONTHS = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'];

        function esc(v) { return String(v == null ? '' : v).replace(/[&<>"']/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]; }); }
        function css(h) { return String(Math.round(h * 10000) / 10000); }
        function parseKey(key) { var p = key.split('-'); return new Date(+p[0], +p[1] - 1, +p[2]); }
        function toKey(d) { return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()); }
        function addDays(key, n) { var d = parseKey(key); d.setDate(d.getDate() + n); return toKey(d); }
        function mondayOf(key) { var d = parseKey(key); d.setDate(d.getDate() - ((d.getDay() + 6) % 7)); return toKey(d); }
        function dowOf(key) { return parseKey(key).getDay(); }
        // "2026-11-27T10:30:00" → o günün 00:00'ından itibaren saat (10.5)
        function hoursOn(iso, key) {
            var p = String(iso).slice(0, 19).split(/[-T:]/);
            var t = new Date(+p[0], +p[1] - 1, +p[2], +(p[3] || 0), +(p[4] || 0));
            return (t - parseKey(key)) / 3600000;
        }
        function pick(o, a, b) { return o[a] !== undefined ? o[a] : o[b]; }

        function openOf(s, key) { return (s.open[String(dowOf(key))] || []).filter(function (r) { return r[1] > r[0]; }); }
        function leavesOf(s, key, a, b) {
            return (s.offs || []).map(function (t) { return [Math.max(hoursOn(t[0], key), a), Math.min(hoursOn(t[1], key), b)]; })
                .filter(function (r) { return r[1] > r[0]; });
        }
        function range(spans) {
            spans = spans.filter(function (r) { return r[1] > r[0]; });
            if (!spans.length) return [9, 18];
            var a = Math.max(0, Math.floor(Math.min.apply(null, spans.map(function (r) { return r[0]; }))));
            var b = Math.min(24, Math.ceil(Math.max.apply(null, spans.map(function (r) { return r[1]; }))));
            return b > a ? [a, b] : [9, 18];
        }
        function offBlocks(open, a, b) {
            var res = [], cur = a;
            open.slice().sort(function (x, y) { return x[0] - y[0]; }).forEach(function (r) {
                var s = Math.min(Math.max(r[0], a), b), e = Math.min(Math.max(r[1], a), b);
                if (e <= cur) return;
                if (s > cur) res.push([cur, s]);
                cur = e;
            });
            if (cur < b) res.push([cur, b]);
            return res;
        }
        function apptsOn(list, key) {
            return (list || []).filter(function (x) { return String(pick(x, 'startAt', 'StartAt')).slice(0, 10) === key; })
                .sort(function (x, y) { return pick(x, 'startAt', 'StartAt') < pick(y, 'startAt', 'StartAt') ? -1 : 1; });
        }

        // ---- Günlük ızgara (sütunlar = çalışanlar). appts null ise "yükleniyor" ----
        function dayHtml(key, appts) {
            var staff = C.staff, step = C.step;
            var list = apptsOn(appts, key);
            var spans = [];
            staff.forEach(function (s) { spans = spans.concat(openOf(s, key)); });
            list.forEach(function (a) { spans.push([hoursOn(pick(a, 'startAt', 'StartAt'), key), hoursOn(pick(a, 'endAt', 'EndAt'), key)]); });
            var R = range(spans), S = R[0], E = R[1];
            var minMin = list.map(function (a) { return (hoursOn(pick(a, 'endAt', 'EndAt'), key) - hoursOn(pick(a, 'startAt', 'StartAt'), key)) * 60; })
                .filter(function (m) { return m > 0; });
            var hourPx = Math.min(80, Math.max(64, Math.ceil(24 * 60 / (minMin.length ? Math.min.apply(null, minMin) : 60))));
            var cols = 'grid-cols-[52px_repeat(var(--cols),minmax(100px,1fr))] lg:grid-cols-[64px_repeat(var(--cols),minmax(150px,1fr))]';

            var h = '<div class="cal min-w-max lg:min-w-0" style="--day-start: ' + css(S) + '; --day-end: ' + css(E) + '; --hour: ' + hourPx + 'px; --step: ' + css(step) + ';"' +
                ' data-step="' + css(step) + '" data-today="' + C.today + '" data-now="' + esc(C.nowText) + '"' + (appts ? '' : ' data-slots="off"') + '>';
            h += '<div class="sticky top-0 z-10 grid ' + cols + ' border-b border-line bg-surface" style="--cols: ' + staff.length + '"><div></div>';
            staff.forEach(function (s) {
                h += '<div class="flex items-center gap-2 border-l border-line px-3 py-3" data-staff="' + s.id + '"><span class="dot" style="--c:' + esc(s.color) + '"></span><span class="truncate font-semibold">' + esc(s.name) + '</span></div>';
            });
            h += '</div><div class="cal-body relative grid ' + cols + '" style="--cols: ' + staff.length + '"><div class="pr-2 text-right text-[13px] text-muted">';
            for (var t = S; t < E; t++) h += '<div class="cal-hour">' + pad(t) + ':00</div>';
            h += '</div>';

            staff.forEach(function (s) {
                h += '<div class="cal-col" data-staff="' + s.id + '" data-staff-name="' + esc(s.name) + '" data-date="' + key + '">';
                offBlocks(openOf(s, key), S, E).forEach(function (b) {
                    h += '<div class="cal-block cal-off" style="--start: ' + css(b[0]) + '; --end: ' + css(b[1]) + '"></div>';
                });
                leavesOf(s, key, S, E).forEach(function (b) {
                    h += '<div class="cal-block cal-off cal-leave" style="--start: ' + css(b[0]) + '; --end: ' + css(b[1]) + '"><span>İzinli</span></div>';
                });
                var mine = list.filter(function (a) { return String(pick(a, 'staffId', 'StaffId')) === String(s.id); });
                mine.forEach(function (a) {
                    var sa = pick(a, 'startAt', 'StartAt'), ea = pick(a, 'endAt', 'EndAt');
                    var start = hoursOn(sa, key), end = hoursOn(ea, key);
                    var status = Number(pick(a, 'status', 'Status'));
                    var color = pick(a, 'staffColor', 'StaffColor') || s.color;
                    var dur = end - start, isShort = dur < 0.75;
                    var service = pick(a, 'service', 'Service'), customer = pick(a, 'customer', 'Customer');
                    var range = String(sa).slice(11, 16) + '–' + String(ea).slice(11, 16);
                    var next = mine.filter(function (o) { return o !== a && Number(pick(o, 'status', 'Status')) !== CANCELLED; })
                        .map(function (o) { return hoursOn(pick(o, 'startAt', 'StartAt'), key); })
                        .filter(function (x) { return x >= end - 1e-9; });
                    var drawEnd = Math.min(Math.ceil(end / step - 1e-9) * step, next.length ? Math.min.apply(null, next) : Infinity, E);
                    h += '<button type="button" class="cal-block cal-event' + (isShort ? ' is-short' : '') +
                        (status === CANCELLED ? ' is-cancelled' : status === 3 ? ' is-done' : status === 4 ? ' is-noshow' : '') + '"' +
                        ' style="--start: ' + css(start) + '; --end: ' + css(drawEnd) + '; --c: ' + esc(color) + '" data-open="apptDetail"' +
                        ' data-appt-id="' + esc(pick(a, 'id', 'Id')) + '" data-staff="' + s.id + '" title="' + esc(range + ' · ' + customer + (service ? ' · ' + service : '')) + '">' +
                        '<span class="cal-a-name cal-event-title">' + esc(customer) + '</span>' +
                        (isShort ? '<span class="cal-a-meta">' + String(sa).slice(11, 16) + '</span>'
                            : '<span class="cal-a-meta">' + range + '</span>' + (dur >= 1 && service ? '<span class="cal-a-meta">' + esc(service) + '</span>' : '')) +
                        apptSourceHtml(pick(a, 'source', 'Source'), dur >= 1.5 ? 'line' : 'icon') +
                        '</button>';
                });
                h += '</div>';
            });
            if (key === C.today && C.nowH >= S && C.nowH <= E) h += '<div class="cal-now col-start-2 col-end-[-1]" style="--start: ' + css(C.nowH) + '"></div>';
            h += '</div></div>';
            if (!appts) h += '<p class="wk-empty" style="padding:16px 20px">Randevular yükleniyor…</p>';
            return h;
        }

        // ---- Haftalık görünüm verisi (calendar.js'in hafta çizimi bunu kullanır) ----
        function weekData(monday, appts) {
            var keys = [0, 1, 2, 3, 4, 5, 6].map(function (i) { return addDays(monday, i); });
            var spans = [];
            keys.forEach(function (k) {
                C.staff.forEach(function (s) { spans = spans.concat(openOf(s, k)); });
                apptsOn(appts, k).forEach(function (a) { spans.push([hoursOn(pick(a, 'startAt', 'StartAt'), k), hoursOn(pick(a, 'endAt', 'EndAt'), k)]); });
            });
            var R = range(spans);
            return {
                start: R[0], end: R[1],
                now: keys.indexOf(C.today) !== -1 ? C.nowH : null,
                days: keys.map(function (k) { var d = parseKey(k); return { date: k, name: DAYS_SHORT[d.getDay()], day: d.getDate(), today: k === C.today }; }),
                staff: C.staff.map(function (s) {
                    return {
                        id: s.id, name: s.name, color: s.color,
                        open: keys.map(function (k) { return openOf(s, k); }),
                        off: keys.map(function (k) { return leavesOf(s, k, 0, 24); })
                    };
                }),
                appts: []
            };
        }

        function dayLabel(key) { var d = parseKey(key); return DAYS[d.getDay()] + ', ' + d.getDate() + ' ' + MONTHS[d.getMonth()]; }
        function weekLabel(monday) {
            var a = parseKey(monday), b = parseKey(addDays(monday, 6));
            return a.getMonth() === b.getMonth()
                ? a.getDate() + '–' + b.getDate() + ' ' + MONTHS[b.getMonth()]
                : a.getDate() + ' ' + MONTHS[a.getMonth()].slice(0, 3) + ' – ' + b.getDate() + ' ' + MONTHS[b.getMonth()].slice(0, 3);
        }

        // İlk çizim: sayfanın gösterdiği gün + o haftanın verisi
        var grid = document.getElementById('dayGrid');
        if (grid) grid.innerHTML = dayHtml(C.date, C.appts);
        var wd = document.getElementById('weekData');
        if (wd) wd.textContent = JSON.stringify(weekData(mondayOf(C.date), []));

        return { C: C, dayHtml: dayHtml, weekData: weekData, dayLabel: dayLabel, weekLabel: weekLabel, addDays: addDays, mondayOf: mondayOf };
    })();

    // --- Her sütuna boş saat düğmeleri ekle ---
    // Müsaitlik kuralıyla aynı: saatler sabit ızgarada üretilir (step 15 ise 09:00, 09:15, 09:30 ...).
    // Bir saat, [saat, saat + step) aralığı mesai dışı/izin/randevu ile çakışmıyorsa gösterilir.
    // Gün sonuna sığmayan ve bugünün geçmiş saatleri gösterilmez.
    // data-today / data-now (işletme saatine göre) .cal üzerinde sayfadan gelir.
    // data-slots="off" olan takvimlere boş saat düğmesi eklenmez (örn. çalışan takvimi)
    function addSlots(cal) {
        var start = toMin(num(cal, '--day-start'));
        var end = toMin(num(cal, '--day-end'));
        var step = toMin(parseFloat(cal.dataset.step || '0.5'));
        if (!(step > 0)) step = 30;
        var today = cal.dataset.today || '';
        var nowMin = parseTime(cal.dataset.now);

        cal.querySelectorAll('.cal-col').forEach(function (col) {
            var busy = busyRanges(col);
            var isToday = today && col.dataset.date === today;
            if (today && col.dataset.date && col.dataset.date < today) return;   // geçmiş gün: hiç boş saat düğmesi yok

            for (var m = start; m + step <= end; m += step) {
                if (overlaps(busy, m, m + step)) continue;
                if (isToday && !isNaN(nowMin) && m < nowMin) continue;

                var time = minToTime(m);
                var b = document.createElement('button');
                b.type = 'button';
                b.className = 'cal-slot';
                b.style.setProperty('--start', m / 60);
                b.textContent = '+ ' + time;
                b.dataset.time = time;
                b.setAttribute('aria-label', time + ' için randevu ekle');
                col.appendChild(b);
            }
        });
    }

    // Bugünü gösteren günlük takvimde hiç boş saat kalmadıysa kısa bir not göster
    // (slotlar bozuk sanılmasın; saat geçtiği için oluşturulmadılar)
    function addNote(cal) {
        var old = document.querySelector('.cal-note');
        if (old) old.remove();
        var today = cal.dataset.today;
        var showsToday = cal.querySelector('.cal-col[data-date="' + today + '"]');
        if (!today || !showsToday || cal.querySelector('.cal-slot')) return;
        var note = document.createElement('p');
        note.className = 'cal-note';
        note.textContent = 'Bugün için boş saat kalmadı. Başka bir güne randevu eklemek için Hafta görünümünü kullanabilirsiniz.';
        var host = cal.closest('section') || cal;
        host.parentNode.insertBefore(note, host);
    }

    // Günlük görünümü (yeniden) hazırla: boş saat düğmeleri + not
    function prepareDay() {
        document.querySelectorAll('.cal:not([data-slots="off"])').forEach(function (cal) { addSlots(cal); addNote(cal); });
    }
    if (!document.getElementById('calData')) prepareDay();   // Razor'la çizilen takvim (eski düzen)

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

    }
    // Seçim tarayıcıda saklanır; sayfa yenilense de aynı çalışanlar seçili gelir.
    // Kapatılan çalışanların id'leri tutulur (yeni eklenen çalışanlar varsayılan olarak açık gelir).
    var FILTER_KEY = 'takvim.kapaliCalisanlar';
    function saveFilter() {
        try {
            var off = Array.prototype.filter.call(filters, function (f) { return !f.checked; })
                .map(function (f) { return f.value; });
            localStorage.setItem(FILTER_KEY, JSON.stringify(off));
        } catch (e) { /* tarayıcı depolamaya izin vermiyorsa sessizce geç */ }
    }
    (function restoreFilter() {
        try {
            var off = JSON.parse(localStorage.getItem(FILTER_KEY) || '[]');
            if (!Array.isArray(off) || !off.length) return;
            filters.forEach(function (f) { if (off.indexOf(f.value) !== -1) f.checked = false; });
            // Hepsi kapalı kalmasın
            if (!Array.prototype.some.call(filters, function (f) { return f.checked; })) {
                filters.forEach(function (f) { f.checked = true; });
            }
            applyFilter();
        } catch (e) { /* bozuk kayıt: varsayılan (hepsi açık) */ }
    })();
    filters.forEach(function (f) {
        f.addEventListener('change', applyFilter);
        f.addEventListener('change', saveFilter);
    });

    // --- Haftalık görünüm ---
    // Filtrede tek çalışan seçiliyse o kişinin haftası (saat çizelgesi),
    // birden fazla seçiliyse doluluk haritası. Veri sayfadaki #weekData JSON'undan gelir.
    (function () {
        var root = document.getElementById('weekRoot');
        var dataEl = document.getElementById('weekData');
        var section = document.getElementById('weekView');
        var pop = document.getElementById('weekPop');
        if (!root || !dataEl || !section || !pop) return;

        var W = JSON.parse(dataEl.textContent);
        var H0 = Math.floor(W.start), H1 = Math.ceil(W.end);
        var stepMin = Math.round(parseFloat(root.dataset.step || '0.5') * 60) || 30;
        var staffById = {};
        W.staff.forEach(function (s) { staffById[String(s.id)] = s; });
        var sel = null; // { d: gün indeksi, h: saat }
        var weekError = null; // hata mesajı (Calendar.setWeekError)

        // Bugünün tarihi (yyyy-MM-dd): haftada bugün varsa ondan, yoksa günlük takvimin data-today'inden, o da yoksa tarayıcıdan
        var todayStr = (W.days.filter(function (x) { return x.today; })[0] || {}).date
            || ((document.querySelector('.cal[data-today]') || {}).dataset || {}).today
            || new Date().toLocaleDateString('sv-SE');
        function isPast(d) { return W.days[d].date < todayStr; }                                          // gün tamamen geçmiş mi
        function nowMinOf(d) { return W.days[d].today && W.now != null ? Math.round(W.now * 60) : -1; }   // bugünse şu anki dakika

        function esc(v) {
            return String(v == null ? '' : v).replace(/[&<>"']/g, function (c) {
                return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
            });
        }
        function num(n) { return String(Math.round(n * 10000) / 10000); }
        function hh(h) { return pad(h) + ':00'; }
        function colorOf(s) { return (s && s.color) || '#a1a1aa'; }
        function initials(name) {
            return String(name || '?').split(/\s+/).filter(Boolean).slice(0, 2)
                .map(function (p) { return p.charAt(0).toLocaleUpperCase('tr-TR'); }).join('');
        }

        function selectedIds() {
            // Sayfada çalışan filtresi yoksa (çalışanın kendi takvimi) veri içindeki çalışan(lar) gösterilir
            if (!filters.length) return Object.keys(staffById);
            return Array.prototype.filter.call(filters, function (f) { return f.checked; })
                .map(function (f) { return f.value; })
                .filter(function (id) { return staffById[id]; });
        }

        // Çalışma aralıkları eksi izinler
        function openOf(s, d) {
            var res = (s.open[d] || []).map(function (r) { return [r[0], r[1]]; });
            (s.off[d] || []).forEach(function (o) {
                var next = [];
                res.forEach(function (r) {
                    if (o[1] <= r[0] || o[0] >= r[1]) { next.push(r); return; }
                    if (o[0] > r[0]) next.push([r[0], o[0]]);
                    if (o[1] < r[1]) next.push([o[1], r[1]]);
                });
                res = next;
            });
            return res;
        }
        function total(list) { return list.reduce(function (t, r) { return t + r[1] - r[0]; }, 0); }
        function works(s, d, a, b) { return openOf(s, d).some(function (r) { return r[0] < b && r[1] > a; }); }
        function apptsOf(id, d) {
            return W.appts.filter(function (a) {
                return String(a.staffId) === id && (d == null || a.day === d);
            }).sort(function (x, y) { return x.s - y.s; });
        }
        // Gün içindeki izinler, görünen saat aralığına [H0, H1] kırpılmış
        function leaveBlocks(s, d) {
            return (s.off[d] || [])
                .map(function (o) { return [Math.max(o[0], H0), Math.min(o[1], H1)]; })
                .filter(function (r) { return r[1] > r[0]; });
        }
        // O gün mesaisi var ama izin yüzünden hiç açık saati kalmadı mı?
        function onLeave(s, d) {
            return (s.open[d] || []).length > 0 && (s.off[d] || []).length > 0 && total(openOf(s, d)) === 0;
        }
        // [H0, H1] içinde çalışılmayan aralıklar
        function closedBlocks(open) {
            var res = [], cur = H0;
            open.slice().sort(function (a, b) { return a[0] - b[0]; }).forEach(function (r) {
                var s = Math.max(r[0], H0), e = Math.min(r[1], H1);
                if (e <= cur) return;
                if (s > cur) res.push([cur, s]);
                cur = e;
            });
            if (cur < H1) res.push([cur, H1]);
            return res;
        }
        // Bir çalışanın o saatteki ilk boş başlangıcı (dakika), yoksa null
        function firstFree(id, d, h) {
            if (isPast(d)) return null;                                  // geçmiş gün
            var nowMin = nowMinOf(d);
            var s = staffById[id], open = openOf(s, d), busy = apptsOf(id, d);
            for (var m = h * 60; m < (h + 1) * 60; m += stepMin) {
                if (m < nowMin) continue;                                // bugünün geçmiş saatleri
                var a = m / 60, b = (m + stepMin) / 60;
                var inOpen = open.some(function (r) { return a >= r[0] - 1e-9 && b <= r[1] + 1e-9; });
                var clash = busy.some(function (x) { return a < x.e && b > x.s; });
                if (inOpen && !clash) return m;
            }
            return null;
        }

        // ---- Tek çalışan: o kişinin haftası ----
        function single(id) {
            var s = staffById[id], c = colorOf(s), mine = apptsOf(id);
            var wh = 0, bh = 0;
            W.days.forEach(function (_, d) { wh += total(openOf(s, d)); });
            mine.forEach(function (a) { bh += a.e - a.s; });
            // Kısa randevu varsa saat biraz büyür ama en fazla 72px (takvim devleşmesin)
            var minMin = mine.reduce(function (m, a) { return Math.min(m, (a.e - a.s) * 60); }, 60);
            var px = Math.min(72, Math.max(48, Math.ceil(24 * 60 / Math.max(minMin, 1))));

            var html = '<div class="wk-head" style="--c:' + esc(c) + '">' +
                '<div class="wk-av">' + esc(initials(s.name)) + '</div><div>' +
                '<div class="wk-name">' + esc(s.name) + '</div>' +
                '<div class="wk-sub">Bu hafta ' + mine.length + ' randevu' +
                (wh ? ' · %' + Math.round(bh / wh * 100) + ' dolu · ' + Math.round(wh) + ' saat mesai' : ' · bu hafta mesai yok') +
                '</div></div></div>';

            html += '<div class="wk-grid" style="--wk-hour:' + px + 'px;--wk-rows:' + (H1 - H0) + ';--c:' + esc(c) + '"><div></div>';
            W.days.forEach(function (day, d) {
                var w = total(openOf(s, d)), list = apptsOf(id, d);
                var b = list.reduce(function (t, a) { return t + a.e - a.s; }, 0);
                html += '<div class="wk-dh' + (day.today ? ' is-today' : '') + '">' +
                    '<div class="a">' + esc(day.name) + '</div><div class="b">' + day.day + '</div>' +
                    '<div class="c">' + (w ? (list.length ? list.length + ' randevu' : 'Boş') : (onLeave(s, d) ? 'İzinli' : 'Çalışmıyor')) + '</div>' +
                    (w ? '<div class="wk-bar"><i style="width:' + Math.min(100, Math.round(b / w * 100)) + '%"></i></div>' : '') +
                    '</div>';
            });

            html += '<div class="wk-ruler">';
            for (var h = H0; h < H1; h++) html += '<div>' + hh(h) + '</div>';
            html += '</div>';

            W.days.forEach(function (day, d) {
                html += '<div class="wk-col">';
                closedBlocks(openOf(s, d)).forEach(function (r) {
                    html += '<div class="wk-off" style="--s:' + num(r[0] - H0) + ';--e:' + num(r[1] - H0) + '"></div>';
                });
                // İzinler: mesai dışından ayrı renkte, üstünde "İzinli" yazısıyla
                leaveBlocks(s, d).forEach(function (r) {
                    html += '<div class="wk-leave" style="--s:' + num(r[0] - H0) + ';--e:' + num(r[1] - H0) + '"><span>İzinli</span></div>';
                });
                var dayList = apptsOf(id, d);
                dayList.forEach(function (a) {
                    var dur = a.e - a.s;
                    // Kart slotu tam kaplasın: bitişi slot ızgarasına yuvarla (10:20 -> 10:30),
                    // ama sonraki randevunun başlangıcını ve gün sonunu geçmesin. Yazan saat gerçek saat.
                    var st = stepMin / 60;
                    var drawE = Math.ceil(a.e / st - 1e-9) * st;
                    dayList.forEach(function (o) { if (o !== a && o.s >= a.e - 1e-9 && o.s < drawE) drawE = o.s; });
                    drawE = Math.min(drawE, H1);
                    var tall = dur >= 0.75;                       // 45 dk ve üstü: ad + altında saat
                    var withService = dur >= 1 && a.service;      // 1 saat ve üstü: saatin yanında hizmet
                    html += '<button type="button" class="wk-ev' + (tall ? '' : ' is-short') + '" style="--s:' + num(a.s - H0) + ';--e:' + num(drawE - H0) + '"' +
                        ' data-open="apptDetail" data-appt-id="' + esc(a.id) + '"' +
                        ' title="' + esc(a.from + '–' + a.to + ' · ' + a.customer + (a.service ? ' · ' + a.service : '')) + '">' +
                        '<span class="n">' + esc(a.customer) + '</span>' +
                        (tall
                            ? '<span class="m">' + esc(a.from + '–' + a.to) + '</span>' +
                              (withService ? '<span class="m">' + esc(a.service) + '</span>' : '')   // hizmet ayrı satırda, kesilmez
                            : '<span class="m">' + esc(a.from) + '</span>') +
                        apptSourceHtml(a.source, dur >= 1.5 ? 'line' : 'icon') +
                        '</button>';
                });
                html += slotButtons(id, d, day);
                if (day.today && W.now != null && W.now >= H0 && W.now <= H1) {
                    html += '<div class="wk-now" style="--s:' + num(W.now - H0) + '"></div>';
                }
                html += '</div>';
            });
            return html + '</div>';
        }

        // Boş saat düğmeleri: sabit ızgara (SlotMinutes), mesai içinde, randevuyla çakışmayan,
        // bugünün geçmiş saatleri hariç. Günlük görünümdeki kuralın aynısı.
        function slotButtons(id, d, day) {
            if (root.dataset.slots === 'off') return '';   // çalışan takvimi: randevu eklenemez
            if (isPast(d)) return '';                      // geçmiş gün: düğme yok
            var s = staffById[id], open = openOf(s, d), busy = apptsOf(id, d), out = '';
            var nowMin = nowMinOf(d);
            for (var m = H0 * 60; m + stepMin <= H1 * 60; m += stepMin) {
                var a = m / 60, b = (m + stepMin) / 60;
                if (m < nowMin) continue;
                if (!open.some(function (r) { return a >= r[0] - 1e-9 && b <= r[1] + 1e-9; })) continue;
                if (busy.some(function (x) { return a < x.e && b > x.s; })) continue;
                out += '<button type="button" class="wk-slot" data-add="' + esc(id) + '" data-day="' + d + '" data-min="' + m + '"' +
                    ' style="--s:' + num(a - H0) + ';--len:' + num(stepMin / 60) + '"' +
                    ' aria-label="' + esc(W.days[d].name + ' ' + minToTime(m)) + ' için randevu ekle">+ ' + minToTime(m) + '</button>';
            }
            return out;
        }

        // ---- Birden fazla çalışan: doluluk haritası ----
        function inHour(ids, d, h) {
            return W.appts.filter(function (a) {
                return a.day === d && ids.indexOf(String(a.staffId)) !== -1 && a.s < h + 1 && a.e > h;
            }).sort(function (x, y) { return x.s - y.s; });
        }
        function uniqueStaff(list) {
            var seen = {}, out = [];
            list.forEach(function (a) { var k = String(a.staffId); if (!seen[k]) { seen[k] = 1; out.push(k); } });
            return out;
        }
        function heat(ids) {
            var html = '<div class="wk-heat"><div></div>';
            W.days.forEach(function (day, d) {
                var anyWork = ids.some(function (id) { return total(openOf(staffById[id], d)) > 0; });
                var n = W.appts.filter(function (a) { return a.day === d && ids.indexOf(String(a.staffId)) !== -1; }).length;
                html += '<div class="wk-dh' + (day.today ? ' is-today' : '') + '">' +
                    '<div class="a">' + esc(day.name) + '</div><div class="b">' + day.day + '</div>' +
                    '<div class="c">' + (anyWork ? n + ' randevu' : 'Kapalı') + '</div></div>';
            });
            for (var h = H0; h < H1; h++) {
                html += '<div class="wk-hr">' + hh(h) + '</div>';
                W.days.forEach(function (_, d) {
                    // Seçilenlerden hiçbiri o saatte çalışmıyorsa kapalı
                    var working = ids.filter(function (id) { return works(staffById[id], d, h, h + 1); });
                    if (!working.length) { html += '<div class="wk-cell is-closed"></div>'; return; }
                    var busy = uniqueStaff(inHour(ids, d, h));
                    var base = working.length;
                    var ratio = Math.min(1, busy.length / base);
                    var pct = ratio ? Math.round(18 + ratio * 52) : 0;
                    var isSel = sel && sel.d === d && sel.h === h;
                    html += '<button type="button" class="wk-cell' + (busy.length ? ' is-busy' : '') + (ratio >= 1 ? ' is-full' : '') + (isSel ? ' is-sel' : '') + '" data-d="' + d + '" data-h="' + h + '"' +
                        ' style="--heat:' + pct + '%" aria-label="' + esc(W.days[d].name + ' ' + hh(h) + ', ' + busy.length + ' / ' + base + ' dolu') + '">' +
                        (busy.length
                            ? '<span class="wk-n">' + busy.length + '/' + base + '</span><span class="wk-dots">' +
                              busy.map(function (id) { return '<i style="--c:' + esc(colorOf(staffById[id])) + '"></i>'; }).join('') + '</span>'
                            : '') +
                        '</button>';
                });
            }
            html += '</div><div class="wk-legend">' +
                '<i class="is-free"></i><span>Boş</span>' +
                '<i style="--heat:35%"></i><i style="--heat:52%"></i><i style="--heat:70%"></i><span>Dolu (koyulaştıkça daha dolu)</span>' +
                '<i class="is-closed"></i><span>Kapalı</span>' +
                '<span class="wk-legend-note">Sayı: dolu / çalışan</span></div>';
            return html;
        }

        function popHtml(ids, d, h) {
            var list = inHour(ids, d, h);
            var html = '<div class="wk-pop-head"><div>' +
                '<div class="wk-pop-title">' + esc(W.days[d].name + ' ' + W.days[d].day) + ' · ' + hh(h) + '–' + hh(h + 1) + '</div>' +
                '<div class="wk-pop-sub">' + (list.length ? list.length + ' randevu' : 'Bu saatte randevu yok') + '</div>' +
                '</div><button type="button" class="wk-pop-close" data-pop-close aria-label="Kapat">' +
                '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"><path d="M18 6 6 18M6 6l12 12"/></svg>' +
                '</button></div>';
            list.forEach(function (a) {
                var s = staffById[String(a.staffId)];
                // Önce ad, altında soluk saat · çalışan · hizmet (günlük kartla aynı görünüm)
                html += '<button type="button" class="wk-pop-item is-a" style="--c:' + esc(colorOf(s)) + '" data-open="apptDetail" data-appt-id="' + esc(a.id) + '">' +
                    '<span class="t"><b>' + esc(a.customer) + '</b></span>' +
                    '<span class="m">' + esc(a.from + '–' + a.to) + ' · <span class="wk-link" data-only="' + esc(a.staffId) + '">' + esc(s ? s.name : '') + '</span>' +
                    (a.service ? ' · ' + esc(a.service) : '') + '</span></button>';
            });
            var free = ids.map(function (id) { return { id: id, m: firstFree(id, d, h) }; })
                .filter(function (x) { return x.m != null; });
            if (free.length) {
                html += '<div class="wk-free-label">Bu saatte boş</div>';
                free.forEach(function (x) {
                    var s = staffById[x.id];
                    html += '<button type="button" class="wk-free" style="--c:' + esc(colorOf(s)) + '" data-add="' + esc(x.id) + '" data-min="' + x.m + '">' +
                        '<i></i>' + esc(String(s.name).split(/\s+/)[0]) + ' · ' + minToTime(x.m) + '</button>';
                });
            }
            return html;
        }

        function closePop() { pop.hidden = true; pop.innerHTML = ''; }

        function placePop(cell) {
            pop.hidden = false;
            var sr = section.getBoundingClientRect(), cr = cell.getBoundingClientRect();
            var w = pop.offsetWidth, h = pop.offsetHeight;
            var left = cr.right - sr.left + 8;
            if (left + w > sr.width - 8) left = cr.left - sr.left - w - 8;
            if (left < 8) left = 8;
            var top = cr.top - sr.top - 8;
            if (top + h > sr.height - 8) top = Math.max(8, sr.height - h - 8);
            pop.style.left = left + 'px';
            pop.style.top = top + 'px';
        }

        function render() {
            if (weekError) {
                root.innerHTML = '<div class="wk-error"><p>' + esc(weekError) + '</p></div>';
                closePop();
                return;
            }
            var ids = selectedIds();
            if (!ids.length) {
                root.innerHTML = '<p class="wk-empty">Haftayı görmek için en az bir çalışan seçin.</p>';
                closePop();
                return;
            }
            root.innerHTML = ids.length === 1 ? single(ids[0]) : heat(ids);
            if (sel && ids.length > 1) {
                var cell = root.querySelector('.wk-cell[data-d="' + sel.d + '"][data-h="' + sel.h + '"]');
                if (cell) { pop.innerHTML = popHtml(ids, sel.d, sel.h); placePop(cell); return; }
            }
            sel = null;
            closePop();
        }

        function openNew(id, d, m) {
            var dlg = document.getElementById('newAppt');
            if (!dlg) return;
            function set(q, v) { var el = dlg.querySelector(q); if (el) el.value = v; }
            set('#newDate', W.days[d].date);
            set('#newTime', minToTime(m));
            set('#newStaff', id);
            sel = null;
            render();
            dlg.showModal();
            var first = dlg.querySelector('#newCustomer');
            if (first) first.focus();
        }

        root.addEventListener('click', function (e) {
            var slot = e.target.closest('.wk-slot');
            if (slot) { openNew(slot.dataset.add, +slot.dataset.day, +slot.dataset.min); return; }

            var cell = e.target.closest('.wk-cell[data-d]');
            if (!cell) return;
            var d = +cell.dataset.d, h = +cell.dataset.h;
            sel = sel && sel.d === d && sel.h === h ? null : { d: d, h: h };
            render();
        });

        pop.addEventListener('click', function (e) {
            if (e.target.closest('[data-pop-close]')) { sel = null; render(); return; }

            var only = e.target.closest('[data-only]');
            if (only) {
                e.preventDefault();
                e.stopPropagation(); // randevu detayı açılmasın, çalışanın haftasına geç
                filters.forEach(function (f) { f.checked = f.value === only.dataset.only; });
                applyFilter();
                saveFilter();
                sel = null;
                render();
                return;
            }

            var add = e.target.closest('[data-add]');
            if (add) { openNew(add.dataset.add, sel.d, +add.dataset.min); return; }

            // Randevu detayı açılıyor; diğer tıklama dinleyicileri çalıştıktan sonra kapat
            if (e.target.closest('[data-open]')) setTimeout(function () { sel = null; render(); }, 0);
        }, true);

        document.addEventListener('click', function (e) {
            if (pop.hidden) return;
            if (e.target.closest('#weekPop') || e.target.closest('.wk-cell')) return;
            sel = null;
            render();
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && !pop.hidden) { sel = null; render(); }
        });
        filters.forEach(function (f) { f.addEventListener('change', function () { sel = null; render(); }); });
        document.querySelectorAll('.seg [data-target]').forEach(function (b) {
            b.addEventListener('click', function () { if (sel) { sel = null; render(); } });
        });

        // ---- Dışarıdan veri verme: fetch ile gelen randevu listesi ----
        // API'nin döndüğü randevu listesini (BusinessAppointmentDto JSON'u) haftalık görünüme çevirir.
        // Tarihler "2026-11-19T10:00:00" biçiminde, işletmenin yerel saatinde beklenir.
        var cancelledStatus = parseInt(root.dataset.cancelled || '2', 10);
        function pick(o, a, b) { return o[a] !== undefined ? o[a] : o[b]; }
        function hoursOf(t) { return parseInt(t.slice(11, 13), 10) + parseInt(t.slice(14, 16), 10) / 60; }
        function fromApi(list) {
            var dayIndex = {};
            W.days.forEach(function (day, i) { dayIndex[day.date] = i; });
            return (list || []).map(function (a) {
                var st = String(pick(a, 'startAt', 'StartAt') || ''), en = String(pick(a, 'endAt', 'EndAt') || '');
                var d = dayIndex[st.slice(0, 10)];
                if (d == null || st.length < 16 || en.length < 16) return null;              // bu haftanın dışında
                if (Number(pick(a, 'status', 'Status')) === cancelledStatus) return null;   // iptaller gösterilmez
                var s = hoursOf(st);
                var e = en.slice(0, 10) === st.slice(0, 10) ? hoursOf(en) : 24;
                return {
                    id: pick(a, 'id', 'Id'),
                    day: d,
                    staffId: pick(a, 'staffId', 'StaffId'),
                    s: s,
                    e: e,
                    from: st.slice(11, 16),
                    to: en.slice(11, 16),
                    customer: pick(a, 'customer', 'Customer'),
                    service: pick(a, 'service', 'Service'),
                    source: pick(a, 'source', 'Source')
                };
            }).filter(Boolean);
        }

        window.Calendar = window.Calendar || {};
        // Kullanım: Calendar.setWeekAppointments(fetch'ten gelen liste)
        window.Calendar.setWeekAppointments = function (list) {
            W.appts = fromApi(list);
            weekError = null;
            sel = null;
            section.classList.remove('is-loading');
            render();
        };
        // İstek sürerken true, bitince false (hücreler soluklaşır, tıklanmaz)
        window.Calendar.setWeekLoading = function (loading) {
            section.classList.toggle('is-loading', !!loading);
            section.setAttribute('aria-busy', loading ? 'true' : 'false');
        };
        // İstek başarısızsa mesajı göster; null verilirse mesaj kalkar
        window.Calendar.setWeekError = function (message) {
            weekError = message || null;
            section.classList.remove('is-loading');
            render();
        };
        // Haftanın ilk ve son günü ("yyyy-MM-dd"); istekte tarih göndermek gerekirse
        // Başka bir haftaya geçince: günler, saat aralığı ve çalışanların mesai/izinleri değişir
        window.Calendar.setWeekData = function (data) {
            W = data;
            H0 = Math.floor(W.start); H1 = Math.ceil(W.end);
            staffById = {};
            W.staff.forEach(function (s) { staffById[String(s.id)] = s; });
            todayStr = (W.days.filter(function (x) { return x.today; })[0] || {}).date || todayStr;
            W.appts = W.appts || [];
            weekError = null;
            sel = null;
            render();
        };
        window.Calendar.weekRange = function () {
            return { start: W.days[0].date, end: W.days[W.days.length - 1].date };
        };

        render();
    })();

    // --- Randevu detay penceresi (#apptDetail): SADECE ARAYUZ ---
    // Sayfadaki kendi script'inde (fetch senin):
    //   getAppointmentDetail -> fillAppointmentDetail(data)  /  showAppointmentDetailError("mesaj")
    //   Düğmeler olay yayınlar:  'appt:mark'  e.detail = { id, value: 3 (Tamamlandı) | 4 (Gelmedi) }
    //                            'appt:cancel' e.detail = { id, reason }
    //   İşlem bitince:  ApptDetail.setStatus(yeniDurum)  ya da  ApptDetail.showActionError("mesaj")
    // Pencerede data-mode="staff" varsa (çalışan takvimi) iptal düğmesi hiç gösterilmez.
    (function () {
        var dlg = document.getElementById('apptDetail');
        if (!dlg) return;
        var isStaff = dlg.dataset.mode === 'staff';   // çalışan: iptal yok, ücret yok

        var AD_STATUS = {
            1: { key: 'approved',  text: 'Onaylandı' },
            2: { key: 'cancelled', text: 'İptal edildi' },
            3: { key: 'completed', text: 'Tamamlandı' },
            4: { key: 'noshow',    text: 'Gelmedi' }
        };
        var AD_DAYS = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
        var AD_MONTHS = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'];
        var adCurrent = null;   // { id, status, start }

        // ---- Yardımcılar ----
        function adEl(id) { return document.getElementById(id); }
        function setText(id, value) { var el = adEl(id); if (el) el.textContent = value == null ? '' : value; }
        function setHidden(id, hide) { var el = adEl(id); if (el) el.hidden = !!hide; }
        function adDigits(t) { return String(t || '').replace(/[^\d+]/g, ''); }
        function adEsc(v) {
            return String(v == null ? '' : v).replace(/[&<>"']/g, function (ch) {
                return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch];
            });
        }
        // 05324445566 -> 0532 444 55 66 (başka biçimdeyse olduğu gibi)
        function adPhoneText(p) {
            if (!p) return '';
            var d = String(p).replace(/\D/g, '');
            if (d.length === 12 && d.indexOf('90') === 0) d = '0' + d.slice(2);
            if (d.length === 10 && d.charAt(0) === '5') d = '0' + d;
            return d.length === 11 ? d.slice(0, 4) + ' ' + d.slice(4, 7) + ' ' + d.slice(7, 9) + ' ' + d.slice(9) : String(p);
        }
        function adInitials(name) {
            return String(name || '?').trim().split(/\s+/).slice(0, 2)
                .map(function (p) { return p.charAt(0).toLocaleUpperCase('tr-TR'); }).join('');
        }
        function adDuration(min) {
            var h = Math.floor(min / 60), m = min % 60;
            return (h ? h + ' saat' : '') + (h && m ? ' ' : '') + (m ? m + ' dk' : '');
        }
        // İletişim düğmesini bağla; değer yoksa pasif göster
        function adLink(id, href) {
            var a = adEl(id);
            if (!a) return;
            if (href) { a.href = href; a.classList.remove('is-off'); a.removeAttribute('aria-disabled'); }
            else { a.removeAttribute('href'); a.classList.add('is-off'); a.setAttribute('aria-disabled', 'true'); }
        }
        function adState(name) {                    // 'loading' | 'error' | 'content'
            setHidden('adLoading', name !== 'loading');
            setHidden('adError', name !== 'error');
            setHidden('adContent', name !== 'content');
            setHidden('adFoot', name !== 'content');
        }

        // ---- Duruma göre düğmeler ----
        // saati gelmemiş: iptal (işletme) / bilgi notu;  saati geçmiş: gelmedi + tamamlandı
        function adApplyStatus(code) {
            var st = AD_STATUS[code] || { key: '', text: '-' };
            var badge = adEl('adStatus');
            badge.className = 'appt-status' + (st.key ? ' is-' + st.key : '');
            badge.textContent = st.text;

            var started = adCurrent && adCurrent.start ? adCurrent.start <= new Date() : false;
            var active = st.key === 'approved' || st.key === 'pending';
            var canCancel = active && !started && !isStaff;
            setHidden('adCancelBtn', !canCancel);
            setHidden('adNoShow', !(active && started));
            setHidden('adDone', !(active && started));
            setHidden('adHint', !(active && !started));
            // Altta gösterilecek düğme yoksa alt çubuk da gizlenir
            setHidden('adFoot', !(canCancel || (active && started)));
            if (adEl('cancelConfirm')) adEl('cancelConfirm').classList.add('hidden');
        }

        function showAppointmentDetailLoading(id) {
            adCurrent = { id: id, status: null, start: null };
            adEl('adId').value = id || '';
            setText('apptDetailTitle', ' ');
            setText('adInitials', '');
            setHidden('adContact', true);
            setHidden('adSub', true);
            setHidden('adActionError', true);
            adSetBusy(false);
            adState('loading');
        }

        function fillAppointmentDetail(data) {
            if (!data) { showAppointmentDetailError('Randevu bulunamadı.'); return; }
            var c = data.customerInfo || {};
            var start = new Date(data.startAt);
            var end = new Date(data.endAt);
            var saat = { hour: '2-digit', minute: '2-digit' };
            var dakika = Math.round((end - start) / 60000);

            adCurrent = { id: data.id != null ? data.id : (adCurrent && adCurrent.id), status: data.status, start: start };
            adEl('adId').value = adCurrent.id || '';

            // Müşteri
            var name = c.fullName || 'İsimsiz müşteri';
            setText('apptDetailTitle', name);
            setText('adInitials', adInitials(name));

            // Adın altında soluk: telefon · e-posta (hangisi varsa)
            var contact = [adPhoneText(c.phone), c.email].filter(Boolean);
            var contactEl = adEl('adContact');
            if (contactEl) {
                contactEl.hidden = contact.length === 0;
                contactEl.innerHTML = contact.map(function (x) { return '<span>' + adEsc(x) + '</span>'; })
                    .join('<span aria-hidden="true">·</span>');
            }

            // Varsa "N. randevusu" (API'de customerInfo.appointmentCount olursa)
            var count = c.appointmentCount;
            setHidden('adSub', !count);
            setText('adSub', count ? count + '. randevusu' : '');

            // Hızlı iletişim
            adLink('adCall', c.phone ? 'tel:' + adDigits(c.phone) : null);
            adLink('adMessage', c.phone ? 'sms:' + adDigits(c.phone) : null);
            adLink('adMail', c.email ? 'mailto:' + c.email : null);

            // Randevu özeti: "Cumartesi, 21 Kasım" (tarayıcıdan bağımsız aynı sıra)
            setText('adTime', start.toLocaleTimeString('tr-TR', saat) + '–' + end.toLocaleTimeString('tr-TR', saat));
            var yil = start.getFullYear() !== new Date().getFullYear() ? ' ' + start.getFullYear() : '';
            setText('adDate', AD_DAYS[start.getDay()] + ', ' + start.getDate() + ' ' + AD_MONTHS[start.getMonth()] + yil);
            setText('adService', (data.serviceInfo || '-') + (dakika > 0 ? ' · ' + adDuration(dakika) : ''));
            var price = Number(data.price);
            setText('adPrice', data.price == null || isNaN(price) ? '-' : '₺' + price.toLocaleString('tr-TR'));   // çalışan modunda bu satır yok

            // Çalışan (JSON'da: staff + staffColor; staffName ya da staffInfo.fullName / staffInfo.color da olur)
            var staffName = data.staff || data.staffName || (data.staffInfo && data.staffInfo.fullName);
            var staffColor = data.staffColor || (data.staffInfo && data.staffInfo.color);
            setHidden('adStaffLabel', !staffName);
            setHidden('adStaffRow', !staffName);
            setText('adStaff', staffName || '');
            var dot = adEl('adStaffDot');
            if (dot) dot.style.setProperty('--c', staffColor || '#8a8f98');

            // Not
            setText('adNote', data.customerNote || '');
            setHidden('adNoteBox', !data.customerNote);

            adState('content');
            adApplyStatus(data.status);
            // Müşteri indirimi uygulandıysa göster

            var reward = document.getElementById('adReward');
            if (reward) {
                var rate = data.rewardDiscountRate;
                document.getElementById('adRewardText').textContent = rate ? '%' + rate + ' müşteri indirimi uygulandı' : '';
                reward.style.display = rate ? 'flex' : 'none';
            }
        }

        function showAppointmentDetailError(message) {
            setText('adError', message || 'Randevu bilgileri yüklenemedi. Tekrar dene.');
            adState('error');
        }

        // ---- Düğmeler: olay yayınlar, fetch'i sen bağlarsın ----
        function adSetBusy(on) {
            ['adCancelConfirm', 'adNoShow', 'adDone', 'adCancelBtn'].forEach(function (id) {
                var b = adEl(id);
                if (b) b.disabled = !!on;
            });
        }
        dlg.querySelectorAll('[data-appt-mark]').forEach(function (b) {
            b.addEventListener('click', function () {
                if (!adCurrent) return;
                setHidden('adActionError', true);
                adSetBusy(true);
                document.dispatchEvent(new CustomEvent('appt:mark', { detail: { id: adCurrent.id, value: Number(b.dataset.apptMark) } }));
            });
        });
        if (adEl('adCancelConfirm')) adEl('adCancelConfirm').addEventListener('click', function () {
            if (!adCurrent || isStaff) return;
            setHidden('adActionError', true);
            adSetBusy(true);
            var reasonEl = adEl('cancelReason');                                  // sayfada sebep alanı yoksa null
            document.dispatchEvent(new CustomEvent('appt:cancel', {
                detail: { id: adCurrent.id, reason: reasonEl ? reasonEl.value.trim() : '' }
            }));
        });
        // Karta tıklanınca önce "yükleniyor" göster (fetch'i sayfadaki kendi dinleyicin başlatır)
        document.addEventListener('click', function (e) {
            var card = e.target.closest('[data-open="apptDetail"][data-appt-id]');
            if (card) showAppointmentDetailLoading(card.dataset.apptId);
        }, true);

        // ---- Dışarıya açılanlar ----
        window.fillAppointmentDetail = fillAppointmentDetail;
        window.showAppointmentDetailError = showAppointmentDetailError;
        window.ApptDetail = {
            // İşlem başarılı olunca: pencere ve takvimdeki kart güncellenir
            setStatus: function (code) {
                if (!adCurrent) return;
                adCurrent.status = Number(code);
                adSetBusy(false);
                setHidden('adActionError', true);
                adApplyStatus(adCurrent.status);
                var key = (AD_STATUS[code] || {}).key;
                document.querySelectorAll('.cal-event[data-appt-id="' + adCurrent.id + '"]').forEach(function (card) {
                    card.classList.remove('is-cancelled', 'is-done', 'is-noshow');
                    if (key === 'cancelled') card.classList.add('is-cancelled');
                    if (key === 'completed') card.classList.add('is-done');
                    if (key === 'noshow') card.classList.add('is-noshow');
                });
            },
            showActionError: function (message) {
                adSetBusy(false);
                setText('adActionError', message || 'İşlem yapılamadı. Tekrar dene.');
                setHidden('adActionError', false);
            },
            currentId: function () { return adCurrent && adCurrent.id; }
        };
    })();

    // --- Görünüm değişince başlıktaki tarihi değiştir ---
    // Günlük metin sayfadan gelen ilk metindir; haftalık metin data-week-label'dan okunur.
    var label = document.getElementById('calLabel');
    var dayText = label ? label.textContent : '';
    if (!document.getElementById('calData')) document.querySelectorAll('.seg [data-target]').forEach(function (b) {
        b.addEventListener('click', function () {
            if (!label) return;
            label.textContent = b.dataset.target === '#weekView'
                ? (label.dataset.weekLabel || dayText)
                : dayText;
        });
    });

    // --- Yönetici takvimi: gün / hafta gezinmesi (sayfa yenilenmez) ---
    // Düğmeler: data-cal-nav="-1 | 0 | 1". Günlükte 1 gün, haftalıkta 7 gün kayar.
    // Her hafta bir kere istenir: sayfadaki getWeekAppointments(pazartesi, buHaftaMi) liste ya da null döner.
    if (Panel) (function () {
        var C = Panel.C;
        var date = C.date;
        var weeks = {};                                  // pazartesi -> { state, list }
        var initialDay = C.date, initialAppts = C.appts; // ilk gün sayfayla birlikte geldi
        var grid = document.getElementById('dayGrid');
        var weekView = document.getElementById('weekView');
        var label = document.getElementById('calLabel');

        function isWeek() { return weekView && !weekView.hidden; }
        function wk(m) { return weeks[m] || (weeks[m] = { state: 'none', list: null }); }

        function dayAppts(key) {
            var w = wk(Panel.mondayOf(key));
            if (w.state === 'ready') return w.list;
            if (key === initialDay) return initialAppts;
            return null;
        }

        function show() {
            var monday = Panel.mondayOf(date), w = wk(monday);
            if (label) label.textContent = isWeek() ? Panel.weekLabel(monday) : Panel.dayLabel(date);
            var nd = document.getElementById('newDate');           // "Randevu ekle" varsayılan tarihi
            if (nd) nd.value = date;

            if (isWeek()) {
                if (w.state === 'ready') {
                    window.Calendar.setWeekData(Panel.weekData(monday, w.list));
                    window.Calendar.setWeekAppointments(w.list);
                } else if (w.state === 'error') {
                    window.Calendar.setWeekData(Panel.weekData(monday, []));
                    window.Calendar.setWeekError('Randevular yüklenemedi. Sayfayı yenileyip tekrar deneyin.');
                } else {
                    window.Calendar.setWeekData(Panel.weekData(monday, []));
                    window.Calendar.setWeekLoading(true);
                }
            } else if (grid) {
                var appts = dayAppts(date);
                grid.innerHTML = Panel.dayHtml(date, appts);
                prepareDay();
                applyFilter();
            }
            if (isWeek() || !dayAppts(date)) load(monday);
        }

        async function load(monday) {
            var w = wk(monday);
            if (w.state === 'loading' || w.state === 'ready') return;
            if (typeof window.getWeekAppointments !== 'function') return;
            w.state = 'loading';
            var list = null;
            try { list = await window.getWeekAppointments(monday, monday === Panel.mondayOf(C.today)); }
            catch (e) { console.error(e); }
            if (list) { w.list = list; w.state = 'ready'; } else w.state = 'error';
            if (Panel.mondayOf(date) === monday) show();
        }

        document.querySelectorAll('[data-cal-nav]').forEach(function (b) {
            b.addEventListener('click', function () {
                var step = Number(b.dataset.calNav);
                date = step === 0 ? C.today : Panel.addDays(date, step * (isWeek() ? 7 : 1));
                show();
            });
        });
        // Gün / Hafta düğmeleri: görünüm değiştikten sonra (panel.js gizle/göster yaptıktan sonra) çiz
        document.querySelectorAll('.seg [data-target]').forEach(function (b) {
            b.addEventListener('click', function () { setTimeout(show, 0); });
        });
        // Haftalık görünümde bir güne tıklanırsa (ileride): Calendar.showDay(key)
        window.Calendar.showDay = function (key) { date = key; show(); };

        if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', show);
        else show();
    })();
})();

// =====================================================================
// Takvimim (çalışan takvimi) — SADECE ARAYÜZ: gün akışı, haftalık ızgara, hafta geçişi, izin penceresi.
// Sadece #scRoot olan sayfada çalışır (yönetici takviminde hiçbir şey yapmaz).
// Veri: sayfadaki #scData JSON'u. Başka haftalar sayfadaki getWeekAppointments(pazartesi, buHaftaMi) ile istenir.
// Durum güncellenince sayfadan Takvim.setStatus(id, durum) çağrılır.
// =====================================================================
// ================= Takvimim: çizim (sadece arayüz) =================
// Durumlar: 1 Onaylandı, 2 İptal, 3 Tamamlandı, 4 Gelmedi
var Takvim = (function () {
    var CANCELLED = 2, DONE = 3, NOSHOW = 4;
    var root = document.getElementById('scRoot');
    if (!root) return null;
    var C = JSON.parse(document.getElementById('scData').textContent);
    var dayEl = document.getElementById('scDay');
    var weekEl = document.getElementById('scWeek');
    var label = document.getElementById('calLabel');
    var view = root.dataset.view;
    var day = root.dataset.day;

    // Haftalar: Pazartesi tarihi → { state: none | loading | ready | error, appts }
    // Bu hafta için başta sadece bugünün randevuları var (Model'den).
    var monday = C.monday;
    var weeks = {};
    weeks[C.monday] = { state: 'none', appts: C.appts };
    function wk() { return weeks[monday] || (weeks[monday] = { state: 'none', appts: [] }); }

    // İzin talepleri (İzinlerim penceresi): 1 Bekliyor, 2 Onaylandı, 3 Reddedildi.
    // Takvime izin olarak sadece onaylılar çizilir (C.offs); bekleyenler sadece işaretlenir.
    var LV_PENDING = 1, LV_APPROVED = 2, LV_REJECTED = 3;
    var leaves = C.leaves || [];
    var lvTab = 'pending';
    // Tam gün izin "başlangıç 00:00 → bitişten sonraki gün 00:00" olarak saklanır: son gün, bitişten bir önceki gündür
    function lvLastDay(l) {
        var end = String(l.endAt);
        if (end.slice(11, 16) === '00:00' && end > String(l.startAt)) return addDays(end.slice(0, 10), -1);
        return end.slice(0, 10);
    }
    function pendingOn(key) {
        return leaves.some(function (l) {
            return +l.status === LV_PENDING && String(l.startAt).slice(0, 10) <= key && lvLastDay(l) >= key;
        });
    }

    // ---- Yardımcılar ----
    function esc(s) { return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]; }); }
    function pad(n) { return (n < 10 ? '0' : '') + n; }
    function parse(s) {                       // "2026-11-26T10:30:00" → yerel tarih
        var p = String(s).slice(0, 19).split(/[-T:]/);   // sondaki salise / saat dilimi atılır
        return new Date(+p[0], +p[1] - 1, +p[2], +(p[3] || 0), +(p[4] || 0), +(p[5] || 0));
    }
    function dayStart(key) { return parse(key + 'T00:00:00'); }
    function hoursOn(s, key) { return (parse(s) - dayStart(key)) / 3600000; }
    function hm(h) { var m = Math.round(h * 60); return pad(Math.floor(m / 60)) + ':' + pad(m % 60); }
    function dur(h) {
        var m = Math.round(h * 60);
        if (m < 60) return m + ' dk';
        return m % 60 === 0 ? (m / 60) + ' sa' : Math.floor(m / 60) + ' sa ' + (m % 60) + ' dk';
    }
    // ---- Tarihler ----
    var DAYS = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
    var SHORT = ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'];
    var MONTHS = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'];
    function toKey(d) { return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()); }
    function addDays(key, n) { var d = dayStart(key); d.setDate(d.getDate() + n); return toKey(d); }
    function buildDays(m) {
        var list = [];
        for (var i = 0; i < 7; i++) {
            var d = dayStart(addDays(m, i));
            list.push({ key: toKey(d), dow: d.getDay(), num: d.getDate(), shortName: SHORT[d.getDay()],
                        label: DAYS[d.getDay()] + ', ' + d.getDate() + ' ' + MONTHS[d.getMonth()] });
        }
        return list;
    }
    function weekLabel() {
        var a = dayStart(days[0].key), b = dayStart(days[6].key);
        var text = a.getMonth() === b.getMonth()
            ? a.getDate() + '–' + b.getDate() + ' ' + MONTHS[b.getMonth()]
            : a.getDate() + ' ' + MONTHS[a.getMonth()].slice(0, 3) + ' – ' + b.getDate() + ' ' + MONTHS[b.getMonth()].slice(0, 3);
        return b.getFullYear() !== dayStart(C.today).getFullYear() ? text + ' ' + b.getFullYear() : text;
    }
    var days = buildDays(monday);
    function dayOf(key) { return days.filter(function (d) { return d.key === key; })[0]; }
    function statusClass(s) { return s === DONE ? 'is-done' : s === NOSHOW ? 'is-noshow' : s === CANCELLED ? 'is-cancelled' : ''; }
    function statusText(s) { return s === DONE ? 'Tamamlandı' : s === NOSHOW ? 'Gelmedi' : s === CANCELLED ? 'İptal' : ''; }
    function known(key) { return wk().state === 'ready' || (key === C.today && monday === C.monday); }

    // ---- Bir günün hesabı: randevu / izin / mola / boş (15 dk altı boşluk gösterilmez) ----
    function compute(key) {
        var d = dayOf(key);
        var open = C.open[String(d.dow)] || [];
        var leaves = [];
        C.offs.forEach(function (t) {
            var s = hoursOn(t[0], key), e = hoursOn(t[1], key);
            open.forEach(function (o) {
                var a = Math.max(s, o[0]), b = Math.min(e, o[1]);
                if (b > a) leaves.push([a, b]);
            });
        });
        var list = wk().appts.filter(function (a) { return String(a.startAt).slice(0, 10) === key; });

        var items = [];
        list.forEach(function (a) { items.push({ kind: 'appt', s: hoursOn(a.startAt, key), e: hoursOn(a.endAt, key), a: a }); });
        leaves.forEach(function (l) { items.push({ kind: 'leave', s: l[0], e: l[1] }); });
        for (var i = 1; i < open.length; i++)
            if (open[i][0] > open[i - 1][1]) items.push({ kind: 'break', s: open[i - 1][1], e: open[i][0] });

        var busy = list.filter(function (a) { return +a.status !== CANCELLED; })
            .map(function (a) { return [hoursOn(a.startAt, key), hoursOn(a.endAt, key)]; })
            .concat(leaves)
            .sort(function (x, y) { return x[0] - y[0]; });
        open.forEach(function (o) {
            var cur = o[0];
            busy.filter(function (b) { return b[1] > o[0] && b[0] < o[1]; }).forEach(function (b) {
                var gapEnd = Math.min(b[0], o[1]);
                if (gapEnd - cur >= 0.25) items.push({ kind: 'free', s: cur, e: gapEnd });
                cur = Math.max(cur, b[1]);
            });
            if (o[1] - cur >= 0.25) items.push({ kind: 'free', s: cur, e: o[1] });
        });
        items.sort(function (x, y) { return x.s - y.s || (x.kind === 'appt' ? -1 : y.kind === 'appt' ? 1 : 0); });

        var active = items.filter(function (x) { return x.kind === 'appt' && +x.a.status !== CANCELLED; });
        var isToday = key === C.today, isPast = key < C.today;
        return {
            d: d, key: key, open: open, items: items, count: active.length,
            isToday: isToday, isPast: isPast, isWorkday: open.length > 0,
            fullLeave: open.length > 0 && open.every(function (o) { return leaves.some(function (l) { return l[0] <= o[0] && l[1] >= o[1]; }); }),
            free: items.filter(function (x) { return x.kind === 'free'; }).reduce(function (sum, x) {
                return sum + (isToday ? Math.max(0, x.e - Math.max(x.s, C.nowH)) : x.e - x.s);
            }, 0),
            next: isToday ? (active.filter(function (x) { return x.s > C.nowH; })[0] || {}).a : null
        };
    }

    function loading(text) { return '<div class="sc-empty">' + text + '</div>'; }
    function loadError() {
        return '<div class="sc-empty">Randevular yüklenemedi. <button type="button" class="sc-retry" data-sc-retry>Tekrar dene</button></div>';
    }

    // ---- Gün ----
    function renderDay() {
        if (!known(day)) { dayEl.innerHTML = wk().state === 'error' ? loadError() : loading('Randevular yükleniyor…'); return; }
        var x = compute(day), h = '';
        if (pendingOn(day)) h += '<div class="sc-pending"><i aria-hidden="true"></i>Bu gün için izin talebin onay bekliyor</div>';
        if (!x.isWorkday) h += '<div class="sc-empty">Çalışma günün değil.</div>';
        else if (x.fullLeave) h += '<div class="sc-empty sc-empty-leave">' + (x.isToday ? 'Bugün izinlisin.' : 'Bu gün izinlisin.') + '</div>';
        else {
            h += '<div class="sc-chips"><span class="sc-chip">' + x.count + ' randevu</span>';
            if (x.free > 0 && !x.isPast) h += '<span class="sc-chip is-free">' + dur(x.free) + ' boş</span>';
            h += '<span class="sc-chip is-plain">' + x.open.map(function (o) { return hm(o[0]) + '–' + hm(o[1]); }).join(', ') + '</span></div>';
        }

        if (x.items.length) {
            var last = Math.max.apply(null, x.items.map(function (i) { return i.e; }));
            var nowShown = !x.isToday || C.nowH < x.items[0].s - 1 || C.nowH > last + 1;
            var nowRow = '<li class="sc-now"><span>Şu an ' + esc(C.nowText) + '</span></li>';
            h += '<ol class="sc-list">';
            x.items.forEach(function (it) {
                if (!nowShown && it.s > C.nowH) { nowShown = true; h += nowRow; }
                if (it.kind === 'appt') {
                    var a = it.a, st = +a.status, txt = statusText(st);
                    h += '<li><button type="button" class="sc-item is-appt ' + statusClass(st) + '" style="--c:' + esc(C.color) + '" data-open="apptDetail" data-appt-id="' + esc(a.id) + '">' +
                        '<span class="sc-time">' + hm(it.s) + '</span>' +
                        '<span class="sc-main"><span class="sc-title">' + esc(a.customer) + '</span>' +
                        '<span class="sc-meta">' + (a.service ? esc(a.service) + ' · ' : '') + dur(it.e - it.s) + '</span>' + apptSourceHtml(a.source, 'inline') + '</span>' +
                        (txt ? '<span class="sc-badge">' + txt + '</span>' : '') +
                        '</button></li>';
                } else {
                    var past = x.isPast || (x.isToday && it.e <= C.nowH);
                    var text = it.kind === 'free' ? 'Boş' : it.kind === 'break' ? 'Mola' : 'İzinli';
                    h += '<li class="sc-item is-' + it.kind + (past ? ' is-past' : '') + '"><span class="sc-time">' + hm(it.s) + '</span>' +
                        '<span class="sc-main"><span class="sc-title">' + text + ' · ' + dur(it.e - it.s) + '</span></span></li>';
                }
            });
            if (!nowShown) h += nowRow;
            h += '</ol>';
        }
        dayEl.innerHTML = h;
    }

    // ---- Hafta: 7 sütunlu saat ızgarası (yönetici takvimiyle aynı dil) ----
    function renderWeek() {
        if (wk().state !== 'ready') { weekEl.innerHTML = wk().state === 'error' ? loadError() : loading('Randevular yükleniyor…'); return; }
        var all = days.map(function (d) { return compute(d.key); });

        // Saat aralığı: haftanın mesaileri + randevuları, tam saate yuvarlanır (veri yoksa 09–18)
        var starts = [], ends = [];
        all.forEach(function (x) {
            x.open.forEach(function (o) { starts.push(o[0]); ends.push(o[1]); });
            x.items.forEach(function (it) { if (it.kind === 'appt') { starts.push(it.s); ends.push(it.e); } });
        });
        var R0 = starts.length ? Math.max(0, Math.floor(Math.min.apply(null, starts))) : 9;
        var R1 = ends.length ? Math.min(24, Math.ceil(Math.max.apply(null, ends))) : 18;
        function pos(s, e) { return '--s:' + (s - R0).toFixed(4) + ';--e:' + (e - R0).toFixed(4); }

        var h = '<div class="sc-wg" style="--rows:' + (R1 - R0) + '">';

        // Başlıklar
        h += '<div></div>';
        all.forEach(function (x) {
            var sub = !x.isWorkday ? 'Kapalı' : x.fullLeave ? 'İzinli' : (x.count ? x.count + ' randevu' : 'Boş');
            h += '<button type="button" class="sc-wh' + (x.isToday ? ' is-today' : '') + (pendingOn(x.key) ? ' is-pending' : '') + '" data-sc-day="' + x.key + '"' + (pendingOn(x.key) ? ' title="İzin talebin onay bekliyor"' : '') + '>' +
                '<span class="a">' + esc(x.d.shortName) + '</span><span class="b">' + x.d.num + '</span><span class="c">' + sub + '</span></button>';
        });

        // Saat cetveli
        h += '<div class="sc-wr">';
        for (var t = R0; t < R1; t++) h += '<div>' + pad(t) + ':00</div>';
        h += '</div>';

        // Gün sütunları
        all.forEach(function (x) {
            h += '<div class="sc-wc' + (x.isPast ? ' is-past' : '') + '">';

            // Mesai dışı
            var cur = R0;
            x.open.forEach(function (o) {
                if (o[0] > cur) h += '<i class="sc-wo" style="' + pos(cur, o[0]) + '"></i>';
                cur = Math.max(cur, o[1]);
            });
            if (cur < R1) h += '<i class="sc-wo" style="' + pos(cur, R1) + '"></i>';

            x.items.forEach(function (it) {
                var s = Math.max(it.s, R0), e = Math.min(it.e, R1);
                if (e <= s) return;
                if (it.kind === 'leave') {
                    h += '<div class="sc-wl" style="' + pos(s, e) + '">' + (e - s >= 0.75 ? '<span>İzinli</span>' : '') + '</div>';
                } else if (it.kind === 'appt') {
                    var a = it.a, short = e - s < 0.75;
                    h += '<button type="button" class="sc-we ' + statusClass(+a.status) + (short ? ' is-short' : '') + '" style="' + pos(s, e) + ';--c:' + esc(C.color) + '"' +
                        ' data-open="apptDetail" data-appt-id="' + esc(a.id) + '" title="' + hm(it.s) + '–' + hm(it.e) + ' · ' + esc(a.customer) + (a.service ? ' · ' + esc(a.service) : '') + '">' +
                        '<span class="n">' + esc(a.customer) + '</span><span class="m">' + hm(it.s) + (short ? '' : '<span class="to">–' + hm(it.e) + '</span>') + '</span>' + apptSourceHtml(a.source, (e - s) >= 1.5 ? 'line' : 'icon') + '</button>';
                }
            });

            if (x.isToday && C.nowH >= R0 && C.nowH <= R1) h += '<i class="sc-wn" style="--s:' + (C.nowH - R0).toFixed(4) + '"></i>';
            h += '</div>';
        });

        weekEl.innerHTML = h + '</div>';
    }

    // ---- Gün şeridi: seçili gün, kapalı günler, randevu noktası ----
    function renderStrip() {
        document.getElementById('scStrip').innerHTML = days.map(function (d) {
            var x = compute(d.key);
            var cls = (d.key === C.today ? ' is-today' : '') + (d.key === day ? ' is-selected' : '') + (!x.isWorkday || x.fullLeave ? ' is-off' : '');
            if (pendingOn(d.key)) cls += ' is-pending';
            return '<button type="button" class="sc-strip-day' + cls + '" data-sc-day="' + d.key + '" role="tab" aria-selected="' + (d.key === day) + '">' +
                '<span class="sc-strip-name">' + d.shortName + '</span><span class="sc-strip-num">' + d.num + '</span>' +
                '<span class="sc-strip-dot' + (known(d.key) && x.count > 0 ? '' : ' is-empty') + '" aria-hidden="true"></span></button>';
        }).join('');
    }

    function render() {
        root.querySelectorAll('[data-sc-view]').forEach(function (b) {
            var on = b.dataset.scView === view;
            b.classList.toggle('is-active', on);
            b.setAttribute('aria-pressed', on);
        });
        root.classList.toggle('is-week', view === 'week');
        document.getElementById('scDayView').hidden = view !== 'day';
        document.getElementById('scWeekView').hidden = view !== 'week';
        if (label) label.textContent = view === 'week' ? weekLabel() : dayOf(day).label;
        renderStrip();
        if (view === 'day') renderDay(); else renderWeek();
        if (view === 'week' || !known(day)) ensureWeek();
    }

    // ---- Haftalık randevular: her hafta bir kere istenir ----
    async function ensureWeek() {
        var m = monday, w = wk();
        if (w.state === 'loading' || w.state === 'ready') return;
        w.state = 'loading';
        // İstek sayfadaki getWeekAppointments(pazartesi, buHaftaMi) ile yapılır: liste ya da hata durumunda null döner
        var list = null;
        try { list = await window.getWeekAppointments(m, m === C.monday); }
        catch (e) { console.error(e); }
        if (list) { w.appts = list; w.state = 'ready'; }
        else w.state = 'error';
        if (m === monday) render();      // bu arada başka haftaya geçildiyse çizme
    }

    // ---- İzinlerim penceresi ----
    var MONTHS_SHORT = ['Oca', 'Şub', 'Mar', 'Nis', 'May', 'Haz', 'Tem', 'Ağu', 'Eyl', 'Eki', 'Kas', 'Ara'];
    var MONTHS_LONG = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'];
    var DAYS_LONG = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
    function lvDay(s) { return String(s).slice(0, 10); }
    function lvTime(s) { return String(s).slice(11, 16); }
    function lvFull(l) { return lvTime(l.startAt) === '00:00' && (lvTime(l.endAt) === '00:00' || lvTime(l.endAt) >= '23:59'); }
    function lvDays(l) { return Math.round((dayStart(lvLastDay(l)) - dayStart(lvDay(l.startAt))) / 86400000) + 1; }
    // Başlık: "3 Aralık, Çarşamba" ya da "15–17 Aralık"
    function lvTitle(l) {
        var d1 = dayStart(lvDay(l.startAt)), d2 = dayStart(lvLastDay(l));
        if (lvDays(l) === 1) return d1.getDate() + ' ' + MONTHS_LONG[d1.getMonth()] + ', ' + DAYS_LONG[d1.getDay()];
        return d1.getDate() + (d1.getMonth() === d2.getMonth() ? '' : ' ' + MONTHS_LONG[d1.getMonth()]) + '–' + d2.getDate() + ' ' + MONTHS_LONG[d2.getMonth()];
    }
    // Alt satır: "Tam gün · Doktor randevusu" / "14:00–17:00" / "3 gün"
    function lvMeta(l) {
        var when = lvDays(l) > 1 ? lvDays(l) + ' gün' : (lvFull(l) ? 'Tam gün' : lvTime(l.startAt) + '–' + lvTime(l.endAt));
        return when + (l.reason ? ' · ' + l.reason : '');
    }
    function lvGroup(l) {
        var st = +l.status;
        return st === LV_PENDING ? 'pending' : st === LV_APPROVED ? 'approved' : 'rejected';
    }
    var LV_PILL = { pending: ['is-pending', 'Bekliyor'], approved: ['is-approved', 'Onaylı'], rejected: ['is-rejected', 'Reddedildi'] };

    function renderLeaves() {
        var counts = { pending: 0, approved: 0, rejected: 0 };
        leaves.forEach(function (l) { counts[lvGroup(l)]++; });

        var badge = document.getElementById('lvBadge');
        // Bekleyen talep varsa düğmenin köşesinde yeşil nokta (sayı yazmaz)
        if (badge) {
            badge.hidden = counts.pending === 0;
            badge.title = counts.pending + ' talep onay bekliyor';
            badge.setAttribute('aria-label', badge.title);
        }

        var listEl = document.getElementById('lvList');
        if (!listEl) return;
        document.querySelectorAll('[data-lv-tab]').forEach(function (b) {
            var on = b.dataset.lvTab === lvTab;
            b.classList.toggle('is-active', on);
            b.setAttribute('aria-pressed', on);
            var n = b.querySelector('[data-lv-count]');
            if (n) n.textContent = counts[b.dataset.lvTab] || '';
        });
        var used = document.getElementById('lvUsed');
        if (used) {
            var uh = C.usedHours || 0;
            var gun = Math.floor(uh / 24), saat = Math.round((uh % 24) * 100) / 100;
            used.textContent = 'Bu yıl kullanılan: ' + gun + ' gün' + (saat > 0 ? ' ' + String(saat).replace('.', ',') + ' saat' : '');
        }

        var list = leaves.filter(function (l) { return lvGroup(l) === lvTab; })
            .sort(function (x, y) { return lvTab === 'rejected' ? (x.startAt < y.startAt ? 1 : -1) : (x.startAt > y.startAt ? 1 : -1); });
        if (!list.length) {
            listEl.innerHTML = '<li class="lv-empty">' +
                (lvTab === 'pending' ? 'Bekleyen talebin yok.' : lvTab === 'approved' ? 'Onaylı iznin yok.' : 'Reddedilen talebin yok.') + '</li>';
            return;
        }
        listEl.innerHTML = list.map(function (l) {
        var pill = LV_PILL[lvGroup(l)];
        var past = lvLastDay(l) < C.today;
        var n = +l.appointmentCount || 0;      
        var d1 = dayStart(lvDay(l.startAt));
        var title = lvDays(l) === 1 ? DAYS_LONG[d1.getDay()] : lvTitle(l);
        return '<li class="lv-card is-' + lvGroup(l) + (past ? ' is-past' : '') + '">' +
            '<div class="lv-date">' +
                '<span class="lv-date-m">' + MONTHS_SHORT[d1.getMonth()].toLocaleUpperCase('tr-TR') + '</span>' +
                '<span class="lv-date-d">' + d1.getDate() + '</span>' +
            '</div>' +
            '<div class="lv-body">' +
                '<div class="lv-row"><span class="lv-title" title="' + esc(lvTitle(l)) + '">' + esc(title) + '</span>' +
                '<span class="lv-pill ' + pill[0] + '">' + (past && +l.status === LV_APPROVED ? 'Kullanıldı' : pill[1]) + '</span></div>' +
                '<p class="lv-meta">' + esc(lvMeta(l)) + '</p>' +
                (n > 0 && +l.status === LV_PENDING ? '<p class="lv-warn">Bu tarihlerde ' + n + ' randevun var</p>' : '') +
                (l.note && +l.status === LV_REJECTED ? '<p class="lv-meta">Yönetici: ' + esc(l.note) + '</p>' : '') +
                (+l.status === LV_PENDING ? '<button type="button" class="lv-withdraw" data-lv-withdraw="' + esc(l.id) + '">Talebi geri çek</button>' : '') +
            '</div>' +
            '</li>';
        }).join('');
    }
    // İzinlerim çekmecesi: 'list' (liste) ya da 'form' (izin iste) görünümü
    function lvShowView(name) {
        document.querySelectorAll('[data-lv-view]').forEach(function (v) {
            v.hidden = v.dataset.lvView !== name;
        });
        var form = document.getElementById('leaveForm');
        if (name === 'list' && form) {
            form.reset();                                          // geri dönünce form temizlensin
            var hours = document.getElementById('lvHours');
            if (hours) hours.hidden = true;                        // "Tam gün" tekrar işaretli, saatler gizli
            var err = document.getElementById('lvError');
            if (err) err.hidden = true;
        }
        if (name === 'form') {
            var first = document.getElementById('lvStart');
            if (first) first.focus();
        }
    }
    // Çekmece kapanıp tekrar açıldığında hep listeyle başlasın
    var lvDrawer = document.getElementById('myLeaves');
    if (lvDrawer) lvDrawer.addEventListener('close', function () { lvShowView('list'); });

    document.addEventListener('click', function (e) {
        var tab = e.target.closest('[data-lv-tab]');
        if (tab) { lvTab = tab.dataset.lvTab; renderLeaves(); return; }

        // "Yeni izin iste": aynı çekmecede forma geç; "İzinlerim" / "Vazgeç": listeye dön
        if (e.target.closest('[data-lv-new]')) { lvShowView('form'); return; }
        if (e.target.closest('[data-lv-back]')) { lvShowView('list'); return; }

        // Geri çek: olay yayınlar, isteği sayfadaki kod atar; bitince Takvim.removeLeave(id) ya da Takvim.leaveError(id, mesaj)
        var del = e.target.closest('[data-lv-withdraw]');
        if (del) {
            if (del.disabled) return;
            del.disabled = true;
            var err = document.getElementById('lvListError');
            if (err) err.hidden = true;
            document.dispatchEvent(new CustomEvent('leave:withdraw', { detail: { id: del.dataset.lvWithdraw } }));
        }
    });

    root.addEventListener('click', function (e) {
        var v = e.target.closest('[data-sc-view]');
        if (v) { view = v.dataset.scView; render(); return; }
        if (e.target.closest('[data-sc-retry]')) { wk().state = 'none'; render(); return; }
        var nav = e.target.closest('[data-sc-nav]');
        if (nav) {
            var n = +nav.dataset.scNav;
            if (n === 0) { monday = C.monday; day = C.today; }
            else { monday = addDays(monday, 7 * n); day = addDays(day, 7 * n); }
            days = buildDays(monday);
            render();
            return;
        }
        var d = e.target.closest('[data-sc-day]');
        if (d) { day = d.dataset.scDay; view = 'day'; render(); }
    });

    // İlk çizim sayfa tamamen yüklenince: sayfadaki getWeekAppointments önce tanımlanmış olsun
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', render);
    else render();
    renderLeaves();

    return {
        // Durum güncellenince listedeki satır da değişsin
        setStatus: function (id, status) {
            Object.keys(weeks).forEach(function (k) {
                weeks[k].appts.forEach(function (a) { if (String(a.id) === String(id)) a.status = +status; });
            });
            render();
        },
        // Geri çekme başarılı: talep listeden ve takvimdeki işaretten kalkar
        removeLeave: function (id) {
            leaves = leaves.filter(function (l) { return String(l.id) !== String(id); });
            renderLeaves();
            render();
        },
        // Geri çekme başarısız: düğme tekrar açılır, mesaj pencerede görünür
        leaveError: function (id, message) {
            var btn = document.querySelector('[data-lv-withdraw="' + id + '"]');
            if (btn) btn.disabled = false;
            var err = document.getElementById('lvListError');
            if (err) { err.textContent = message || 'Talep geri çekilemedi.'; err.hidden = false; }
        },
        // İzin listesini dışarıdan vermek istersen (ör. fetch ile)
        setLeaves: function (list) {
            leaves = list || [];
            renderLeaves();
            render();
        }
    };
})();

// ---- İzin penceresi: "Tam gün" kapalıysa saat alanları görünür (sadece arayüz) ----
(function () {
    var full = document.getElementById('lvFullDay');
    var hours = document.getElementById('lvHours');
    var start = document.getElementById('lvStart');
    var end = document.getElementById('lvEnd');
    if (!full || !hours) return;
    full.addEventListener('change', function () { hours.hidden = full.checked; });
    start.addEventListener('change', function () {
        end.min = start.value;
        if (!end.value || end.value < start.value) end.value = start.value;
    });
})();
// Günlük takvimde "şimdi" çizgisini her dakika ilerlet
(function () {
    var dataEl = document.getElementById('calData');
    if (!dataEl) return;

    var C = JSON.parse(dataEl.textContent);
    var startH = C.nowH;        // sayfa açıldığındaki işletme saati (saat cinsinden, örn. 8.75)
    var loadedAt = Date.now();  // o andaki tarayıcı zamanı

    // Şu anki işletme saati = açılıştaki saat + geçen süre
    function bizHours() {
        return startH + (Date.now() - loadedAt) / 3600000;
    }

    function tick() {
        var h = bizHours();
        if (h >= 24) { location.reload(); return; }   // gün değişti, sayfayı yenile

        var line = document.querySelector('#dayGrid .cal-now');
        if (!line) return;                            // bugün görünmüyorsa çizgi yok
        line.style.setProperty('--start', h.toFixed(4));
    }

    setInterval(tick, 30000);   // yarım dakikada bir güncelle
})();