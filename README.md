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
- Randevu kuralları: iptal süresi, slot aralığı (15/30 dk) ve saat dilimi ayarı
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

## Teknik Detaylar
- **Chain of Responsibility:** Çalışma saati, izin ve çakışma kontrolleri ayrı kural sınıflarında sırayla çalışır.
- **Eşzamanlılık kontrolü:** Aynı saate gelen randevularda çift kayıt, veritabanı kilidiyle engellenir.
- **Rate limiting:** Token Bucket ile kısa sürede gelen aşırı istekler sınırlanır.
- **Saat dilimi:** Zamanlar UTC olarak saklanır, işletmenin saat dilimine göre gösterilir.

## Kurulum

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server 2022

### 1. Projeyi indirin

```bash
git clone [https://github.com/zehrakarabektas/repo-adi.git](https://github.com/zehrakarabektas/OnlineRandevuPlatformu)
cd repo-adi
```

### 2. API ayarlarını yapın

Örnek appsettings.json dosyasına göre `RandevuPlatformuAPI/appsettings.Development.json` dosyasını oluşturun veya axpsetting.json dosyasına bilgilerini girin

### 3. Arayüz ayarlarını yapın

Örnek appsettings.json dosyasına göre `RandevuPlatformuUI/appsettings.Development.json` dosyasını oluşturun:

### 4. Projeyi çalıştırın

API ve arayüz ayrı uygulamalar olduğu için iki ayrı terminalde çalıştırılmalıdır:

```bash
# Terminal 1
cd RandevuPlatformuAPI
dotnet run
```

```bash
# Terminal 2
cd RandevuPlatformuUI
dotnet run
```

> Veritabanı ve tablolar API ilk çalıştığında otomatik oluşturulur, örnek veriler de seeddata.cs dosyasından otomatik olarak eklenir.

### 5. Uygulamayı açın

| | Adres |
|---|---|
| Arayüz | http://localhost:5232 |
| API (Swagger) | http://localhost:5234/swagger |

**Örnek giriş bilgileri:**

| Rol | E-posta | Şifre |
|---|---|---|
| İşletme sahibi | `elitkayalar@gmail.com` | `test.123` |
| Çalışan | `@gmail.com` | `` |
| Müşteri | /elite-kuaför |
  

