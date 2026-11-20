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

    // --- Her sütuna boş saat düğmeleri ekle ---
    // Müsaitlik kuralıyla aynı: saatler sabit ızgarada üretilir (step 15 ise 09:00, 09:15, 09:30 ...).
    // Bir saat, [saat, saat + step) aralığı mesai dışı/izin/randevu ile çakışmıyorsa gösterilir.
    // Gün sonuna sığmayan ve bugünün geçmiş saatleri gösterilmez.
    // data-today / data-now (işletme saatine göre) .cal üzerinde sayfadan gelir.
    // data-slots="off" olan takvimlere boş saat düğmesi eklenmez (örn. çalışan takvimi)
    document.querySelectorAll('.cal:not([data-slots="off"])').forEach(function (cal) {
        var start = toMin(num(cal, '--day-start'));
        var end = toMin(num(cal, '--day-end'));
        var step = toMin(parseFloat(cal.dataset.step || '0.5'));
        if (!(step > 0)) step = 30;
        var today = cal.dataset.today || '';
        var nowMin = parseTime(cal.dataset.now);

        cal.querySelectorAll('.cal-col').forEach(function (col) {
            var busy = busyRanges(col);
            var isToday = today && col.dataset.date === today;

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
    });

    // Bugünü gösteren günlük takvimde hiç boş saat kalmadıysa kısa bir not göster
    // (slotlar bozuk sanılmasın; saat geçtiği için oluşturulmadılar)
    document.querySelectorAll('.cal:not([data-slots="off"])').forEach(function (cal) {
        var today = cal.dataset.today;
        var showsToday = cal.querySelector('.cal-col[data-date="' + today + '"]');
        if (!today || !showsToday || cal.querySelector('.cal-slot')) return;
        var note = document.createElement('p');
        note.className = 'cal-note';
        note.textContent = 'Bugün için boş saat kalmadı. Başka bir güne randevu eklemek için Hafta görünümünü kullanabilirsiniz.';
        var host = cal.closest('section') || cal;
        host.parentNode.insertBefore(note, host);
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
            var s = staffById[id], open = openOf(s, d), busy = apptsOf(id, d);
            for (var m = h * 60; m < (h + 1) * 60; m += stepMin) {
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
            var s = staffById[id], open = openOf(s, d), busy = apptsOf(id, d), out = '';
            var nowMin = day.today && W.now != null ? Math.round(W.now * 60) : -1;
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
        var cancelledStatus = parseInt(root.dataset.cancelled || '4', 10);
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
                    service: pick(a, 'service', 'Service')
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
        window.Calendar.weekRange = function () {
            return { start: W.days[0].date, end: W.days[W.days.length - 1].date };
        };

        render();
    })();

    // --- Randevu detay penceresi ---
    // Calendar.showAppointment(randevu): API'den gelen randevuyla (BusinessAppointmentDto JSON'u)
    // pencereyi doldurur ve açar. Olmayan alanların satırları gizlenir.
    (function () {
        var dlg = document.getElementById('apptDetail');
        if (!dlg) return;

        var STATUS = {
            1: { text: 'Beklemede', cls: 'status-pending' },
            2: { text: 'Onaylandı', cls: 'status-confirmed' },
            3: { text: 'Tamamlandı', cls: 'status-completed' },
            4: { text: 'İptal edildi', cls: 'status-cancelled' },
            5: { text: 'Gelmedi', cls: 'status-noshow' }
        };
        function pick(o, a) {
            var b = a.charAt(0).toUpperCase() + a.slice(1);
            return o[a] !== undefined ? o[a] : o[b];
        }
        function field(name) { return dlg.querySelector('[data-field="' + name + '"]'); }
        function row(name, show) {
            dlg.querySelectorAll('[data-row="' + name + '"]').forEach(function (el) { el.hidden = !show; });
        }
        function parse(t) { // "2026-11-19T10:00:00" → yerel tarih (saat dilimi kaydırmadan)
            var m = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(String(t || ''));
            return m ? new Date(+m[1], +m[2] - 1, +m[3], +m[4], +m[5]) : null;
        }
        function duration(min) {
            var h = Math.floor(min / 60), m = min % 60;
            return h && m ? h + ' saat ' + m + ' dk' : h ? h + ' saat' : m + ' dk';
        }

        window.Calendar = window.Calendar || {};
        window.Calendar.showAppointment = function (a) {
            a = a || {};
            var start = parse(pick(a, 'startAt')), end = parse(pick(a, 'endAt'));
            var status = STATUS[Number(pick(a, 'status'))];

            document.getElementById('apptDetailId').value = pick(a, 'id') != null ? pick(a, 'id') : '';

            var st = field('status');
            st.className = 'status ' + (status ? status.cls : '');
            st.textContent = status ? status.text : '';
            st.hidden = !status;

            field('customer').textContent = pick(a, 'customer') || '';
            field('date').textContent = start // "Salı, 10 Kasım"
                ? start.toLocaleDateString('tr-TR', { weekday: 'long' }) + ', ' +
                  start.getDate() + ' ' + start.toLocaleDateString('tr-TR', { month: 'long' })
                : '';
            field('time').textContent = start && end
                ? pad(start.getHours()) + ':' + pad(start.getMinutes()) + '–' + pad(end.getHours()) + ':' + pad(end.getMinutes())
                : '';

            var service = pick(a, 'service'), price = pick(a, 'price');
            var mins = start && end ? Math.round((end - start) / 60000) : 0;
            field('service').textContent = service || '';
            field('duration').textContent = mins ? (service ? ', ' : '') + duration(mins) : '';
            field('price').textContent = price != null && price !== ''
                ? ', ' + Number(price).toLocaleString('tr-TR', { style: 'currency', currency: 'TRY', minimumFractionDigits: 0, maximumFractionDigits: 2 })
                : '';
            row('service', !!(service || mins));

            var staff = pick(a, 'staff');
            field('staff').textContent = staff || '';
            field('staffColor').style.setProperty('--c', pick(a, 'staffColor') || '#a1a1aa');
            row('staff', !!staff);

            var phone = pick(a, 'phone');
            var tel = field('phone');
            tel.textContent = phone || '';
            if (phone) tel.href = 'tel:' + String(phone).replace(/[^\d+]/g, '');
            row('phone', !!phone);

            var email = pick(a, 'email');
            field('email').textContent = email || '';
            row('email', !!email);

            var note = pick(a, 'customerNote') || pick(a, 'note');
            field('note').textContent = note || '';
            row('note', !!note);

            // Durum seçimi ve iptal
            var code = Number(pick(a, 'status'));
            dlg.querySelectorAll('input[name="Status"]').forEach(function (r) { r.checked = Number(r.value) === code; });
            var cancelled = code === 4;
            row('cancel', !cancelled);
            var confirmBox = document.getElementById('cancelConfirm');
            if (confirmBox) confirmBox.classList.add('hidden');
            var reason = document.getElementById('cancelReason');
            if (reason) reason.value = '';

            if (!dlg.open) dlg.showModal();
        };
    })();

    // --- Görünüm değişince başlıktaki tarihi değiştir ---
    // Günlük metin sayfadan gelen ilk metindir; haftalık metin data-week-label'dan okunur.
    var label = document.getElementById('calLabel');
    var dayText = label ? label.textContent : '';
    document.querySelectorAll('.seg [data-target]').forEach(function (b) {
        b.addEventListener('click', function () {
            if (!label) return;
            label.textContent = b.dataset.target === '#weekView'
                ? (label.dataset.weekLabel || dayText)
                : dayText;
        });
    });
})();
