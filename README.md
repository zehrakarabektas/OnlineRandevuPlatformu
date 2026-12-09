# Online Randevu Platformu

Kuaför, klinik ve danışmanlık gibi küçük işletmeler için geliştirilmiş, mobil uyumlu bir online randevu platformu.

Her işletme kendi hesabını açarak hizmetlerini, çalışanlarını ve kampanyalarını tanımlayabilir. Müşteriler işletmeye özel `randevuplanla.com.tr/isletme-adi` bağlantısı üzerinden hizmet, personel ve saat seçerek birkaç adımda randevu alır. İşletme sahibi ise takvimini, randevularını ve haftalık cirosunu tek bir panelden takip eder.

🔗 **Canlı demo:** [randevuplanla.com.tr](https://randevuplanla.com.tr)

<!-- Ekran görüntüleri buraya -->

## Özellikler

### İşletme paneli

- Özet ekranında günlük randevular ve haftalık ciro takibi
- Günlük ve haftalık takvim görünümü
- Hizmet, çalışan ve müşteri yönetimi
- Genel ve hizmete özel kampanyalar
- Düzenli müşterilere her N. randevuda otomatik indirim
- Çalışan izinlerini görüntüleme ve onaylama
- Randevu kuralları: iptal süresi, slot aralığı (15/30 dk) ve saat dilimi
- Müsaitlik hesabı ve çakışan randevuların engellenmesi
- SignalR ile yeni randevularda anlık bildirim

### Çalışan paneli

- Kendi randevu takvimini görüntüleme
- İzin talebi oluşturma ve takip etme
- Profil yönetimi

### Müşteri

- İşletmeye özel randevu sayfası
- Adım adım randevu alma: hizmet → personel → tarih → saat → bilgiler → onay
- İndirimli hizmet fiyatlarını görme
- İşletmenin belirlediği süreye kadar randevu iptali
- E-posta bildirimleri (onay, hatırlatma, iptal)

## Kullanılan Teknolojiler

- **Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server
- **Frontend:** ASP.NET Core MVC, Tailwind CSS
- **Diğer:** JWT, SignalR, FluentValidation, BackgroundService
- **Yayın:** Windows Hosting (Plesk, IIS), Let's Encrypt SSL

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
git clone https://github.com/zehrakarabektas/OnlineRandevuPlatformu.git
cd OnlineRandevuPlatformu
```

### 2. Ayarları yapın

Her iki projedeki `appsettings.json` dosyasında aşağıdaki alanları kendi bilgilerinize göre düzenleyin:

- **RandevuPlatformuAPI:** `ConnectionStrings:ApiContext` (SQL Server bağlantısı), `TokenSettings:Key`, `UiBaseUrl` ve `EmailSettings`
- **RandevuPlatformuUI:** `ConnectionStrings:ApiUrl` ve `ConnectionStrings:UiUrl`

### 3. Projeyi çalıştırın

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

> Veritabanı API ilk çalıştığında otomatik oluşturulur ve örnek veriler eklenir.

### 4. Uygulamayı açın

- **Arayüz:** http://localhost:5232
- **API (Swagger):** http://localhost:5234/swagger

**Örnek giriş bilgileri**

| Rol | E-posta | Şifre |
|---|---|---|
| İşletme sahibi | `elitkayalar@gmail.com` | `test.123` |
| Çalışan | `ceydaa@gmail.com` | `Test.123` |
| Müşteri | Giriş gerekmez | [Örnek sayfa](https://randevuplanla.com.tr/elite-kuafor) |

## Planlanan Özellikler

- [ ] Müşteri üyeliği ve girişi
- [ ] Üyelere özel indirimler
- [ ] Gelişmiş raporlama ekranı

## Geliştirici

**Zehra Karabektaş** · [GitHub](https://github.com/zehrakarabektas)
