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
| Yayın | Windows Hosting (Plesk, IIS), Let's Encrypt SSL |
## Kullanılan Teknolojiler

![.NET](https://img.shields.io/badge/.NET_10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Entity Framework](https://img.shields.io/badge/EF_Core-512BD4?logo=dotnet&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-06B6D4?logo=tailwindcss&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?logo=dotnet&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?logo=jsonwebtokens&logoColor=white)

## Teknik Detaylar
- **Chain of Responsibility:** Çalışma saati, izin ve çakışma kontrolleri ayrı kural sınıflarında sırayla çalışır.
- **Eşzamanlılık kontrolü:** Aynı saate gelen randevularda çift kayıt, veritabanı kilidiyle engellenir.
- **Rate limiting:** Token Bucket ile kısa sürede gelen aşırı istekler sınırlanır.
- **Saat dilimi:** Zamanlar UTC olarak saklanır, işletmenin saat dilimine göre gösterilir.

  

