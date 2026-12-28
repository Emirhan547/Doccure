# Doccure

**Doccure**, hastaların doktorları keşfedebildiği ve randevu oluşturabildiği; doktorların kendi hastalarını, randevularını ve reçetelerini yönetebildiği; yöneticilerin ise sağlık kuruluşu ve platform operasyonlarını kontrol edebildiği mikroservis tabanlı bir sağlık yönetim platformudur.

Proje; ASP.NET Core MVC tabanlı bir WebUI, Ocelot API Gateway ve bağımsız .NET servislerinden oluşur. Servisler arası senkron HTTP iletişiminin yanında RabbitMQ üzerinden olay tabanlı iletişim, Redis ile cache/sepet ve gerçek zamanlı bildirim altyapısı kullanılır.

## İçindekiler

- [Öne çıkan özellikler](#öne-çıkan-özellikler)
- [Mimari](#mimari)
- [Mikroservisler](#mikroservisler)
- [Teknoloji yığını](#teknoloji-yığını)
- [Proje yapısı](#proje-yapısı)
- [Gereksinimler](#gereksinimler)
- [Yerel geliştirme kurulumu](#yerel-geliştirme-kurulumu)
- [Servis adresleri ve portlar](#servis-adresleri-ve-portlar)
- [Demo veri seti](#demo-veri-seti)
- [Testler](#testler)
- [Loglar ve sorun giderme](#loglar-ve-sorun-giderme)
- [Güvenlik ve demo veri uyarısı](#güvenlik-ve-demo-veri-uyarısı)

## Öne çıkan özellikler

### Hasta

- Doktor, uzmanlık alanı ve sağlık kuruluşu keşfi
- Doktor profillerini ve değerlendirmelerini görüntüleme
- Randevu oluşturma ve kendi randevularını takip etme
- Kendisine ait reçeteleri görüntüleme
- Sağlık ürünlerini inceleme, sepet ve sipariş işlemleri
- Hasta panelinden kişisel bilgilerini ve sağlık süreçlerini takip etme

### Doktor

- Doktora özel dashboard ve randevu listesi
- Yalnızca kendi randevularına bağlı hastaları görüntüleme
- Hasta dosyası ve randevu geçmişini inceleme
- Yetkili olduğu hastalar için reçete oluşturma ve geçmiş reçeteleri görüntüleme
- Hasta sıra yönetimi ve SignalR üzerinden gerçek zamanlı bildirimler

### Yönetici

- Doktor ve sağlık kuruluşu yönetimi
- Hasta kayıtlarını görüntüleme
- Ürün ve eczane/ilaç kataloglarının yönetimi
- Hasta sıra operasyonlarını takip etme
- Yönetim dashboard'u üzerinden genel operasyon görünümü

### Platform

- JWT tabanlı kimlik doğrulama ve rol bazlı yetkilendirme
- Ocelot API Gateway üzerinden merkezi API yönlendirmesi
- Servisler arası HTTP iletişimi ve RabbitMQ/MassTransit mesajlaşması
- Redis cache, alışveriş sepeti ve SignalR ölçekleme desteği
- Elasticsearch tabanlı doktor arama altyapısı
- SQL Server ve MongoDB ile veri saklama
- Serilog ve Seq ile merkezi log takibi
- Health check endpoint'leri ve Docker Compose ile yerel servis orkestrasyonu

## Mimari

```text
Kullanıcılar (Hasta / Doktor / Yönetici)
                 |
                 v
        ASP.NET Core MVC WebUI
                 |
                 v
           Ocelot API Gateway
                 |
   +-------------+-------------+-------------------+
   |             |             |                   |
   v             v             v                   v
Identity      Doctor        Patient           Appointment
Branch        Prescription  Pharmacy          Market
Order         Queue         Review             Search
                 |
        +--------+---------+
        |                  |
        v                  v
   RabbitMQ /           Redis
   MassTransit       Cache / Sepet /
   Olay mesajları    SignalR ölçekleme

Veri depolama
-------------
SQL Server  : Identity, Patient, Appointment, Prescription,
              Pharmacy, Market, Order ve Queue servis verileri
MongoDB     : Doctor, Branch ve Review dokümanları
Elasticsearch: Doktor arama indeksi
Seq         : Merkezi uygulama logları
```

İstek akışı WebUI'den Ocelot API Gateway'e, oradan ilgili mikroservise ilerler. Her servis kendi sorumluluk alanındaki veriyi yönetir. Servisler gerektiğinde HTTP üzerinden haberleşir; olay tabanlı entegrasyonlarda RabbitMQ/MassTransit kullanılır. Redis cache ve alışveriş sepeti gibi hızlı erişim gerektiren verileri destekler; QueueService gerçek zamanlı sıra bildirimleri için SignalR kullanır.

**Veri depolama yaklaşımı:** İlişkisel veriler servislerin kendi SQL Server veritabanlarında tutulur. Doktor, şube ve değerlendirme dokümanları MongoDB üzerinde saklanır. Redis cache/sepet ve SignalR altyapısında; Elasticsearch doktor arama indeksinde kullanılır.

## Mikroservisler

| Servis | Sorumluluk |
|---|---|
| **IdentityService** | Kullanıcı, rol, giriş ve token işlemleri |
| **DoctorService** | Doktor profilleri, uzmanlık ve çalışma bilgileri |
| **BranchService** | Sağlık kuruluşları ve şubeler |
| **PatientService** | Hasta profilleri ve doktor-hasta ilişkili hasta görünümü |
| **AppointmentService** | Randevu oluşturma, listeleme, durum ve detay işlemleri |
| **PrescriptionService** | Reçete ve reçete kalemleri |
| **PharmacyService** | Eczane/ilaç katalog ve stok işlemleri |
| **MarketService** | Sağlık ürünleri, katalog ve sepet işlemleri |
| **OrderService** | Sipariş ve sipariş kalemleri |
| **QueueService** | Hasta sırası ve SignalR gerçek zamanlı iletişimi |
| **ReviewService** | Doktor değerlendirmeleri |
| **SearchService** | Doktor arama ve Elasticsearch indeksleme |
| **API Gateway** | Ocelot ile istemci isteklerinin ilgili servislere yönlendirilmesi |

## Teknoloji yığını

| Alan | Teknolojiler |
|---|---|
| Backend | C#, .NET 11, ASP.NET Core |
| Web arayüzü | ASP.NET Core MVC, Razor Views, Bootstrap, JavaScript |
| API Gateway | Ocelot |
| Kimlik doğrulama | ASP.NET Core Identity, JWT |
| ORM / veri erişimi | Entity Framework Core, MongoDB.Driver |
| SQL veritabanı | Microsoft SQL Server 2022 |
| Doküman veritabanı | MongoDB 8 |
| Cache / gerçek zamanlı altyapı | Redis 7, SignalR |
| Mesajlaşma | RabbitMQ 4, MassTransit |
| Arama | Elasticsearch 9, Elastic.Clients.Elasticsearch |
| Uygulama desenleri | Clean Architecture (Appointment), CQRS/MediatR, FluentValidation, Mapster |
| Loglama | Serilog, Seq |
| Konteyner | Docker, Docker Compose |
| Test | xUnit, NSubstitute, Testcontainers |

## Proje yapısı

```text
Doccure/
├── ApiGateway/
│   └── Doccure.Gateway/
├── Frontends/
│   └── Doccure.WebUI/
├── Services/
│   ├── Appointment/
│   │   ├── Doccure.Appointment.Domain/
│   │   ├── Doccure.Appointment.Application/
│   │   ├── Doccure.Appointment.Infrastructure/
│   │   └── Doccure.AppointmentService/
│   ├── Branch/        └── Doccure.BranchService/
│   ├── Doctor/        └── Doccure.DoctorService/
│   ├── Identity/      └── Doccure.IdentityService/
│   ├── Market/        └── Doccure.MarketService/
│   ├── Order/         └── Doccure.OrderService/
│   ├── Patient/       └── Doccure.PatientService/
│   ├── Pharmacy/      └── Doccure.PharmacyService/
│   ├── Prescription/  └── Doccure.PrescriptionService/
│   ├── Queue/         └── Doccure.QueueService/
│   ├── Review/        └── Doccure.ReviewService/
│   └── Search/        └── Doccure.SearchService/
├── Shared/
│   ├── Doccure.Caching/
│   ├── Doccure.Contracts/
│   ├── Doccure.Messaging/
│   ├── Doccure.Observability/
│   └── Doccure.Shared/
├── Database/
│   ├── Docker/
│   └── DemoData/
├── Tests/
├── tools/
├── compose.yaml
├── compose.demo-seed.override.yaml
└── Doccure.slnx
```

## Gereksinimler

- Windows 10/11 (aşağıdaki PowerShell otomasyonları Windows PowerShell 5.1 ile hazırlanmıştır)
- Visual Studio ve ASP.NET / web geliştirme iş yükü
- .NET 11 SDK
- Docker Desktop ve Docker Compose v2
- Git

Docker Desktop'ın çalışır durumda olduğundan ve Docker'ın gerekli imajları indirebildiğinden emin olun.

## Yerel geliştirme kurulumu

Aşağıdaki akış, WebUI'yi Visual Studio'da; Gateway, mikroservisler ve altyapı servislerini Docker Compose üzerinde çalıştırır.

### 1. Depoyu klonlayın

```powershell
git clone <REPOSITORY_URL>
cd Doccure
```

### 2. Ortam dosyasını oluşturun

```powershell
Copy-Item .env.example .env
```

`.env` dosyasını açıp tüm `CHANGE_ME` değerlerini kendinize ait güçlü değerlerle değiştirin. En az aşağıdaki ayarların dolu olması gerekir:

```dotenv
MSSQL_SA_PASSWORD=KENDI_GUCLU_SQL_PAROLANIZ
RABBITMQ_DEFAULT_USER=doccure
RABBITMQ_DEFAULT_PASS=KENDI_GUCLU_RABBITMQ_PAROLANIZ
JWT_SIGNING_KEY=EN_AZ_32_BYTE_RASTGELE_ANAHTAR
SEQ_ACCEPT_EULA=Y
SEQ_ADMIN_PASSWORD=KENDI_GUCLU_SEQ_PAROLANIZ
WEBUI_ORIGIN=http://localhost:5064
IDENTITY_SEED_ROLES=true
BOOTSTRAP_ADMIN_EMAIL=admin@demo.doccure.local
BOOTSTRAP_ADMIN_PASSWORD=KENDI_GUCLU_ADMIN_PAROLANIZ
INTERNAL_SERVICE_API_KEY=UZUN_RASTGELE_SERVIS_ANAHTARI
```

`SEQ_ACCEPT_EULA=Y` değerini ayarlamadan önce Seq lisans/EULA koşullarını inceleyin ve kabul ediyorsanız kullanın. `BOOTSTRAP_ADMIN_PASSWORD`, `compose.yaml` tarafından zorunlu tutulur. `.env` dosyası kişiseldir ve Git'e gönderilmemelidir.

İsteğe bağlı doktor bootstrap hesabı için `.env` içindeki `BOOTSTRAP_DOCTOR_EMAIL` ve `BOOTSTRAP_DOCTOR_PASSWORD` alanlarını ayarlayabilirsiniz. Demo seed parolalarını özelleştirmek için `DEMO_DOCTOR_PASSWORD` ve `DEMO_PATIENT_PASSWORD` değişkenleri kullanılabilir.

### 3. İlk EF Core migration dosyalarını oluşturun

Bu kaynak pakette bazı servislerin migration klasörleri boş olabilir. İlk kurulumda proje kökünde şu script'i çalıştırın:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\tools\Generate-InitialMigrations.ps1
```

Script, eksik servisler için `InitialCreate` migration kaynaklarını üretir; kaynak migration dosyası zaten bulunan context'leri atlar. Üretilen migration `.cs` dosyalarını inceleyin ve uygulama şemasıyla birlikte Git'e ekleyin. Migration geçmişini veya migration kaynaklarını silmeyin.

### 4. Backend ve altyapı servislerini başlatın

```powershell
.\tools\Start-Doccure.ps1 -Build
```

Bu script Docker Compose yapılandırmasını doğrular, gerekli migration klasörlerini kontrol eder ve servisleri arka planda başlatır. İlk derleme ve imaj indirme işlemleri nedeniyle başlangıç biraz sürebilir.

Servis durumunu kontrol edin:

```powershell
docker compose --env-file .env ps
```

Sonraki başlatmalarda imajları yeniden derlemek gerekmiyorsa:

```powershell
.\tools\Start-Doccure.ps1
```

### 5. WebUI'yi çalıştırın

Visual Studio'da `Doccure.slnx` dosyasını açın. Başlangıç projesi olarak `Doccure.WebUI` seçin ve `Docker Gateway` launch profilini çalıştırın.

Alternatif olarak:

```powershell
dotnet run --project .\Frontends\Doccure.WebUI\Doccure.WebUI.csproj --launch-profile "Docker Gateway"
```

Web arayüzü:

- **WebUI:** http://localhost:5064
- **API Gateway:** http://localhost:5100

`Docker Gateway` profili WebUI'yi Gateway adresine bağlar. Queue/SignalR CORS ayarları da bu yerel WebUI adresini destekleyecek şekilde yapılandırılmıştır.

## Servis adresleri ve portlar

### Uygulama servisleri

| Servis | Yerel adres |
|---|---:|
| WebUI (Visual Studio) | `http://localhost:5064` |
| API Gateway | `http://localhost:5100` |
| AppointmentService | `http://localhost:5256` |
| BranchService | `http://localhost:7101` |
| DoctorService | `http://localhost:5253` |
| IdentityService | `http://localhost:5135` |
| MarketService | `http://localhost:5245` |
| OrderService | `http://localhost:5026` |
| PatientService | `http://localhost:5178` |
| PharmacyService | `http://localhost:5035` |
| PrescriptionService | `http://localhost:5095` |
| QueueService | `http://localhost:5098` |
| ReviewService | `http://localhost:5278` |
| SearchService | `http://localhost:5175` |

### Altyapı servisleri

| Servis | Yerel adres / port |
|---|---|
| SQL Server | `localhost,14330` |
| MongoDB | `localhost:27018` |
| Redis | `localhost:6379` |
| RabbitMQ AMQP | `localhost:5672` |
| RabbitMQ Management | http://localhost:15672 |
| Elasticsearch | http://localhost:9200 |
| Seq UI | http://localhost:8081 |
| Seq ingestion | `localhost:5341` |

Servisler Docker ağı içerisinde birbirlerine Compose servis adlarıyla ve `8080` portundan erişir. Yukarıdaki host portları yerel geliştirme ve hata ayıklama içindir; üretim ortamında doğrudan internete açılmamalıdır.

## Demo veri seti

Yerel demo ortamı için `Database/DemoData/` altında SQL ve MongoDB seed/verifikasyon dosyaları bulunur. Kapsamlı demo veri seti, `compose.demo-seed.override.yaml` ile etkinleştirilen seed mekanizmasını kullanır.

Temiz başlangıç ve demo verisi oluşturma işlemi:

```powershell
.\tools\Reset-And-Seed-DemoData.ps1
```

Script çalışmadan önce SQL veritabanlarının yedeğini alır ve MongoDB koleksiyonlarını aynı MongoDB volume'ünde ayrı bir yedek veritabanına kopyalar. İşlem, `RESET DOCCURE DATA` onayı ister.

**Uyarı:** Bu script yerel demo verilerini silip yeniden oluşturur. Identity kullanıcılarını (roller hariç), hasta/randevu/reçete/sipariş/sıra verilerini, ürün ve ilaç kayıtlarını, doktor/şube/değerlendirme kayıtlarını, cache ve arama verilerini sıfırlar. Üretim veya gerçek kullanıcı verisi bulunan ortamlarda çalıştırmayın. Yedek klasörlerini düzenli kontrol edin.

Demo seed setinin hedef kapsamı:

| Modül | Kayıt |
|---|---:|
| Şube | 10 |
| Doktor profili ve doktor hesabı | 15 |
| Hasta profili ve hasta hesabı | 15 |
| Randevu ve randevu detayı | 45 |
| Doktor takvim/uygunluk slotu | 500+ |
| Reçete | 18 |
| Reçete kalemi | 36 |
| Eczane ürünü/ilaç kaydı | 20 |
| Sağlık mağazası ürünü | 20 |
| Hasta alışveriş sepeti | 15 (45 kalem) |
| Sipariş | 15 |
| Sipariş kalemi | 30 |
| Hasta sıra kaydı | 15 |
| Queue randevu projeksiyonu | 45 |
| Doktor değerlendirmesi | 30 |
| Doktor arama kataloğu | 15 |

Demo verilerindeki kişiler, kurumlar, randevu notları ve reçeteler kurgusaldır. Demo hesapları ve şifreleri yerel test içindir; gerçek kullanıcılarla veya internete açık ortamlarda kullanmayın.

Görsel yollarını ve ürün görsellerini yenilemek için (mevcut kayıtları silmeden):

```powershell
.\tools\Update-VisualAssets.ps1
```

## Testler

Tüm çözümü derlemek:

```powershell
dotnet restore .\Doccure.slnx
dotnet build .\Doccure.slnx --no-restore
```

Tüm testleri çalıştırmak:

```powershell
dotnet test .\Doccure.slnx
```

Test projeleri:

- `Tests/Doccure.Appointment.UnitTests` — Appointment uygulama katmanı birim testleri.
- `Tests/Doccure.EndToEndTests` — mesaj sözleşmeleri ve Testcontainers kullanan entegrasyon/uçtan uca testleri. Bu testler için Docker Desktop çalışır durumda olmalıdır.

## Loglar ve sorun giderme

Tüm Compose servislerinin loglarını takip etmek:

```powershell
docker compose --env-file .env logs -f
```

Tek bir servisin loglarını takip etmek:

```powershell
docker compose --env-file .env logs -f appointment-service
```

Servis durumları:

```powershell
docker compose --env-file .env ps
```

Gateway readiness kontrolü:

```text
http://localhost:5100/health/ready
```

Sık karşılaşılan durumlar:

- **Servisler başlamıyor:** `.env` içindeki zorunlu değişkenleri ve `docker compose --env-file .env config` çıktısını kontrol edin.
- **Migration hatası:** İlgili servis için InitialCreate migration kaynaklarının bulunduğunu doğrulayın; gerekiyorsa `Generate-InitialMigrations.ps1` çalıştırın.
- **WebUI API'ye erişemiyor:** Visual Studio'da `Docker Gateway` profilinin seçili olduğunu ve Gateway'in `localhost:5100` üzerinde sağlıklı olduğunu kontrol edin.
- **Canlı sıra bağlantısı kurulamıyor:** QueueService loglarını, WebUI origin/CORS ayarlarını ve SignalR negotiate isteğini kontrol edin.
- **Port çakışması:** `compose.yaml` içindeki host portlarının başka uygulamalar tarafından kullanılmadığını doğrulayın.

Verileri korumak için normal durdurma sırasında `docker compose --env-file .env down` kullanın. **`docker compose down -v` komutu named volume'leri ve içlerindeki yerel verileri siler; bilinçli olarak yedek almadan çalıştırmayın.**

## Güvenlik ve demo veri uyarısı

- `.env` dosyasını, veritabanı yedeklerini (`backups/`, `*.bak`) ve kullanıcıya özel Visual Studio dosyalarını Git'e eklemeyin.
- `.env.example` yalnızca değiştirilecek örnek değerler içermelidir; gerçek parola, JWT key veya API anahtarı içermemelidir.
- Yerel servis portlarını internete açmayın. Üretim için TLS, secret management, ağ erişim politikaları, yedekleme ve izleme yapılandırmalarını ayrıca ele alın.
- Demo reçeteleri, tanılar ve kullanım metinleri yalnızca yazılım testi içindir; tıbbi tavsiye, gerçek tedavi talimatı veya resmî e-reçete değildir.

---

**Not:** Bu depo için henüz bir lisans dosyası tanımlanmamıştır. Yeniden kullanım ve dağıtım koşulları için depo sahibinin lisans tercihi ayrıca eklenmelidir.
