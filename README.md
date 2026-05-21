# TicketDesk - Teknik Destek ve Ticket Yonetim Sistemi

Bilgisayar Muhendisligi | Web Programlama Dersi | 2025-2026 Bahar Donemi | 2. Proje

---

## Proje Hakkinda

TicketDesk, ASP.NET Core 8 MVC mimarisiyle gelistirilmis kapsamli bir teknik destek talep (ticket) yonetim sistemidir. Musteriler destek talebi olusturabilir, destek uzmanlari bu talepleri uzerine alarak cevap yazabilir, yoneticiler ise tum sistemi merkezi olarak yonetebilir.

---

## Kullanilan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Backend | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 (Code-First) |
| Veritabani | SQLite |
| Kimlik Dogrulama | ASP.NET Core Identity |
| Yetkilendirme | Role-Based Authorization (Admin / SupportAgent / Customer) |
| Frontend | Razor Views, HTML5, CSS3, JavaScript |
| Validasyon | Data Annotations + jQuery Unobtrusive Validation |

---

## Proje Gereksinimleri Eslesmesi

### 1. Veritabani
- EF Core Code-First yaklasimi ile `ApplicationDbContext` ve `Migrations` kullanilmaktadir.
- `Ticket`, `TicketReply`, `ApplicationUser` tablolari iliskisel olarak tanimlanmistir.
- `OnDelete(DeleteBehavior.Cascade / Restrict / SetNull)` ile referans butunlugu saglanmistir.

### 2. Authentication & Authorization
- ASP.NET Core Identity ile kullanici kayit ve giris sistemi.
- Uc farkli rol: `Admin`, `SupportAgent`, `Customer`
- `[Authorize(Roles = "Admin")]`, `[Authorize(Roles = "SupportAgent,Admin")]` attribute'lari ile rol bazli erisim kontrolu.
- Cookie tabanli oturum yonetimi (8 saat, sliding expiration).
- Hesap kilitleme: 5 basarisiz giris denemesinde 5 dakika kilitlenir.

### 3. UI & Layout
- `_Layout.cshtml` ile ortak Header/Navbar yapisi.
- Navbar dinamik olarak kullanicinin rolune gore farkli menuler gosterir.
- Header'da acik talep sayisi dinamik olarak gosterilir.
- `ViewModel` pattern kullanilmaktadir (`TicketListViewModel`, `TicketDetailViewModel`, `AdminDashboardViewModel`, vb.).

### 4. Validations
- Data Annotations: `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Compare]`
- `ModelState.IsValid` kontrolu tum POST action'larinda uygulanmaktadir.
- jQuery Unobtrusive Validation ile client-side anlik validasyon.

### 5. Enum Kullanimi
- `TicketStatus`: Open, InProgress, Resolved, Closed
- `TicketPriority`: Low, Medium, High, Critical
- `TicketCategory`: Technical, Billing, General, Feature, Bug
- LINQ ile filtreleme: `Where(t => t.Status == TicketStatus.Open)` gibi sorgular.

---

## Proje Dosya Yapisi

```
TicketSystem/
|
|-- Controllers/
|   |-- AccountController.cs      # Giris, kayit, cikis, profil
|   |-- AdminController.cs        # Admin paneli, kullanici yonetimi
|   |-- HomeController.cs         # Anasayfa, yonlendirme
|   |-- TicketController.cs       # Talep CRUD, ajan isleri, durum guncelleme
|
|-- Data/
|   |-- ApplicationDbContext.cs   # EF Core DbContext, iliskilendirmeler
|   |-- DbSeeder.cs               # Baslangic rolleri ve demo kullanicilari
|
|-- Enums/
|   |-- TicketEnums.cs            # TicketStatus, TicketPriority, TicketCategory
|
|-- Extensions/
|   |-- EnumExtensions.cs         # Enum -> Turkce metin ve CSS sinif donusturuculeri
|
|-- Migrations/
|   |-- 20250101000000_InitialCreate.cs
|   |-- ApplicationDbContextModelSnapshot.cs
|
|-- Models/
|   |-- ApplicationUser.cs        # Identity kullanici modeli (ek alanlarla)
|   |-- Ticket.cs                 # Ana talep modeli (Data Annotations dahil)
|   |-- TicketReply.cs            # Talep mesaj/cevap modeli
|
|-- ViewModels/
|   |-- ViewModels.cs             # Tum ViewModel siniflar
|
|-- Views/
|   |-- Account/
|   |   |-- Login.cshtml
|   |   |-- Register.cshtml
|   |   |-- Profile.cshtml
|   |
|   |-- Admin/
|   |   |-- Dashboard.cshtml      # Yonetici ana paneli (istatistikler)
|   |   |-- AllTickets.cshtml     # Tum talepleri listele + filtrele
|   |   |-- Users.cshtml          # Kullanici yonetimi + rol degistir
|   |
|   |-- Home/
|   |   |-- Landing.cshtml        # Giris oncesi tanitim sayfasi
|   |   |-- AccessDenied.cshtml   # 403 sayfasi
|   |
|   |-- Shared/
|   |   |-- _Layout.cshtml        # Ana layout (Navbar dinamik rol'e gore)
|   |   |-- _ValidationScriptsPartial.cshtml
|   |
|   |-- Ticket/
|   |   |-- MyTickets.cshtml      # Musteri - kendi talepleri
|   |   |-- Create.cshtml         # Yeni talep olusturma formu
|   |   |-- Detail.cshtml         # Talep detayi + mesajlar + sidebar
|   |   |-- AgentDashboard.cshtml # Destek uzmani paneli
|   |
|   |-- _ViewImports.cshtml
|   |-- _ViewStart.cshtml
|
|-- wwwroot/
|   |-- css/
|   |   |-- site.css              # Ana CSS (koyu tema, tum bilesenler)
|   |-- js/
|       |-- site.js               # Basit JS yardimcilari
|
|-- appsettings.json
|-- appsettings.Development.json
|-- Program.cs                    # Dependency injection, middleware, seeding
|-- TicketSystem.csproj
|-- .gitignore
|-- README.md
```

