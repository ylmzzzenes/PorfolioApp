# PortfolioApp

ASP.NET Core 8 ile geliştirilmiş, katmanlı mimariye sahip bir **blog / portfolyo** web uygulamasıdır. Kullanıcılar kayıt olabilir, e-posta doğrulaması yapabilir, post paylaşabilir, yorum yazabilir; yöneticiler ise kullanıcı ve rol yönetimini gerçekleştirebilir.

---

## İçindekiler

- [Özellikler](#özellikler)
- [Mimari](#mimari)
- [Teknoloji Yığını](#teknoloji-yığını)
- [Gereksinimler](#gereksinimler)
- [Proje Yapısı](#proje-yapısı)
- [Kurulum](#kurulum)
- [Yapılandırma](#yapılandırma)
- [Veritabanı](#veritabanı)
- [Çalıştırma](#çalıştırma)
- [Roller ve Yetkiler](#roller-ve-yetkiler)
- [URL Yapısı](#url-yapısı)
- [E-posta Ayarları](#e-posta-ayarları)
- [Görsel Yükleme](#görsel-yükleme)
- [Geliştirme Notları](#geliştirme-notları)
- [Sorun Giderme](#sorun-giderme)

---

## Özellikler

### Kimlik Doğrulama ve Güvenlik
- ASP.NET Core Identity ile kullanıcı kaydı ve girişi
- E-posta onayı zorunluluğu (`RequireConfirmedEmail`)
- Parola sıfırlama (Forgot Password / Reset Password)
- Hesap kilitleme (5 başarısız deneme → 5 dakika)
- Oturum süresi: 30 dakika (kaydırılabilir)

### İçerik Yönetimi
- Post oluşturma, düzenleme ve silme
- Çoklu görsel yükleme ve kapak görseli seçimi
- Etiket (tag) sistemi ve etikete göre filtreleme
- AJAX ile anlık yorum ekleme
- Post aktif/pasif durumu

### Kullanıcı ve Admin
- Kullanıcı profil sayfası (`/profile/{username}`)
- Profil fotoğrafı yükleme
- Admin paneli (istatistikler)
- Kullanıcı listesi, düzenleme ve silme
- Rol yönetimi (Admin rolü gerekli)

### Diğer
- Global arama (kullanıcı + post)
- View Component'ler: `NewPosts`, `TagsMenu`
- Özel Tag Helper: `RoleUsersTagHelper`
- Responsive Bootstrap 5 arayüz

---

## Mimari

Proje **Clean Architecture** prensiplerine uygun dört katmandan oluşur:

```
┌─────────────────────────────────────────┐
│           PortfolioApp (Web)            │  ← Controllers, Views, ViewModels
├─────────────────────────────────────────┤
│      PortfolioApp.Application           │  ← Arayüzler (IRepository, IService)
├─────────────────────────────────────────┤
│       PortfolioApp.Infrastructure       │  ← EF Core, SMTP, Servis implementasyonları
├─────────────────────────────────────────┤
│         PortfolioApp.Domain             │  ← Entity sınıfları
└─────────────────────────────────────────┘
```

**Bağımlılık yönü:** Web → Infrastructure → Application → Domain

| Katman | Sorumluluk |
|--------|------------|
| **Domain** | `AppUser`, `Post`, `Comment`, `Tag`, `PostImage`, `AppRole` entity'leri |
| **Application** | Repository ve servis arayüzleri (`IPostRepository`, `IUserManagementService`, vb.) |
| **Infrastructure** | EF Core `DbContext`, migration'lar, SMTP e-posta, repository implementasyonları |
| **Web** | MVC controller'lar, Razor view'lar, ViewModel'ler, View Component'ler |

---

## Teknoloji Yığını

| Bileşen | Sürüm / Teknoloji |
|---------|-------------------|
| Framework | .NET 8 |
| Web | ASP.NET Core MVC |
| ORM | Entity Framework Core 8 |
| Veritabanı | SQL Server (LocalDB geliştirme için) |
| Kimlik | ASP.NET Core Identity |
| Frontend | Bootstrap 5, Bootstrap Icons, jQuery Validation |
| E-posta | SMTP (System.Net.Mail) |

---

## Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) veya SQL Server
- (Opsiyonel) Visual Studio 2022 / VS Code / Rider
- E-posta doğrulaması için SMTP erişimi (Gmail App Password vb.)

---

## Proje Yapısı

Solution dosyası (`PorfolioApp.sln`) birden fazla projeyi bir arada tutar:

```
repos/
├── PorfolioApp/                    # Web katmanı (bu repo)
│   ├── Controllers/
│   ├── Views/
│   ├── ViewModels/
│   ├── ViewComponents/
│   ├── TagHelpers/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
├── PortfolioApp.Domain/            # Entity'ler
├── PortfolioApp.Application/       # Arayüzler
└── PortfolioApp.Infrastructure/    # EF Core, servisler, migration'lar
```

> **Not:** Solution, Domain / Application / Infrastructure projelerini üst dizinde (`../`) referans alır. Tüm solution'ı derlemek için bu dört klasörün aynı üst dizinde bulunması gerekir.

---

## Kurulum

### 1. Repoyu klonlayın

```bash
git clone <repo-url>
cd PorfolioApp
```

### 2. Bağımlılıkları geri yükleyin

```bash
dotnet restore PorfolioApp.sln
```

### 3. User Secrets ile hassas ayarları tanımlayın (önerilen)

Web projesi dizininde:

```bash
cd PorfolioApp
dotnet user-secrets init
```

E-posta için (Gmail örneği):

```bash
dotnet user-secrets set "EmailSender:UserName" "sizin@gmail.com"
dotnet user-secrets set "EmailSender:Password" "uygulama-sifresi"
```

Admin hesabı için (Development dışı ortamlarda):

```bash
dotnet user-secrets set "AdminSeed:Email" "admin@ornek.com"
dotnet user-secrets set "AdminSeed:Password" "GucluSifre123!"
```

### 4. Derleyin

```bash
dotnet build PorfolioApp.sln
```

---

## Yapılandırma

### appsettings.json

| Anahtar | Açıklama |
|---------|----------|
| `ConnectionStrings:PortfolioApp` | SQL Server bağlantı dizesi |
| `EmailSender:Host` | SMTP sunucusu (örn. `smtp.gmail.com`) |
| `EmailSender:Port` | SMTP portu (587) |
| `EmailSender:EnableSsl` | SSL kullanımı |
| `EmailSender:UserName` | SMTP kullanıcı adı |
| `EmailSender:Password` | SMTP şifresi / uygulama şifresi |
| `AdminSeed:Enabled` | Başlangıç admin kullanıcısı oluşturulsun mu |
| `AdminSeed:Email` | Admin e-posta adresi |
| `AdminSeed:Password` | Admin parolası |
| `AdminSeed:FullName` | Admin görünen adı |

### appsettings.Development.json

Geliştirme ortamına özel ayarlar. Varsayılan olarak yerel admin hesabı tanımlıdır:

| Alan | Varsayılan |
|------|------------|
| E-posta | `admin@localhost` |
| Parola | `Admin123!` |

> Production ortamında `AdminSeed:Password` mutlaka güçlü bir değerle değiştirilmeli ve mümkünse User Secrets / ortam değişkenleri kullanılmalıdır.

---

## Veritabanı

Uygulama başlatıldığında EF Core migration'ları **otomatik uygulanır** (`Program.cs` → `Database.MigrateAsync()`).

Migration dosyaları `PortfolioApp.Infrastructure/Persistence/Migrations/` altındadır.

Manuel migration oluşturmak için:

```bash
cd PorfolioApp
dotnet ef migrations add MigrationAdi \
  --project ../PortfolioApp.Infrastructure/PortfolioApp.Infrastructure.csproj \
  --startup-project PortfolioApp.csproj

dotnet ef database update \
  --project ../PortfolioApp.Infrastructure/PortfolioApp.Infrastructure.csproj \
  --startup-project PortfolioApp.csproj
```

### Veritabanı Şeması (özet)

| Tablo | Açıklama |
|-------|----------|
| `AspNetUsers` / `AspNetRoles` | Identity tabloları |
| `Posts` | Blog yazıları |
| `Comments` | Post yorumları |
| `Tags` | Etiketler |
| `PostTags` | Post–Tag çoktan çoğa ilişkisi |
| `PostImages` | Post görselleri |

---

## Çalıştırma

```bash
cd PorfolioApp
dotnet run
```

Tarayıcıda açın: **http://localhost:5045**

`Properties/launchSettings.json` dosyasındaki port ayarları değiştirilebilir.

### İlk giriş (Development)

1. Uygulamayı çalıştırın — admin kullanıcısı otomatik oluşturulur.
2. `/Account/Login` adresine gidin.
3. `admin@localhost` / `Admin123!` ile giriş yapın.

Kayıt akışını test etmek için `/Account/Register` kullanın; e-posta onayı için SMTP ayarlarının yapılandırılmış olması gerekir.

---

## Roller ve Yetkiler

| Rol | Yetkiler |
|-----|----------|
| **Admin** | Admin paneli, kullanıcı/rol yönetimi, tüm postları düzenleme/silme |
| **User** | Kendi postlarını oluşturma/düzenleme, yorum yazma, profil düzenleme |
| **Misafir** | Postları görüntüleme, arama, kayıt/giriş |

---

## URL Yapısı

| URL | Açıklama |
|-----|----------|
| `/` | Ana sayfa |
| `/Posts` | Aktif post listesi |
| `/posts/details/{url}` | Post detayı |
| `/posts/tags/{tag}` | Etikete göre postlar |
| `/profile/{username}` | Kullanıcı profili |
| `/Search?q=...` | Arama |
| `/Account/Login` | Giriş |
| `/Account/Register` | Kayıt |
| `/Admin` | Admin paneli (Admin rolü) |
| `/Users` | Kullanıcı listesi (Admin rolü) |
| `/Roles` | Rol yönetimi (Admin rolü) |

---

## E-posta Ayarları

### Gmail ile kullanım

1. Google hesabında [2 Adımlı Doğrulama](https://myaccount.google.com/security) açın.
2. [Uygulama şifreleri](https://myaccount.google.com/apppasswords) bölümünden yeni bir şifre oluşturun.
3. User Secrets veya ortam değişkenleri ile ayarlayın:

```bash
dotnet user-secrets set "EmailSender:Host" "smtp.gmail.com"
dotnet user-secrets set "EmailSender:Port" "587"
dotnet user-secrets set "EmailSender:EnableSsl" "true"
dotnet user-secrets set "EmailSender:UserName" "sizin@gmail.com"
dotnet user-secrets set "EmailSender:Password" "16-haneli-app-password"
```

E-posta yapılandırması eksikse kayıt ve parola sıfırlama sırasında anlamlı bir hata mesajı gösterilir.

---

## Görsel Yükleme

- Post ve profil görselleri `wwwroot/images/` klasörüne kaydedilir.
- Yüklenen dosyalar `.gitignore` ile repodan hariç tutulur; klasör `.gitkeep` ile korunur.
- Post detay sayfasında kapak görseli ve galeri desteği vardır.
- Profil fotoğrafı yoksa [UI Avatars](https://ui-avatars.com/) servisi yedek avatar olarak kullanılır.

---

## Geliştirme Notları

### Dependency Injection kayıtları

Tüm servis kayıtları `Program.cs` içinde yapılır:

- `IPostRepository` → `EfPostRepository`
- `IUserManagementService` → `UserManagementService`
- `IPostManagementService` → `PostManagementService`
- `IEmailSender` → `SmtpEmailSender`

### View Component'ler

- **NewPosts:** Son 5 postu listeler.
- **TagsMenu:** Etiket menüsünü render eder.

### Özel Tag Helper

`RoleUsersTagHelper` — rol tablolarında o role atanmış kullanıcıları listeler:

```html
<td asp-role-users="@role.Id"></td>
```

### Identity seed

Uygulama her başlatıldığında `Admin` ve `User` rolleri yoksa oluşturulur. `AdminSeed` yapılandırması doluysa admin kullanıcısı da seed edilir.

---

## Sorun Giderme

| Sorun | Çözüm |
|-------|-------|
| Veritabanı bağlantı hatası | LocalDB'nin yüklü ve çalışır olduğundan emin olun; connection string'i kontrol edin |
| Migration hatası | `dotnet ef database update` komutunu manuel çalıştırın |
| E-posta gitmiyor | User Secrets / SMTP ayarlarını doğrulayın; Gmail için uygulama şifresi kullanın |
| Görsel görünmüyor | Dosyanın `wwwroot/images/` altında olduğundan emin olun (küçük harf) |
| Solution derlenmiyor | Domain, Application ve Infrastructure projelerinin üst dizinde olduğunu kontrol edin |
| Erişim reddedildi | Kullanıcının gerekli role sahip olduğundan emin olun |

---

## Lisans

Bu proje eğitim / portfolyo amaçlı geliştirilmiştir.

---

## Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/yeni-ozellik`)
3. Değişikliklerinizi commit edin
4. Pull request açın
