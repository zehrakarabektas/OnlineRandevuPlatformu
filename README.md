# Online Randevu Platformu

Kuaför, klinik ve danışmanlık gibi küçük işletmeler için geliştirilmiş, mobil uyumlu bir online randevu platformu.
Her işletme kendi hesabını açarak hizmetlerini, çalışanlarını ve kampanyalarını tanımlayabilir. 
Müşteriler işletmeye özel `randevuplanla.com.tr/isletme-adi` bağlantısı üzerinden hizmet, personel ve saat seçerek birkaç adımda randevu alır.
İşletme sahibi ise takvimini, randevularını ve haftalık cirosunu tek bir panelden takip eder.
 

🔗 **Canlı demo:** https://randevuplanla.com.tr

## Özellikler

**İşletme paneli**
- Özet ekranında günlük randevular ve haftalık ciro takibi
- Günlük ve haftalık takvim görünümü
- Hizmet, çalışan, müşteri ve kampanya yönetimi
- Çalışan izinlerini görüntüleme ve onaylama
- Randevu kuralları: iptal süresi, saat aralığı (15/30 dk) ve saat dilimi ayarı
- Müsaitlik hesabı ve çakışan randevuların engellenmesi
- Kampanya tanımlanması
- SignalR ile yeni randevularda anlık bildirim

**Çalışan paneli**
- Kendi randevu takvimini görüntüleme
- İzin talebi oluşturma ve takip etme
- Profil yönetimi

**Müşteri**
- İşletmeye özel randevu sayfası (`/isletme-adi`)
- Adım adım randevu alma: hizmet → personel → tarih → saat → bilgiler → onay
- İndirimli hizmet fiyatlarını görme
- İşletmenin belirlediği süreye kadar randevu iptali
- E-posta ile randevu bildirimi(hatırlatma, onay, iptal)

## Kullanılan Teknolojiler
| Alan | Teknoloji |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Frontend | ASP.NET Core MVC, Tailwind CSS |
| Veritabanı | SQL Server, Entity Framework Core |
| Kimlik doğrulama | JWT (JSON Web Token) |
| Doğrulama | FluentValidation |
| Gerçek zamanlı bildirim | SignalR |
| Arka plan işlemleri | BackgroundService (e-posta gönderimi) |
| API dokümantasyonu | Swagger |
| Sürüm kontrolü | Git, GitHub |
| Yayın | Windows Hosting (Plesk, IIS), Let's Encrypt SSL |


## Teknik Detaylar
- **Katmanlı mimari:** Kod Controller, Service ve Data katmanlarına ayrılmıştır. Bağımlılıklar Dependency Injection ile yönetilir.
- **Chain of Responsibility:** Randevu alınırken çalışma saati, izin ve çakışma kontrolleri ayrı kural sınıflarında sırayla çalışır. Yeni kural eklemek için mevcut kodu değiştirmek gerekmez.
- **Eşzamanlılık kontrolü:** Aynı saate aynı anda gelen randevularda çift kayıt oluşmaması için personel kaydı veritabanında kilitlenir (`UPDLOCK, HOLDLOCK`).
- **Saat dilimi:** Zamanlar veritabanında UTC olarak saklanır, işletmenin saat dilimine göre gösterilir.
- **Otomatik veritabanı kurulumu:** Uygulama ilk açıldığında EF Core migration'ları çalışır ve örnek veriler eklenir.


  