---

## Kurulum ve Calistirma

### On Kosullar

- .NET 8 SDK (https://dotnet.microsoft.com/download)
- Herhangi bir terminal (PowerShell, bash, cmd)

### Adimlar

1. Projeyi indirin ve klasore girin:

```bash
cd TicketSystem
```

2. Bagimli paketleri yukleyin:

```bash
dotnet restore
```

3. Uygulamayi calistirin (veritabani ve demo veriler otomatik olusturulur):

```bash
dotnet run
```

4. Tarayicinizda acin:

```
http://localhost:5000
```

> Veritabani migrasyonu ve demo kullanici seedleme ilk calistirmada otomatik gerceklesir.
> Manuel migration gerekmez.

---

## Demo Hesaplari

| Rol | E-posta | Sifre | Aciklama |
|---|---|---|---|
| Admin | admin@ticketsystem.com | Admin123! | Tam yetki: tum talepler, kullanici yonetimi |
| Destek Uzmani | agent@ticketsystem.com | Agent123! | Talepleri goruntuler, uzerine alir, cevap yazar |
| Musteri | musteri@ticketsystem.com | Customer123! | Talep acar, kendi taleplerini takip eder |

Yeni musteri hesabi olusturmak icin kayit sayfasini kullanabilirsiniz.

---

## Roller ve Yetkiler

### Musteri (Customer)
- Yeni destek talebi olusturma
- Kendi taleplerini listeleme ve filtreleme
- Talep durumunu takip etme (Acik / Islemde / Cozuldu / Kapandi)
- Acik taleplere mesaj ekleme

### Destek Uzmani (SupportAgent)
- Tum aktif talepleri goruntuleme
- Talepleri oncelik siralamasina gore listeleme
- Talep uzerine alma (Bana Ata)
- Cevap yazma (ajan cevaplari mavi kenarlı gosterilir)
- Talep durumunu guncelleme

### Yonetici (Admin)
- Tum yetkileri kapsar
- Talepleri herhangi bir uzmana atayabilir
- Talep silebilir
- Kullanici rollerini degistirebilir
- Kullanici silebilir
- Yonetici panosu: istatistikler, kritik talepler, son talepler

---

## Onemli Teknik Detaylar

### LINQ Sorgulari

```csharp
// Oncelik sirasina gore sirala (Kritik > Yuksek > Orta > Dusuk)
.OrderBy(t => t.Priority == TicketPriority.Critical ? 0 :
              t.Priority == TicketPriority.High ? 1 :
              t.Priority == TicketPriority.Medium ? 2 : 3)

// Enum ile filtreleme
.Where(t => t.Status == TicketStatus.Open)

// Include ile iliskili tablolari yukle
.Include(t => t.Customer).Include(t => t.AssignedAgent).Include(t => t.Replies)
```

### Enum Kullanimi (TicketStatus)

```csharp
public enum TicketStatus { Open = 0, InProgress = 1, Resolved = 2, Closed = 3 }
```

Durum degistirme isleminde kapanma tarihi otomatik kaydedilir:
```csharp
if (model.Status == TicketStatus.Closed || model.Status == TicketStatus.Resolved)
    ticket.ClosedAt = DateTime.UtcNow;
```

### Otomatik Ajan Atama

Bir ajan cevap yazdiginda:
- Talep durumu `Open` ise otomatik `InProgress` olur
- Henuz atanmamissa ajan kendisi atanir

### Erisim Kontrolu

Musteri yalnizca kendi taleplerini gorebilir:
```csharp
if (isCustomer && ticket.CustomerId != user.Id)
    return Forbid();
```

---

## Veritabani Semasi

```
AspNetUsers (ApplicationUser)
  Id, FullName, Email, Department, CreatedAt, ...Identity fields

Tickets
  Id, Title, Description
  Status (0-3), Priority (0-3), Category (0-4)
  CreatedAt, UpdatedAt, ClosedAt
  CustomerId -> AspNetUsers.Id
  AssignedAgentId -> AspNetUsers.Id (nullable)

TicketReplies
  Id, Message, CreatedAt, IsAgentReply
  TicketId -> Tickets.Id (CASCADE DELETE)
  AuthorId -> AspNetUsers.Id
```

---

## Lisans

Bu proje egitim amacli hazirlanmistir.
