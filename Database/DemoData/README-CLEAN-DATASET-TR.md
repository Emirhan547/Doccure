# Doccure - Temiz başlangıç ve kapsamlı veri seti

Bu paket, Doccure'un **yerel geliştirme ortamı** için hazırlanmıştır. Kayıtlar kurgu kişilere ve kurgu sağlık kuruluşlarına aittir. İsimler, ürünler, randevu notları ve değerlendirmeler ekranları gerçekçi göstermek amacıyla yazılmıştır; tıbbi kayıtlar klinik tavsiye değildir.

## Veri kapsamı

| Modül | Beklenen kayıt |
|---|---:|
| Şubeler (MongoDB) | 10 |
| Doktor profilleri (MongoDB) | 15 |
| Doktor Identity hesapları | 15 |
| Hasta Identity hesapları | 15 |
| Hasta profilleri (PatientService) | 15 |
| Randevular | 45 |
| Randevu detayları | 45 |
| Doktor çalışma/uygunluk slotları | 500+ |
| Hasta ziyaret geçmişi | 15 |
| Reçeteler | 18 |
| Reçete kalemleri | 36 |
| Eczane ilaç/katalog kayıtları | 20 |
| Hasta mağazası ürünleri | 20 |
| Alışveriş sepetleri (Redis) | 15 (45 ürün kalemi) |
| Siparişler | 15 |
| Sipariş kalemleri | 30 |
| Hasta sıra kayıtları | 15 |
| QueueService randevu projeksiyonları | 45 |
| Doktor değerlendirmeleri (MongoDB) | 30 |
| Doktor arama kataloğu (SQL + Elasticsearch) | 15 |

## Önemli: Bu işlem temizleme yapar

`Reset-And-Seed-DemoData.ps1` aşağıdakileri siler ve yeniden oluşturur:

- Identity kullanıcılarını ve kullanıcı oturum/token kayıtlarını (roller ve şema korunur).
- Hasta profillerini ve ziyaret kayıtlarını.
- Randevuları, detaylarını, takvim slotlarını ve outbox kayıtlarını.
- Reçeteleri ve reçete kalemlerini.
- Eczane stoklarını, hasta mağazası ürünlerini ve Redis alışveriş sepetlerini.
- Siparişleri ve sipariş kalemlerini.
- Hasta sıra kayıtlarını ve QueueService randevu projeksiyonlarını.
- Search SQL read-model kayıtlarını.
- MongoDB `Branches`, `Doctors` ve `Reviews` koleksiyonlarını.
- Redis cache verisini, RabbitMQ kuyruklarındaki eski entegrasyon mesajlarını ve Elasticsearch `doctors-v2` indeksini.

**Silinmeyenler:** SQL veritabanları, EF Core migration geçmişi, ASP.NET Identity rolleri, Docker volume'leri ve uygulama şemaları. Script SQL veritabanlarını `.bak` olarak `backups/` altına alır. MongoDB `Branches`, `Doctors`, `Reviews` koleksiyonlarını aynı MongoDB volume'ündeki `DoccureBackup_<timestamp>` veritabanına kopyalar.

Script çalışırken `RESET DOCCURE DATA` onayı ister. `.env` dosyanız değiştirilmez.

## Kurulum

