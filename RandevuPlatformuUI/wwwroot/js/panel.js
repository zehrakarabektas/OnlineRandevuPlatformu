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
    
    // --- Aktif/pasif gibi düğmeler: data-autosubmit olan kutu değişince bulunduğu formu gönderir ---
    document.addEventListener('change', function (e) {
        var box = e.target.closest('[data-autosubmit]');
        if (!box || !box.form) return;
        var sw = box.closest('.switch');
        if (sw) { sw.style.opacity = '.5'; sw.style.pointerEvents = 'none'; }
        box.form.requestSubmit();
    });
})();

// ===== panel.js içindeki ESKİ "Ekle / düzenle", fillForm ve setFormLoading bloklarını SİL, yerine bunu yapıştır =====

// --- Ekle / düzenle için tek pencere ---
// Pencerede form[data-add-action][data-edit-action] varsa:
//  - Açan düğmede data-edit YOKSA: form sıfırlanır, "ekle" moduna geçer.
//  - Açan düğmede data-edit VARSA: "düzenle" moduna geçer; düğmedeki data-set-ALANADI="değer"
//    nitelikleri formdaki aynı adlı (name) alanlara yazılır (radio/checkbox dahil).
// Formun içinde: data-add-text / data-edit-text → metni moda göre değişir;
// data-add-only / data-edit-only → sadece o modda görünür (içindeki alanlar diğer modda gönderilmez).
document.addEventListener('click', function (e) {
  var opener = e.target.closest('[data-open]');
  if (!opener) return;
  var dlg = document.getElementById(opener.dataset.open);
  var form = dlg && dlg.querySelector('form[data-add-action][data-edit-action]');
  if (!form) return;

  var edit = opener.hasAttribute('data-edit');
  form.reset();
  form.action = edit ? form.dataset.editAction : form.dataset.addAction;
  form.dataset.mode = edit ? 'edit' : 'add';

  form.querySelectorAll('[data-add-text]').forEach(function (el) {
    el.textContent = edit ? el.dataset.editText : el.dataset.addText;
  });
  function toggle(sel, show) {
    form.querySelectorAll(sel).forEach(function (el) {
      el.hidden = !show;
      [el].concat(Array.prototype.slice.call(el.querySelectorAll('input, select, textarea'))).forEach(function (f) {
        if (/^(INPUT|SELECT|TEXTAREA)$/.test(f.tagName)) f.disabled = !show;
      });
    });
  }
  toggle('[data-add-only]', !edit);
  toggle('[data-edit-only]', edit);

  if (edit) {
    Array.prototype.forEach.call(opener.attributes, function (a) {
      if (a.name.indexOf('data-set-') !== 0) return;
      var key = a.name.slice(9);
      Array.prototype.forEach.call(form.elements, function (f) {
        if (!f.name || f.name.toLowerCase() !== key) return;
        if (f.type === 'radio') f.checked = f.value.toLowerCase() === a.value.toLowerCase();
        else if (f.type === 'checkbox') f.checked = a.value.toLowerCase() === 'true';
        else f.value = a.value;
      });
    });
  }
  window.applyFormLocks(form);
}, true);

// --- Formu bir nesneyle doldur (örn. fetch'ten gelen JSON) ---
// fillForm('staffForm', json)  → id'si verilen penceredeki formu doldurur (ya da doğrudan form elemanı verilebilir).
// JSON'daki alan adları formdaki name'lerle eşleşir; büyük/küçük harf fark etmez (fullName = FullName).
// null gelen değerler boş yazılır; radio'da değeri eşleşen seçilir; checkbox true/false'a göre işaretlenir.
window.fillForm = function (target, data) {
  var form = typeof target === 'string' ? document.getElementById(target).querySelector('form') : target;
  Object.keys(data || {}).forEach(function (key) {
    var val = data[key];
    if (val === null || val === undefined) val = '';
    Array.prototype.forEach.call(form.elements, function (f) {
      if (!f.name || f.name.toLowerCase() !== key.toLowerCase()) return;
      if (f.type === 'radio') f.checked = String(f.value).toLowerCase() === String(val).toLowerCase();
      else if (f.type === 'checkbox') f.checked = val === true || String(val).toLowerCase() === 'true';
      else f.value = val;
    });
  });
  window.applyFormLocks(form);
};

// --- Form yüklenirken kilitle / aç ---
// setFormLoading('staffForm', true) → alanlar soluklaşır, tıklanamaz, kaydet düğmesi pasif olur.
// setFormLoading('staffForm', false) → eski haline döner.
window.setFormLoading = function (target, on) {
  var form = typeof target === 'string' ? document.getElementById(target).querySelector('form') : target;
  var body = form.querySelector('.modal-body') || form;
  body.style.opacity = on ? '0.45' : '';
  body.style.pointerEvents = on ? 'none' : '';
  form.setAttribute('aria-busy', on ? 'true' : 'false');
  form.querySelectorAll('[type="submit"]').forEach(function (b) { b.disabled = on; });
};

// --- Düzenlerken işaretliyse kilitli kutu ---
// <label data-lock-if-checked> içindeki checkbox, form "düzenle" modundayken işaretliyse değiştirilemez.
// Kutu yine de gönderilir (disabled yapılmaz), yani API değeri true olarak almaya devam eder.
// İçindeki data-locked-text olan yazılar kilitliyken o metne döner, kilit kalkınca eski haline gelir.
window.applyFormLocks = function (form) {
  form.querySelectorAll('[data-lock-if-checked]').forEach(function (box) {
    var cb = box.querySelector('input[type="checkbox"]');
    if (!cb) return;
    var locked = cb.checked && form.dataset.mode === 'edit';
    box.setAttribute('aria-disabled', locked ? 'true' : 'false');
    box.style.opacity = locked ? '0.6' : '';
    box.style.cursor = locked ? 'not-allowed' : '';
    cb.style.cursor = locked ? 'not-allowed' : '';
    cb.tabIndex = locked ? -1 : 0;
    box.querySelectorAll('[data-locked-text]').forEach(function (t) {
      if (t.dataset.openText === undefined) t.dataset.openText = t.textContent;
      t.textContent = locked ? t.dataset.lockedText : t.dataset.openText;
    });
  });
};
// Kilitli kutuya tıklanırsa ya da boşlukla değiştirilmeye çalışılırsa engelle
document.addEventListener('click', function (e) {
  var box = e.target.closest('[data-lock-if-checked][aria-disabled="true"]');
  if (box) e.preventDefault();
}, true);

window.showFieldErrors = function (form, errors) {
    var unmatched = [];
    Object.keys(errors || {}).forEach(function (key) {
        var input = Array.from(form.elements).find(function (i) {
            return i.name && i.name.toLowerCase() === key.toLowerCase();
        });
        if (!input) { unmatched = unmatched.concat(errors[key]); return; }
        input.classList.add('is-invalid');
        var host = input.closest('.field') || input.parentElement;
        var p = document.createElement('p');
        p.className = 'field-error';
        p.textContent = errors[key][0];
        host.appendChild(p);
    });
    return unmatched;
};

window.clearFieldErrors = function (form) {
    form.querySelectorAll('.field-error').forEach(function (p) { p.remove(); });
    form.querySelectorAll('.is-invalid').forEach(function (i) { i.classList.remove('is-invalid'); });
};

document.addEventListener('input', function (e) {
    if (!e.target.classList || !e.target.classList.contains('is-invalid')) return;
    e.target.classList.remove('is-invalid');
    var host = e.target.closest('.field') || e.target.parentElement;
    var p = host.querySelector('.field-error');
    if (p) p.remove();
});