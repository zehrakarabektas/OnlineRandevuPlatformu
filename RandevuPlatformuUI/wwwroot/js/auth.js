// Giriş & Kayıt sayfaları — yalnızca arayüz davranışları
(function () {
    // ---- Şifre göster/gizle ----
    document.querySelectorAll('.toggle-pass').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var input = document.getElementById(btn.dataset.target);
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.setAttribute('aria-label', show ? 'Şifreyi gizle' : 'Şifreyi göster');
        });
    });

    // URL adı önerisi API'den gelecek. İlgili alanlar: #businessName, #slug, #slugHint, #brandSlug
    /*var slug = document.getElementById('slug');
    var email = document.getElementById('email');
    
    try {
        const response = fetch("/api/url-check", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ "result":,
            "message":})
        });

        const slug = response.json(); 

        form.classList.remove("gecerli", "gecersiz");
        form.classList.add(slug.gecerli ? "gecerli" : "gecersiz");

    } catch (hata) {
        if (hata.name !== "AbortError") console.error(hata);
    }*/


    // ---- Şifre güç göstergesi ve eşleşme (görsel) ----
    var pass = document.getElementById('password');
    var pass2 = document.getElementById('password2');
    var bars = document.querySelectorAll('#strength span');
    var matchHint = document.getElementById('matchHint');
    var colors = ['#dc2626', '#f97316', '#eab308', '#16a34a'];

    if (pass && bars.length) {
        pass.addEventListener('input', function () {
            var v = pass.value, score = 0;
            if (v.length >= 8) score++;
            if (/[A-ZÇĞİÖŞÜ]/.test(v) && /[a-zçğıöşü]/.test(v)) score++;
            if (/\d/.test(v)) score++;
            if (/[^A-Za-z0-9çğıöşüÇĞİÖŞÜ]/.test(v)) score++;
            bars.forEach(function (b, i) { b.style.background = i < score ? colors[score - 1] : ''; });
            checkMatch();
        });
    }

    function checkMatch() {
        if (!pass2 || !matchHint) return;
        if (!pass2.value) {
            matchHint.textContent = '';
            matchHint.className = 'form-hint';
            pass2.classList.remove('is-error', 'is-ok');
            return;
        }
        var ok = pass.value === pass2.value;
        matchHint.textContent = ok ? '✓ Şifreler eşleşiyor' : 'Şifreler eşleşmiyor';
        matchHint.className = 'form-hint ' + (ok ? 'text-success' : 'text-danger');
        pass2.classList.toggle('is-ok', ok);
        pass2.classList.toggle('is-error', !ok);
    }
    //fetch ile anlık istek gitmeli email kontrolu ve  url kontrolu için

    if (pass2) pass2.addEventListener('input', checkMatch);
})();