1. ZIP içeriğini proje köküne çıkartın ve mevcut kaynak dosyaların üzerine yazın.
2. `.env` dosyasının mevcut olduğunu ve `MSSQL_SA_PASSWORD`, `JWT_SIGNING_KEY`, `BOOTSTRAP_ADMIN_EMAIL`, `BOOTSTRAP_ADMIN_PASSWORD`, `INTERNAL_SERVICE_API_KEY`, `RABBITMQ_DEFAULT_PASS`, `SEQ_ADMIN_PASSWORD` gibi zorunlu değerlerin tanımlı olduğunu doğrulayın.
3. Windows PowerShell 5.1'de proje kökünde çalıştırın:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\tools\Reset-And-Seed-DemoData.ps1
```

4. İstenen onay metnini girin: `RESET DOCCURE DATA`.
5. Script'in `CLEAN RESEED COMPLETED.` mesajıyla bitmesini bekleyin. Bir hata oluşursa sonraki aşamaya geçmeyin; hata çıktısını inceleyin.

## Hesaplar

- Admin: `.env` içindeki `BOOTSTRAP_ADMIN_EMAIL` ve `BOOTSTRAP_ADMIN_PASSWORD`.
- Mert Özcan (doktor): `.env` içindeki `BOOTSTRAP_DOCTOR_EMAIL` ve `BOOTSTRAP_DOCTOR_PASSWORD`. Bu hesap özel bootstrap hesabıdır.
- Diğer doktor hesapları: `@demo.doccure.local` adresleri; şifre `DEMO_DOCTOR_PASSWORD` (tanımlı değilse `Doctor.Demo2026!`).
- Hasta hesapları: `@demo.doccure.local` adresleri; şifre `DEMO_PATIENT_PASSWORD` (tanımlı değilse `Patient.Demo2026!`).

Yeni doktor e-postaları: `ayse.demir`, `burak.sahin`, `elif.kaya`, `mert.ozcan`, `mehmet.yilmaz`, `can.arslan`, `zeynep.celik`, `derya.koc`, `selin.aydin`, `emre.kurt`, `ebru.sen`, `oguz.yalcin`, `busra.gunduz`, `kaan.yuce`, `melis.akin`.

Hasta e-postaları: `elif.karaca`, `burak.aydin`, `zeynep.yildiz`, `cemre.aksoy`, `deniz.arslan`, `mehmet.yalcin`, `selin.koc`, `ece.demir`, `onur.sahin`, `derya.kurt`, `kerem.polat`, `asli.cetin`, `nilay.ergin`, `oguzhan.kaya`, `merve.gunes`.

Tüm e-posta adresleri `@demo.doccure.local` alan adını kullanır. Şifreler yerel demo içindir; canlı ortamda kullanmayın.

## Tekrar çalıştırma

Bu paket temiz başlangıç içindir. Script tekrar çalıştırılırsa mevcut uygulama kayıtlarını önce yedekleyip yeniden temizler. Eski hasta hesapları (ör. önceki `ahmet@doccure.local`) bu temiz başlangıçta kaldırılır; aşağıdaki 15 yeni hasta hesabı oluşturulur. Admin ve Mert doktor bootstrap hesapları `.env` üzerinden yeniden oluşturulur. SQL raporundaki asgari adet kontrolleri, MongoDB koleksiyon kontrolleri ve Elasticsearch doktor indeksi kontrolü başarısız olursa işlem tamamlandı olarak raporlanmaz. Her çalıştırmada ayrı zaman damgalı SQL backup klasörü ve MongoDB backup database oluşturur. Disk alanınızı düzenli kontrol edin.

Sepetler Redis içine `cart:{PatientProfileId}` anahtarıyla, MarketService'in kullandığı `CartItemDto` JSON biçiminde yazılır. Her demo hasta hesabı için 3 ürünlü bir sepet hazırlanır.

## Klinik içerik uyarısı

Reçeteler, tanı notları ve kullanım ifadeleri yalnızca UI/API testi için kurgu örneklerdir. Gerçek hastalarda kullanılmamalı, tıbbi tavsiye olarak yorumlanmamalı ve gerçek e-reçete/SGK sistemine gönderilmemelidir.

### RabbitMQ temizleme adımı hakkında

Reset scripti kuyruk isimlerini RabbitMQ CLI üzerinden okur. Bazı RabbitMQ sürümleri kuyruk bulunmadığında bile `name` sütun başlığını çıktı olarak verebilir. Güncel script bu başlığı gerçek kuyruk adı olarak değerlendirmez; kuyruk yoksa bilgilendirme yapıp devam eder.

Önceki çalıştırma `[4/9]` aşamasında durduysa SQL iş verileri henüz sıfırlanmamıştır. SQL yedekleri `backups\doccure-clean-reset-*` altında, MongoDB yedeği ise `DoccureBackup_YYYYMMDD_HHMMSS` veritabanında bulunur. Hotfix sonrasında script yeniden çalıştırılabilir; bir sonraki çalıştırmada yeni bir SQL yedek dizini oluşturulur.
