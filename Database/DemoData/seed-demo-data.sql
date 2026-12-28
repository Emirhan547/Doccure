/*
  Doccure synthetic demo dataset.
  - Idempotent: uses seed-key tables and natural keys; safe to run more than once after reset.
  - Intended for the local synthetic-data profile only; run Reset-And-Seed-DemoData.ps1 first.
  - Every name, profile, appointment note and clinical record is fictional.
  - Prescription rows are UI/test fixtures only, not medical advice or valid prescriptions.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_ID(N'DoccureIdentityDb') IS NULL OR DB_ID(N'DoccurePatientDb') IS NULL
   OR DB_ID(N'DoccureAppointmentDb') IS NULL OR DB_ID(N'DoccurePrescriptionDb') IS NULL
   OR DB_ID(N'PharmacyDb') IS NULL OR DB_ID(N'DoccureMarketDb') IS NULL
   OR DB_ID(N'DoccureOrderDb') IS NULL OR DB_ID(N'DoccureQueueDb') IS NULL
BEGIN
    THROW 51000, 'One or more Doccure demo databases are missing. Start the complete Compose stack first.', 1;
END;

IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUsers', N'U') IS NULL
   OR OBJECT_ID(N'DoccurePatientDb.dbo.Patients', N'U') IS NULL
   OR OBJECT_ID(N'DoccureAppointmentDb.dbo.Appointments', N'U') IS NULL
   OR OBJECT_ID(N'DoccureAppointmentDb.dbo.AppointmentDetails', N'U') IS NULL
   OR OBJECT_ID(N'DoccureAppointmentDb.dbo.DoctorSchedules', N'U') IS NULL
   OR OBJECT_ID(N'DoccurePrescriptionDb.dbo.Prescriptions', N'U') IS NULL
   OR OBJECT_ID(N'DoccurePrescriptionDb.dbo.PrescriptionItems', N'U') IS NULL
   OR OBJECT_ID(N'PharmacyDb.dbo.Medicines', N'U') IS NULL
   OR OBJECT_ID(N'DoccureMarketDb.dbo.Products', N'U') IS NULL
   OR OBJECT_ID(N'DoccureOrderDb.dbo.Orders', N'U') IS NULL
   OR OBJECT_ID(N'DoccureOrderDb.dbo.OrderDetails', N'U') IS NULL
   OR OBJECT_ID(N'DoccureQueueDb.dbo.PatientQueues', N'U') IS NULL
   OR OBJECT_ID(N'DoccureQueueDb.dbo.ScheduledAppointments', N'U') IS NULL
BEGIN
    THROW 51001, 'A required Doccure table is missing. Verify that each service database has been initialized.', 1;
END;

/* Private seed markers keep demo data idempotent without showing marker text in the UI. */
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.DemoSeedAppointments', N'U') IS NULL
    EXEC(N'USE DoccureAppointmentDb; CREATE TABLE dbo.DemoSeedAppointments (SeedKey nvarchar(100) NOT NULL PRIMARY KEY, AppointmentId int NOT NULL UNIQUE);');
IF OBJECT_ID(N'DoccureOrderDb.dbo.DemoSeedOrders', N'U') IS NULL
    EXEC(N'USE DoccureOrderDb; CREATE TABLE dbo.DemoSeedOrders (SeedKey nvarchar(100) NOT NULL PRIMARY KEY, OrderId int NOT NULL UNIQUE);');
IF OBJECT_ID(N'DoccureQueueDb.dbo.DemoSeedQueues', N'U') IS NULL
    EXEC(N'USE DoccureQueueDb; CREATE TABLE dbo.DemoSeedQueues (SeedKey nvarchar(100) NOT NULL PRIMARY KEY, PatientQueueId int NOT NULL UNIQUE);');

BEGIN TRANSACTION;

DECLARE @IstanbulNow datetime2(0) = DATEADD(hour, 3, SYSUTCDATETIME());
DECLARE @Today date = CAST(@IstanbulNow AS date);

/* --------------------------------------------------------------------------
   1) Pharmacy inventory: 20 fictional catalogue/stock records.
   -------------------------------------------------------------------------- */
DECLARE @Medicines TABLE
(
    MedicineName nvarchar(200), Barcode nvarchar(80), Stock int,
    CriticalStockLevel int, UnitPrice decimal(18,2), ExpirationDays int, Status bit
);
INSERT INTO @Medicines VALUES
(N'Parasetamol 500 mg tablet', N'DCC-MED-0001', 240, 40, 42.50, 540, 1),
(N'İbuprofen 200 mg tablet', N'DCC-MED-0002', 115, 30, 58.00, 420, 1),
(N'Setirizin 10 mg tablet', N'DCC-MED-0003', 82, 25, 76.90, 460, 1),
(N'Sodyum klorür %0,9 burun spreyi', N'DCC-MED-0004', 64, 20, 89.90, 330, 1),
(N'Antiseptik solüsyon 100 ml', N'DCC-MED-0005', 18, 20, 94.50, 280, 1),
(N'Dekspantenol içeren topikal krem', N'DCC-MED-0006', 52, 15, 112.00, 510, 1),
(N'Suni gözyaşı damlası', N'DCC-MED-0007', 37, 12, 138.00, 240, 1),
(N'Yara bakım pomadı', N'DCC-MED-0008', 8, 15, 126.50, 190, 1),
(N'Folik asit 400 mcg tablet', N'DCC-MED-0009', 95, 25, 68.00, 600, 1),
(N'D vitamini damla', N'DCC-MED-0010', 41, 15, 154.00, 480, 1),
(N'Magnezyum takviyesi', N'DCC-MED-0011', 29, 12, 189.00, 420, 1),
(N'Elektrolit çözeltisi saşe', N'DCC-MED-0012', 76, 20, 24.90, 390, 1),
(N'Boğaz pastili', N'DCC-MED-0013', 145, 35, 39.90, 500, 1),
(N'Nemlendirici dermokozmetik losyon', N'DCC-MED-0014', 33, 10, 245.00, 540, 1),
(N'Nazik cilt temizleme jeli', N'DCC-MED-0015', 27, 10, 219.00, 520, 1),
(N'Pediatrik parasetamol şurubu 120 mg/5 ml', N'DCC-MED-0016', 16, 8, 98.00, 300, 1),
(N'Kontakt lens bakım solüsyonu 100 ml', N'DCC-MED-0017', 0, 10, 165.00, 210, 1),
(N'Kas ve eklem bakım jeli 100 ml', N'DCC-MED-0018', 21, 8, 178.00, 400, 1),
(N'Probiyotik kapsül', N'DCC-MED-0019', 57, 15, 205.00, 450, 1),
(N'Hassas cilt bakım kremi 50 ml', N'DCC-MED-0020', 5, 10, 89.00, 60, 0);

INSERT INTO PharmacyDb.dbo.Medicines
    (MedicineName, Barcode, Stock, CriticalStockLevel, UnitPrice, ExpirationDate, Status)
SELECT m.MedicineName, m.Barcode, m.Stock, m.CriticalStockLevel, m.UnitPrice,
       DATEADD(day, m.ExpirationDays, @Today), m.Status
FROM @Medicines m
WHERE NOT EXISTS
(
    SELECT 1 FROM PharmacyDb.dbo.Medicines existing WHERE existing.Barcode = m.Barcode
);

/* --------------------------------------------------------------------------
   2) Market catalogue: 20 clinic/home-care products for the patient shop.
   -------------------------------------------------------------------------- */
DECLARE @Products TABLE
(
    ProductName nvarchar(200), Price decimal(18,2), Category nvarchar(100),
    ImageUrl nvarchar(500), Status bit
);
INSERT INTO @Products VALUES
(N'Dijital ateş ölçer', 425.00, N'Ölçüm Cihazları', N'/product_images/product-01.webp', 1),
(N'Otomatik üst koldan tansiyon ölçer', 1490.00, N'Ölçüm Cihazları', N'/product_images/product-02.webp', 1),
(N'Parmak tipi pulse oksimetre', 690.00, N'Ölçüm Cihazları', N'/product_images/product-03.webp', 1),
(N'Soğuk-sıcak jel kompres', 185.00, N'İlk Yardım', N'/product_images/product-04.webp', 1),
(N'Steril gazlı bez 10''lu', 74.90, N'İlk Yardım', N'/product_images/product-05.webp', 1),
(N'Elastik bandaj 8 cm', 89.00, N'Ortopedi ve Destek', N'/product_images/product-08.webp', 1),
(N'Hidrofil pamuk 100 g', 54.50, N'İlk Yardım', N'/product_images/product-11.svg', 1),
(N'Antiseptik cilt temizleme solüsyonu', 119.00, N'İlk Yardım', N'/product_images/product-21.svg', 1),
(N'Tek kullanımlık cerrahi maske 50''li', 145.00, N'Koruyucu Ürünler', N'/product_images/product-07.webp', 1),
(N'Nitril muayene eldiveni 100''lü', 285.00, N'Koruyucu Ürünler', N'/product_images/product-06.webp', 1),
(N'Bilek destek bandı', 239.00, N'Ortopedi ve Destek', N'/product_images/product-09.webp', 1),
(N'Diz destekliği - orta destek', 495.00, N'Ortopedi ve Destek', N'/product_images/product-12.svg', 1),
(N'Ortopedik tabanlık', 365.00, N'Ortopedi ve Destek', N'/product_images/product-10.webp', 1),
(N'Nemlendirici dermokozmetik losyon', 310.00, N'Cilt Bakımı', N'/product_images/product-14.svg', 1),
(N'Nazik yüz temizleme jeli', 265.00, N'Cilt Bakımı', N'/product_images/product-15.svg', 1),
(N'Göz çevresi bakım mendili', 132.00, N'Göz Bakımı', N'/product_images/product-16.svg', 1),
(N'Suni gözyaşı damlası 10 ml', 175.00, N'Göz Bakımı', N'/product_images/product-17.svg', 1),
(N'Yetişkin hasta altı örtüsü 10''lu', 198.00, N'Evde Bakım', N'/product_images/product-18.svg', 1),
(N'Koltuk altı koltuk değneği çifti', 1290.00, N'Ortopedi ve Destek', N'/product_images/product-19.svg', 1),
(N'İlk yardım çantası - ev tipi', 540.00, N'İlk Yardım', N'/product_images/product-20.svg', 1);

UPDATE existing
SET existing.ImageUrl = p.ImageUrl
FROM DoccureMarketDb.dbo.Products existing
INNER JOIN @Products p ON p.ProductName = existing.ProductName;

INSERT INTO DoccureMarketDb.dbo.Products (ProductName, Price, Category, ImageUrl, Status)
SELECT p.ProductName, p.Price, p.Category, p.ImageUrl, p.Status
FROM @Products p
WHERE NOT EXISTS
(
    SELECT 1 FROM DoccureMarketDb.dbo.Products existing WHERE existing.ProductName = p.ProductName
);

/* --------------------------------------------------------------------------
   3) Appointments and appointment details.
   There are 45 cross-doctor appointments; Mert's branch gets a larger schedule
   so the current Doctor account has a genuinely populated patient list.
   -------------------------------------------------------------------------- */
DECLARE @AppointmentSeeds TABLE
(
    SeedKey nvarchar(100) NOT NULL,
    DoctorId nvarchar(100) NOT NULL,
    BranchId nvarchar(100) NOT NULL,
    PatientEmail nvarchar(256) NOT NULL,
    DayOffset int NOT NULL,
    AppointmentTime time(0) NOT NULL,
    Status nvarchar(40) NOT NULL,
    Price decimal(18,2) NOT NULL,
    Complaint nvarchar(1000) NOT NULL,
    Notes nvarchar(2000) NOT NULL,
    Diagnosis nvarchar(1000) NOT NULL,
    IsFirstVisit bit NOT NULL,
    HasPrescription bit NOT NULL
);
INSERT INTO @AppointmentSeeds VALUES
(N'MERT-ELIF-001', N'65B000000000000000000004', N'65A000000000000000000002', N'elif.karaca@demo.doccure.local', -26, '09:00', N'Completed', 1700, N'Cilt kuruluğu ve dönemsel kaşıntı şikâyeti.', N'Cilt bakım rutini ve tetikleyici faktörler değerlendirildi. Kontrol önerisi paylaşıldı.', N'Dermatolojik değerlendirme', 1, 1),
(N'MERT-BURAK-001', N'65B000000000000000000004', N'65A000000000000000000002', N'burak.aydin@demo.doccure.local', -21, '10:00', N'Completed', 1700, N'Yüz bölgesinde tekrarlayan akne şikâyeti.', N'Öykü ve cilt bakım alışkanlıkları değerlendirildi. Fotoğraf takibi önerildi.', N'Akne vulgaris değerlendirmesi', 1, 1),
(N'MERT-ZEYNEP-001', N'65B000000000000000000004', N'65A000000000000000000002', N'zeynep.yildiz@demo.doccure.local', -14, '11:00', N'Completed', 1700, N'El bileklerinde kızarıklık ve hassasiyet.', N'İrritan temas olasılığı değerlendirildi. Koruyucu cilt bakımı hakkında bilgilendirme yapıldı.', N'Kontakt dermatit değerlendirmesi', 1, 1),
(N'MERT-CEMRE-001', N'65B000000000000000000004', N'65A000000000000000000002', N'cemre.aksoy@demo.doccure.local', -8, '13:30', N'Completed', 1700, N'Ciltte mevsimsel kuruluk ve gerginlik hissi.', N'Muayene bulguları kaydedildi. Nemlendirme ve takip planı oluşturuldu.', N'Kserozis değerlendirmesi', 0, 1),
(N'MERT-ONUR-001', N'65B000000000000000000004', N'65A000000000000000000002', N'onur.sahin@demo.doccure.local', -4, '14:30', N'Completed', 1700, N'Saçlı deride kepeklenme ve kaşıntı.', N'Saçlı deri muayenesi yapıldı. Şikâyetlerin seyri için kontrol planlandı.', N'Örnek seboreik dermatit değerlendirmesi', 1, 1),
(N'MERT-KEREM-001', N'65B000000000000000000004', N'65A000000000000000000002', N'kerem.polat@demo.doccure.local', -40, '15:00', N'Completed', 1700, N'Ben takibi ve cilt kontrolü talebi.', N'Lezyonlar kayıt altına alındı. Düzenli takip ve değişiklik halinde başvuru önerildi.', N'Nevüs takip muayenesi', 1, 0),
(N'MERT-ASLI-001', N'65B000000000000000000004', N'65A000000000000000000002', N'asli.cetin@demo.doccure.local', -33, '16:00', N'Completed', 1700, N'Yanak bölgesinde hassasiyet ve kızarıklık.', N'Cilt hassasiyeti ve kullanılan kozmetik ürünler değerlendirildi.', N'Hassas cilt değerlendirmesi', 1, 1),
(N'MERT-DENIZ-001', N'65B000000000000000000004', N'65A000000000000000000002', N'deniz.arslan@demo.doccure.local', 1, '09:30', N'Approved', 1700, N'Akne tedavisi kontrol randevusu.', N'Önceki değerlendirme sonrası kontrol planlandı.', N'Kontrol muayenesi bekleniyor', 0, 0),
(N'MERT-MEHMET-001', N'65B000000000000000000004', N'65A000000000000000000002', N'mehmet.yalcin@demo.doccure.local', 2, '10:30', N'Pending', 1700, N'Yeni oluşan cilt lekeleri hakkında değerlendirme talebi.', N'Ön değerlendirme için randevu oluşturuldu.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'MERT-SELIN-001', N'65B000000000000000000004', N'65A000000000000000000002', N'selin.koc@demo.doccure.local', 3, '11:30', N'Approved', 1700, N'Periyodik cilt kontrolü.', N'Rutin kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),
(N'MERT-ECE-001', N'65B000000000000000000004', N'65A000000000000000000002', N'ece.demir@demo.doccure.local', 7, '14:00', N'Pending', 1700, N'Ergenlik dönemi akne şikâyeti için ilk başvuru.', N'İlk muayene randevusu oluşturuldu.', N'İlk değerlendirme bekleniyor', 1, 0),
(N'MERT-DERYA-001', N'65B000000000000000000004', N'65A000000000000000000002', N'derya.kurt@demo.doccure.local', 10, '15:00', N'Pending', 1700, N'Ciltte kuruluk ve bakım önerisi talebi.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),

(N'AYSE-ELIF-001', N'65B000000000000000000001', N'65A000000000000000000001', N'elif.karaca@demo.doccure.local', -18, '09:30', N'Completed', 1800, N'Rutin kardiyoloji kontrolü ve tansiyon takibi.', N'Ölçüm kayıtları incelendi. Evde takip günlüğü oluşturulması konuşuldu.', N'Kardiyoloji kontrolü', 0, 1),
(N'AYSE-DENIZ-001', N'65B000000000000000000001', N'65A000000000000000000001', N'deniz.arslan@demo.doccure.local', 4, '10:30', N'Pending', 1800, N'Çarpıntı şikâyeti için değerlendirme talebi.', N'İlk başvuru randevusu oluşturuldu.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'AYSE-ASLI-001', N'65B000000000000000000001', N'65A000000000000000000001', N'asli.cetin@demo.doccure.local', 9, '14:00', N'Approved', 1800, N'Kan basıncı izlemi için kontrol.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),

(N'BURAK-BURAK-001', N'65B000000000000000000002', N'65A000000000000000000001', N'burak.aydin@demo.doccure.local', -12, '09:00', N'Completed', 1650, N'Boğaz ağrısı ve ses kısıklığı şikâyeti.', N'KBB muayenesi yapıldı. Şikâyetlerin seyri ve genel bakım hakkında bilgi verildi.', N'Üst solunum yolu değerlendirmesi', 1, 1),
(N'BURAK-KEREM-001', N'65B000000000000000000002', N'65A000000000000000000001', N'kerem.polat@demo.doccure.local', 2, '11:00', N'Approved', 1650, N'İşitme kontrolü talebi.', N'İşitme değerlendirmesi için randevu onaylandı.', N'Kontrol muayenesi bekleniyor', 1, 0),
(N'BURAK-ECE-001', N'65B000000000000000000002', N'65A000000000000000000001', N'ece.demir@demo.doccure.local', 6, '15:30', N'Pending', 1650, N'Burun tıkanıklığı şikâyeti.', N'İlk muayene randevusu oluşturuldu.', N'Ön değerlendirme bekleniyor', 1, 0),

(N'ELIF-ZEYNEP-001', N'65B000000000000000000003', N'65A000000000000000000002', N'zeynep.yildiz@demo.doccure.local', -9, '09:00', N'Completed', 1500, N'Çocuk için rutin büyüme ve gelişim kontrolü.', N'Boy-kilo ölçümleri ve gelişim basamakları kaydedildi. Aileye takip önerileri verildi.', N'Sağlam çocuk izlemi', 1, 1),
(N'ELIF-ASLI-001', N'65B000000000000000000003', N'65A000000000000000000002', N'asli.cetin@demo.doccure.local', 3, '10:00', N'Pending', 1500, N'Çocukta iştah değişikliği hakkında görüşme.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'ELIF-NILAY-001', N'65B000000000000000000003', N'65A000000000000000000002', N'nilay.ergin@demo.doccure.local', 9, '13:00', N'Approved', 1500, N'Rutin çocuk sağlığı kontrolü.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),

(N'MEHMET-ONUR-001', N'65B000000000000000000005', N'65A000000000000000000003', N'onur.sahin@demo.doccure.local', -19, '09:30', N'Completed', 1600, N'Tekrarlayan baş ağrısı şikâyeti.', N'Baş ağrısının sıklığı ve eşlik eden bulgular kaydedildi. Takip günlüğü önerildi.', N'Baş ağrısı değerlendirmesi', 1, 1),
(N'MEHMET-DENIZ-001', N'65B000000000000000000005', N'65A000000000000000000003', N'deniz.arslan@demo.doccure.local', 1, '11:00', N'Approved', 1600, N'Baş dönmesi şikâyeti için kontrol.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),
(N'MEHMET-MEHMET-001', N'65B000000000000000000005', N'65A000000000000000000003', N'mehmet.yalcin@demo.doccure.local', 5, '14:30', N'Pending', 1600, N'Unutkanlık ve uyku düzeni hakkında değerlendirme.', N'İlk görüşme için randevu oluşturuldu.', N'Ön değerlendirme bekleniyor', 1, 0),

(N'CAN-KEREM-001', N'65B000000000000000000006', N'65A000000000000000000003', N'kerem.polat@demo.doccure.local', -4, '09:00', N'Completed', 2000, N'Diz çevresinde aktivite sonrası ağrı.', N'Hareket kısıtlılığı ve aktivite öyküsü değerlendirildi. Takip planı oluşturuldu.', N'Kas-iskelet sistemi değerlendirmesi', 1, 1),
(N'CAN-CEMRE-001', N'65B000000000000000000006', N'65A000000000000000000003', N'cemre.aksoy@demo.doccure.local', 4, '10:30', N'Pending', 2000, N'Bel ve sırt bölgesinde hareketle artan rahatsızlık.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'CAN-SELIN-001', N'65B000000000000000000006', N'65A000000000000000000003', N'selin.koc@demo.doccure.local', 11, '15:00', N'Approved', 2000, N'Spor sonrası diz kontrolü.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),

(N'ZEYNEP-ASLI-001', N'65B000000000000000000007', N'65A000000000000000000004', N'asli.cetin@demo.doccure.local', -10, '09:30', N'Completed', 1550, N'El bölgesinde kuruluk ve hassasiyet.', N'Dermatolojik değerlendirme yapıldı. Koruyucu bakım önerileri paylaşıldı.', N'Dermatolojik kontrol', 1, 1),
(N'ZEYNEP-ECE-001', N'65B000000000000000000007', N'65A000000000000000000004', N'ece.demir@demo.doccure.local', 2, '11:00', N'Approved', 1550, N'Akne şikâyeti için kontrol.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),
(N'ZEYNEP-NILAY-001', N'65B000000000000000000007', N'65A000000000000000000004', N'nilay.ergin@demo.doccure.local', 6, '14:00', N'Pending', 1550, N'Cilt lekeleri hakkında danışma.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),

(N'DERYA-DERYA-001', N'65B000000000000000000008', N'65A000000000000000000004', N'derya.kurt@demo.doccure.local', -2, '09:00', N'Completed', 1550, N'Göz kuruluğu ve ekran kullanımına bağlı yorgunluk.', N'Göz muayenesi gerçekleştirildi. Ekran molaları ve takip hakkında bilgi verildi.', N'Göz sağlığı değerlendirmesi', 1, 1),
(N'DERYA-ELIF-001', N'65B000000000000000000008', N'65A000000000000000000004', N'elif.karaca@demo.doccure.local', 5, '10:30', N'Pending', 1550, N'Görme kontrolü talebi.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'DERYA-SELIN-001', N'65B000000000000000000008', N'65A000000000000000000004', N'selin.koc@demo.doccure.local', 9, '14:30', N'Approved', 1550, N'Periyodik göz kontrolü.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),

(N'SELIN-CEMRE-001', N'65B000000000000000000009', N'65A000000000000000000005', N'cemre.aksoy@demo.doccure.local', -16, '09:00', N'Completed', 1750, N'Rutin kadın sağlığı kontrolü.', N'Öykü ve muayene bulguları kaydedildi. Rutin takip planı paylaşıldı.', N'Rutin jinekolojik kontrol', 1, 1),
(N'SELIN-DERYA-001', N'65B000000000000000000009', N'65A000000000000000000005', N'derya.kurt@demo.doccure.local', 3, '11:00', N'Pending', 1750, N'Rutin kontrol ve danışmanlık talebi.', N'Randevu talebi alındı.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'SELIN-ASLI-001', N'65B000000000000000000009', N'65A000000000000000000005', N'asli.cetin@demo.doccure.local', 8, '14:00', N'Approved', 1750, N'Kontrol muayenesi.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),

(N'EMRE-MEHMET-001', N'65B000000000000000000010', N'65A000000000000000000005', N'mehmet.yalcin@demo.doccure.local', -6, '09:30', N'Completed', 1900, N'Kardiyovasküler risk değerlendirmesi için kontrol.', N'Ölçüm ve öykü bilgileri değerlendirildi. Takip planı kaydedildi.', N'Kardiyoloji değerlendirmesi', 1, 1),
(N'EMRE-ONUR-001', N'65B000000000000000000010', N'65A000000000000000000005', N'onur.sahin@demo.doccure.local', 7, '10:30', N'Pending', 1900, N'Rutin kardiyoloji muayenesi talebi.', N'İlk görüşme için randevu oluşturuldu.', N'Ön değerlendirme bekleniyor', 1, 0),
(N'EMRE-KEREM-001', N'65B000000000000000000010', N'65A000000000000000000005', N'kerem.polat@demo.doccure.local', 12, '15:00', N'Approved', 1900, N'Kontrol randevusu.', N'Kontrol randevusu onaylandı.', N'Kontrol muayenesi bekleniyor', 0, 0),
(N'EBRU-ONUR-001', N'65B000000000000000000011', N'65A000000000000000000006', N'onur.sahin@demo.doccure.local', -20, '09:30', N'Completed', 1650, N'Yıllık sağlık değerlendirmesi ve tansiyon takibi.', N'Öykü, ölçüm değerleri ve yaşam alışkanlıkları değerlendirildi. Kontrol aralığı planlandı.', N'Koruyucu sağlık değerlendirmesi', 0, 1),
(N'OGUZ-KEREM-001', N'65B000000000000000000012', N'65A000000000000000000007', N'kerem.polat@demo.doccure.local', -5, '10:30', N'Completed', 1850, N'İdrar yollarında tekrarlayan rahatsızlık hissi.', N'Şikâyet öyküsü ve önceki tetkik bilgileri incelendi. Gerekli tetkik ve kontrol planı kaydedildi.', N'Ürolojik değerlendirme', 1, 1),
(N'BUSRA-MERVE-001', N'65B000000000000000000013', N'65A000000000000000000008', N'merve.gunes@demo.doccure.local', 0, '15:00', N'Approved', 1750, N'Rutin kan değerleri ve tiroit kontrolü.', N'Önceki sonuçların ve güncel şikâyetlerin değerlendirilmesi için randevu onaylandı.', N'Endokrinoloji kontrolü bekleniyor', 0, 0),
(N'KAAN-DENIZ-001', N'65B000000000000000000014', N'65A000000000000000000009', N'deniz.arslan@demo.doccure.local', 3, '11:30', N'Pending', 1950, N'Uzun yürüyüş sonrası diz ağrısı.', N'İlk muayene için randevu oluşturuldu. Görüntüleme ve fizik muayene planlaması yapılacak.', N'Ortopedik değerlendirme bekleniyor', 1, 0),
(N'MELIS-OGUZHAN-001', N'65B000000000000000000015', N'65A000000000000000000010', N'oguzhan.kaya@demo.doccure.local', -11, '14:00', N'Completed', 1700, N'Baş ağrısı sıklığı ve uyku düzeni hakkında kontrol.', N'Baş ağrısının sıklığı, uyku düzeni ve tetikleyiciler değerlendirildi. Takip günlüğü ve kontrol aralığı konuşuldu.', N'Baş ağrısı takip değerlendirmesi', 0, 1),
(N'EBRU-ECE-001', N'65B000000000000000000011', N'65A000000000000000000006', N'ece.demir@demo.doccure.local', 7, '10:30', N'Pending', 1650, N'Genel sağlık kontrolü ve laboratuvar sonuçlarının değerlendirilmesi.', N'Rutin kontrol talebi alındı. Önceki ölçüm ve sonuçların getirilmesi istendi.', N'Genel sağlık değerlendirmesi bekleniyor', 1, 0);

DECLARE @SeedKey nvarchar(100), @DoctorId nvarchar(100), @BranchId nvarchar(100),
        @PatientEmail nvarchar(256), @PatientId nvarchar(450), @DayOffset int,
        @AppointmentTime time(0), @Status nvarchar(40), @Price decimal(18,2),
        @Complaint nvarchar(1000), @Notes nvarchar(2000), @Diagnosis nvarchar(1000),
        @IsFirstVisit bit, @HasPrescription bit, @AppointmentDate datetime2(0),
        @AppointmentId int, @PrescriptionId int, @MedicineName nvarchar(200),
        @Usage nvarchar(300), @Duration nvarchar(100), @PrescriptionUsage nvarchar(300);

DECLARE AppointmentSeedCursor CURSOR LOCAL FAST_FORWARD FOR
SELECT SeedKey, DoctorId, BranchId, PatientEmail, DayOffset, AppointmentTime, Status, Price,
       Complaint, Notes, Diagnosis, IsFirstVisit, HasPrescription
FROM @AppointmentSeeds;
OPEN AppointmentSeedCursor;
FETCH NEXT FROM AppointmentSeedCursor INTO @SeedKey, @DoctorId, @BranchId, @PatientEmail,
    @DayOffset, @AppointmentTime, @Status, @Price, @Complaint, @Notes, @Diagnosis,
    @IsFirstVisit, @HasPrescription;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM DoccureAppointmentDb.dbo.DemoSeedAppointments WHERE SeedKey = @SeedKey)
    BEGIN
        SET @PatientId = NULL;
        SELECT @PatientId = Id
        FROM DoccureIdentityDb.dbo.AspNetUsers
        WHERE Email = @PatientEmail;

        IF @PatientId IS NULL
            THROW 51002, 'A demo patient Identity account is missing. Run IdentityService demo seeding first.', 1;

        IF NOT EXISTS
        (
            SELECT 1 FROM DoccurePatientDb.dbo.Patients
            WHERE AppUserId = @PatientId AND Status = 1
        )
            THROW 51003, 'A demo patient profile is missing. Run PatientService demo seeding first.', 1;

        SET @AppointmentDate = DATEADD(
            SECOND,
            DATEDIFF(SECOND, CAST('00:00:00' AS time), @AppointmentTime),
            CAST(DATEADD(day, @DayOffset, @Today) AS datetime2(0)));

        INSERT INTO DoccureAppointmentDb.dbo.Appointments
            (DoctorId, PatientId, BranchId, AppointmentDate, Status, Price)
        VALUES
            (@DoctorId, @PatientId, @BranchId, @AppointmentDate, @Status, @Price);

        SET @AppointmentId = CAST(SCOPE_IDENTITY() AS int);

        INSERT INTO DoccureAppointmentDb.dbo.AppointmentDetails
            (AppointmentId, Complaint, Notes, Diagnosis, Prescription, IsFirstVisit, CompletedDate)
        VALUES
            (@AppointmentId, @Complaint, @Notes, @Diagnosis,
             CASE WHEN @HasPrescription = 1 THEN N'İlaç ve kullanım bilgileri ilgili reçete kaydında yer almaktadır.'
                  WHEN @Status = N'Completed' THEN N'Bu demo muayenesi için reçete düzenlenmemiştir.'
                  ELSE N'Muayene sonrası değerlendirme bekleniyor.' END,
             @IsFirstVisit,
             CASE WHEN @Status = N'Completed' THEN @AppointmentDate ELSE NULL END);

        INSERT INTO DoccureAppointmentDb.dbo.DoctorSchedules
            (DoctorId, [Date], StartTime, EndTime, IsAvailable, AppointmentId)
        VALUES
            (@DoctorId, CAST(@AppointmentDate AS date), @AppointmentTime,
             DATEADD(minute, 30, @AppointmentTime), 0, @AppointmentId);

        INSERT INTO DoccureAppointmentDb.dbo.DemoSeedAppointments (SeedKey, AppointmentId)
        VALUES (@SeedKey, @AppointmentId);

        IF @HasPrescription = 1 AND @Status = N'Completed'
           AND NOT EXISTS (SELECT 1 FROM DoccurePrescriptionDb.dbo.Prescriptions WHERE AppointmentId = @AppointmentId)
        BEGIN
            INSERT INTO DoccurePrescriptionDb.dbo.Prescriptions
                (AppointmentId, DoctorId, PatientId, CreatedDate)
            VALUES
                (@AppointmentId, @DoctorId, @PatientId, @AppointmentDate);
            SET @PrescriptionId = CAST(SCOPE_IDENTITY() AS int);

            SET @MedicineName = CASE
                WHEN @DoctorId IN (N'65B000000000000000000004', N'65B000000000000000000007') THEN N'Üre %5 nemlendirici krem'
                WHEN @DoctorId = N'65B000000000000000000001' THEN N'Magnezyum sitrat 200 mg kapsül'
                WHEN @DoctorId = N'65B000000000000000000002' THEN N'Sodyum klorür %0,9 burun spreyi'
                WHEN @DoctorId = N'65B000000000000000000003' THEN N'D vitamini damla 10 ml'
                WHEN @DoctorId = N'65B000000000000000000005' THEN N'Parasetamol 500 mg tablet'
                WHEN @DoctorId = N'65B000000000000000000006' THEN N'Diklofenak dietilamin %1,16 jel'
                WHEN @DoctorId = N'65B000000000000000000008' THEN N'Suni gözyaşı damlası'
                WHEN @DoctorId = N'65B000000000000000000009' THEN N'Folik asit 400 mcg tablet'
                ELSE N'Nemlendirici bariyer krem 50 ml' END;

            SET @PrescriptionUsage = N'Hekim değerlendirmesi doğrultusunda, reçete üzerinde belirtilen kullanım planına uyulur.';
            SET @Duration = N'Kontrol muayenesine kadar';

            INSERT INTO DoccurePrescriptionDb.dbo.PrescriptionItems
                (MedicineName, Usage, Duration, PrescriptionId)
            VALUES
                (@MedicineName, @PrescriptionUsage, @Duration, @PrescriptionId),
                (N'Cilt bakım losyonu', N'İlgili ürünün prospektüsü ve hekim bilgilendirmesi esas alınır.', N'Kontrol muayenesine kadar', @PrescriptionId);
        END;
    END;

    FETCH NEXT FROM AppointmentSeedCursor INTO @SeedKey, @DoctorId, @BranchId, @PatientEmail,
        @DayOffset, @AppointmentTime, @Status, @Price, @Complaint, @Notes, @Diagnosis,
        @IsFirstVisit, @HasPrescription;
END;
CLOSE AppointmentSeedCursor;
DEALLOCATE AppointmentSeedCursor;

/* --------------------------------------------------------------------------
   4) Open doctor schedule slots for the next two weeks.
   -------------------------------------------------------------------------- */
DECLARE @DoctorSlots TABLE (DoctorId nvarchar(100), BranchId nvarchar(100));
INSERT INTO @DoctorSlots VALUES
(N'65B000000000000000000001', N'65A000000000000000000001'),
(N'65B000000000000000000002', N'65A000000000000000000001'),
(N'65B000000000000000000003', N'65A000000000000000000002'),
(N'65B000000000000000000004', N'65A000000000000000000002'),
(N'65B000000000000000000005', N'65A000000000000000000003'),
(N'65B000000000000000000006', N'65A000000000000000000003'),
(N'65B000000000000000000007', N'65A000000000000000000004'),
(N'65B000000000000000000008', N'65A000000000000000000004'),
(N'65B000000000000000000009', N'65A000000000000000000005'),
(N'65B000000000000000000010', N'65A000000000000000000005'),
(N'65B000000000000000000011', N'65A000000000000000000006'),
(N'65B000000000000000000012', N'65A000000000000000000007'),
(N'65B000000000000000000013', N'65A000000000000000000008'),
(N'65B000000000000000000014', N'65A000000000000000000009'),
(N'65B000000000000000000015', N'65A000000000000000000010');
DECLARE @SlotDate date, @SlotDoctorId nvarchar(100), @SlotStart time(0), @Offset int;
DECLARE @OpenSlots TABLE (StartTime time(0));
INSERT INTO @OpenSlots VALUES ('09:00'), ('10:00'), ('11:00'), ('14:00'), ('15:00');
DECLARE SlotCursor CURSOR LOCAL FAST_FORWARD FOR
SELECT d.DoctorId, DATEADD(day, n.DayOffset, @Today), s.StartTime
FROM @DoctorSlots d
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14)) n(DayOffset)
CROSS JOIN @OpenSlots s
WHERE DATEDIFF(day, '19000101', DATEADD(day, n.DayOffset, @Today)) % 7 NOT IN (5, 6);
OPEN SlotCursor;
FETCH NEXT FROM SlotCursor INTO @SlotDoctorId, @SlotDate, @SlotStart;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS
    (
        SELECT 1 FROM DoccureAppointmentDb.dbo.DoctorSchedules
        WHERE DoctorId = @SlotDoctorId AND [Date] = @SlotDate
          AND StartTime = @SlotStart
    )
    BEGIN
        INSERT INTO DoccureAppointmentDb.dbo.DoctorSchedules
            (DoctorId, [Date], StartTime, EndTime, IsAvailable, AppointmentId)
        VALUES
            (@SlotDoctorId, @SlotDate, @SlotStart, DATEADD(minute, 30, @SlotStart), 1, NULL);
    END;
    FETCH NEXT FROM SlotCursor INTO @SlotDoctorId, @SlotDate, @SlotStart;
END;
CLOSE SlotCursor;
DEALLOCATE SlotCursor;

/* --------------------------------------------------------------------------
   5) Patient-facing order history. The PatientId is the PatientService profile
      key, not an Identity GUID. Product IDs are resolved by the product name.
   -------------------------------------------------------------------------- */
DECLARE @OrderSeeds TABLE
(
    SeedKey nvarchar(100), PatientEmail nvarchar(256), DaysAgo int,
    BlockNo nvarchar(50), FloorNo nvarchar(50), RoomNo nvarchar(50), Status nvarchar(40),
    Product1 nvarchar(200), Qty1 int, Product2 nvarchar(200), Qty2 int
);
INSERT INTO @OrderSeeds VALUES
(N'ORD-DEMO-001', N'elif.karaca@demo.doccure.local', 24, N'A Blok', N'3', N'12', N'Delivered', N'Dijital ateş ölçer', 1, N'Steril gazlı bez 10''lu', 2),
(N'ORD-DEMO-002', N'burak.aydin@demo.doccure.local', 18, N'B Blok', N'2', N'08', N'Delivered', N'Otomatik üst koldan tansiyon ölçer', 1, N'Nitril muayene eldiveni 100''lü', 1),
(N'ORD-DEMO-003', N'zeynep.yildiz@demo.doccure.local', 12, N'C Blok', N'1', N'04', N'Processing', N'Nemlendirici dermokozmetik losyon', 1, N'Nazik yüz temizleme jeli', 1),
(N'ORD-DEMO-004', N'cemre.aksoy@demo.doccure.local', 9, N'A Blok', N'5', N'19', N'Delivered', N'Soğuk-sıcak jel kompres', 1, N'Hidrofil pamuk 100 g', 2),
(N'ORD-DEMO-005', N'deniz.arslan@demo.doccure.local', 6, N'D Blok', N'4', N'21', N'Waiting', N'Elastik bandaj 8 cm', 2, N'Antiseptik cilt temizleme solüsyonu', 1),
(N'ORD-DEMO-006', N'selin.koc@demo.doccure.local', 4, N'B Blok', N'6', N'11', N'Processing', N'Göz çevresi bakım mendili', 1, N'Suni gözyaşı damlası 10 ml', 1),
(N'ORD-DEMO-007', N'onur.sahin@demo.doccure.local', 2, N'A Blok', N'2', N'05', N'Waiting', N'İlk yardım çantası - ev tipi', 1, N'Tek kullanımlık cerrahi maske 50''li', 1),
(N'ORD-DEMO-008', N'mehmet.yalcin@demo.doccure.local', 15, N'C Blok', N'4', N'16', N'Delivered', N'Dijital ateş ölçer', 1, N'Elastik bandaj 8 cm', 1),
(N'ORD-DEMO-009', N'ece.demir@demo.doccure.local', 13, N'A Blok', N'1', N'03', N'Processing', N'Nemlendirici dermokozmetik losyon', 1, N'Göz çevresi bakım mendili', 2),
(N'ORD-DEMO-010', N'kerem.polat@demo.doccure.local', 10, N'D Blok', N'2', N'09', N'Delivered', N'Diz destekliği - orta destek', 1, N'Soğuk-sıcak jel kompres', 1),
(N'ORD-DEMO-011', N'asli.cetin@demo.doccure.local', 8, N'B Blok', N'5', N'22', N'Waiting', N'Otomatik üst koldan tansiyon ölçer', 1, N'Hidrofil pamuk 100 g', 1),
(N'ORD-DEMO-012', N'nilay.ergin@demo.doccure.local', 7, N'A Blok', N'3', N'14', N'Processing', N'Nazik yüz temizleme jeli', 1, N'Nemlendirici dermokozmetik losyon', 1),
(N'ORD-DEMO-013', N'oguzhan.kaya@demo.doccure.local', 5, N'C Blok', N'6', N'02', N'Delivered', N'İlk yardım çantası - ev tipi', 1, N'Steril gazlı bez 10''lu', 2),
(N'ORD-DEMO-014', N'merve.gunes@demo.doccure.local', 3, N'D Blok', N'1', N'07', N'Processing', N'Parmak tipi pulse oksimetre', 1, N'Tek kullanımlık cerrahi maske 50''li', 1),
(N'ORD-DEMO-015', N'derya.kurt@demo.doccure.local', 1, N'B Blok', N'2', N'18', N'Waiting', N'Suni gözyaşı damlası 10 ml', 1, N'Göz çevresi bakım mendili', 1);

DECLARE @OrderSeedKey nvarchar(100), @OrderEmail nvarchar(256), @OrderDaysAgo int,
        @BlockNo nvarchar(50), @FloorNo nvarchar(50), @RoomNo nvarchar(50), @OrderStatus nvarchar(40),
        @Product1 nvarchar(200), @Qty1 int, @Product2 nvarchar(200), @Qty2 int,
        @PatientProfileId int, @PatientName nvarchar(200), @OrderId int,
        @ProductId1 int, @ProductId2 int, @UnitPrice1 decimal(18,2), @UnitPrice2 decimal(18,2),
        @OrderTotal decimal(18,2);
DECLARE OrderSeedCursor CURSOR LOCAL FAST_FORWARD FOR
SELECT SeedKey, PatientEmail, DaysAgo, BlockNo, FloorNo, RoomNo, Status, Product1, Qty1, Product2, Qty2
FROM @OrderSeeds;
OPEN OrderSeedCursor;
FETCH NEXT FROM OrderSeedCursor INTO @OrderSeedKey, @OrderEmail, @OrderDaysAgo, @BlockNo, @FloorNo,
    @RoomNo, @OrderStatus, @Product1, @Qty1, @Product2, @Qty2;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM DoccureOrderDb.dbo.DemoSeedOrders WHERE SeedKey = @OrderSeedKey)
    BEGIN
        SET @PatientProfileId = NULL;
        SET @PatientName = NULL;
        SET @ProductId1 = NULL;
        SET @ProductId2 = NULL;
        SET @UnitPrice1 = NULL;
        SET @UnitPrice2 = NULL;

        SELECT TOP (1)
            @PatientProfileId = p.Id,
            @PatientName = CONCAT(u.Name, N' ', u.Surname)
        FROM DoccureIdentityDb.dbo.AspNetUsers u
        INNER JOIN DoccurePatientDb.dbo.Patients p ON p.AppUserId = u.Id
        WHERE u.Email = @OrderEmail AND p.Status = 1;

        SELECT @ProductId1 = ProductId, @UnitPrice1 = Price
        FROM DoccureMarketDb.dbo.Products WHERE ProductName = @Product1;
        SELECT @ProductId2 = ProductId, @UnitPrice2 = Price
        FROM DoccureMarketDb.dbo.Products WHERE ProductName = @Product2;

        IF @PatientProfileId IS NULL OR @ProductId1 IS NULL OR @ProductId2 IS NULL
            THROW 51004, 'A demo order patient profile or product is missing.', 1;

        SET @OrderTotal = (@UnitPrice1 * @Qty1) + (@UnitPrice2 * @Qty2);
        INSERT INTO DoccureOrderDb.dbo.Orders
            (PatientId, PatientName, BlockNo, FloorNo, RoomNo, TotalPrice, OrderDate, Status)
        VALUES
            (@PatientProfileId, @PatientName, @BlockNo, @FloorNo, @RoomNo, @OrderTotal,
             DATEADD(day, -@OrderDaysAgo, @IstanbulNow), @OrderStatus);
        SET @OrderId = CAST(SCOPE_IDENTITY() AS int);

        INSERT INTO DoccureOrderDb.dbo.OrderDetails
            (OrderId, ProductId, ProductName, UnitPrice, Quantity, TotalPrice)
        VALUES
            (@OrderId, @ProductId1, @Product1, @UnitPrice1, @Qty1, @UnitPrice1 * @Qty1),
            (@OrderId, @ProductId2, @Product2, @UnitPrice2, @Qty2, @UnitPrice2 * @Qty2);

        INSERT INTO DoccureOrderDb.dbo.DemoSeedOrders (SeedKey, OrderId)
        VALUES (@OrderSeedKey, @OrderId);
    END;

    FETCH NEXT FROM OrderSeedCursor INTO @OrderSeedKey, @OrderEmail, @OrderDaysAgo, @BlockNo, @FloorNo,
        @RoomNo, @OrderStatus, @Product1, @Qty1, @Product2, @Qty2;
END;
CLOSE OrderSeedCursor;
DEALLOCATE OrderSeedCursor;

/* --------------------------------------------------------------------------
   6) Queue sample data for today's clinics. Includes Mert's Kadıköy branch.
   -------------------------------------------------------------------------- */
DECLARE @QueueSeeds TABLE
(
    SeedKey nvarchar(100), PatientEmail nvarchar(256), PatientName nvarchar(200),
    BranchId nvarchar(100), BranchName nvarchar(200), QueueNumber int,
    QueueStatus nvarchar(40), AppointmentTime nvarchar(20)
);
INSERT INTO @QueueSeeds VALUES
(N'QUEUE-KAD-001', N'elif.karaca@demo.doccure.local', N'Elif Karaca', N'65A000000000000000000002', N'Doccure Kadıköy Tıp Merkezi', 11, N'Called', N'09:00'),
(N'QUEUE-KAD-002', N'burak.aydin@demo.doccure.local', N'Burak Aydın', N'65A000000000000000000002', N'Doccure Kadıköy Tıp Merkezi', 12, N'Waiting', N'09:30'),
(N'QUEUE-KAD-003', N'zeynep.yildiz@demo.doccure.local', N'Zeynep Yıldız', N'65A000000000000000000002', N'Doccure Kadıköy Tıp Merkezi', 13, N'Waiting', N'10:00'),
(N'QUEUE-KAD-004', N'cemre.aksoy@demo.doccure.local', N'Cemre Aksoy', N'65A000000000000000000002', N'Doccure Kadıköy Tıp Merkezi', 14, N'Waiting', N'10:30'),
(N'QUEUE-SIS-001', N'deniz.arslan@demo.doccure.local', N'Deniz Arslan', N'65A000000000000000000001', N'Doccure Şişli Hastanesi', 21, N'Waiting', N'09:30'),
(N'QUEUE-GEB-001', N'mehmet.yalcin@demo.doccure.local', N'Mehmet Yalçın', N'65A000000000000000000003', N'Doccure Gebze Hastanesi', 31, N'Waiting', N'10:30'),
(N'QUEUE-IZM-001', N'ece.demir@demo.doccure.local', N'Ece Demir', N'65A000000000000000000004', N'Doccure İzmit Sağlık Merkezi', 41, N'Called', N'11:00'),
(N'QUEUE-ANK-001', N'asli.cetin@demo.doccure.local', N'Aslı Çetin', N'65A000000000000000000005', N'Doccure Çankaya Hastanesi', 51, N'Waiting', N'13:30'),
(N'QUEUE-BAK-001', N'onur.sahin@demo.doccure.local', N'Onur Şahin', N'65A000000000000000000006', N'Doccure Bakırköy Cerrahi Merkezi', 61, N'Waiting', N'09:30'),
(N'QUEUE-ATA-001', N'kerem.polat@demo.doccure.local', N'Kerem Polat', N'65A000000000000000000007', N'Doccure Ataşehir Yaşam Merkezi', 71, N'Called', N'10:00'),
(N'QUEUE-USK-001', N'merve.gunes@demo.doccure.local', N'Merve Güneş', N'65A000000000000000000008', N'Doccure Üsküdar Hastanesi', 81, N'Waiting', N'10:30'),
(N'QUEUE-DAR-001', N'deniz.arslan@demo.doccure.local', N'Deniz Arslan', N'65A000000000000000000009', N'Doccure Darıca Tıp Merkezi', 91, N'Waiting', N'11:00'),
(N'QUEUE-BAS-001', N'asli.cetin@demo.doccure.local', N'Aslı Çetin', N'65A000000000000000000010', N'Doccure Başiskele Sağlık Merkezi', 101, N'Waiting', N'11:30'),
(N'QUEUE-KAD-005', N'ece.demir@demo.doccure.local', N'Ece Demir', N'65A000000000000000000002', N'Doccure Kadıköy Tıp Merkezi', 15, N'Waiting', N'12:00'),
(N'QUEUE-SIS-002', N'nilay.ergin@demo.doccure.local', N'Nilay Ergin', N'65A000000000000000000001', N'Doccure Şişli Hastanesi', 22, N'Waiting', N'13:00');

DECLARE @QueueSeedKey nvarchar(100), @QueueEmail nvarchar(256), @QueuePatientName nvarchar(200),
        @QueueBranchId nvarchar(100), @QueueBranchName nvarchar(200), @QueueNumber int,
        @QueueStatus nvarchar(40), @QueueTime nvarchar(20), @QueuePatientId nvarchar(450),
        @PatientQueueId int;
DECLARE QueueSeedCursor CURSOR LOCAL FAST_FORWARD FOR
SELECT SeedKey, PatientEmail, PatientName, BranchId, BranchName, QueueNumber, QueueStatus, AppointmentTime
FROM @QueueSeeds;
OPEN QueueSeedCursor;
FETCH NEXT FROM QueueSeedCursor INTO @QueueSeedKey, @QueueEmail, @QueuePatientName, @QueueBranchId,
    @QueueBranchName, @QueueNumber, @QueueStatus, @QueueTime;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM DoccureQueueDb.dbo.DemoSeedQueues WHERE SeedKey = @QueueSeedKey)
    BEGIN
        SET @QueuePatientId = NULL;
        SELECT @QueuePatientId = Id FROM DoccureIdentityDb.dbo.AspNetUsers WHERE Email = @QueueEmail;
        IF @QueuePatientId IS NULL
            THROW 51005, 'A demo queue patient Identity account is missing.', 1;

        INSERT INTO DoccureQueueDb.dbo.PatientQueues
            (PatientName, PatientId, BranchId, QueueNumber, Status, BranchName, AppointmentTime)
        VALUES
            (@QueuePatientName, @QueuePatientId, @QueueBranchId, @QueueNumber,
             @QueueStatus, @QueueBranchName, @QueueTime);
        SET @PatientQueueId = CAST(SCOPE_IDENTITY() AS int);
        INSERT INTO DoccureQueueDb.dbo.DemoSeedQueues (SeedKey, PatientQueueId)
        VALUES (@QueueSeedKey, @PatientQueueId);
    END;

    FETCH NEXT FROM QueueSeedCursor INTO @QueueSeedKey, @QueueEmail, @QueuePatientName, @QueueBranchId,
        @QueueBranchName, @QueueNumber, @QueueStatus, @QueueTime;
END;
CLOSE QueueSeedCursor;
DEALLOCATE QueueSeedCursor;


/* --------------------------------------------------------------------------
   7) Patient visit history. This is a compact read model derived from completed
      appointments and uses the doctor's actual Identity GUID for the legacy
      PatientVisit.DoctorId field.
   -------------------------------------------------------------------------- */
DECLARE @DoctorIdentityMap TABLE (DoctorId nvarchar(100) NOT NULL, DoctorEmail nvarchar(256) NOT NULL);
INSERT INTO @DoctorIdentityMap VALUES
(N'65B000000000000000000001', N'ayse.demir@demo.doccure.local'),
(N'65B000000000000000000002', N'burak.sahin@demo.doccure.local'),
(N'65B000000000000000000003', N'elif.kaya@demo.doccure.local'),
(N'65B000000000000000000004', N'mert.ozcan@demo.doccure.local'),
(N'65B000000000000000000005', N'mehmet.yilmaz@demo.doccure.local'),
(N'65B000000000000000000006', N'can.arslan@demo.doccure.local'),
(N'65B000000000000000000007', N'zeynep.celik@demo.doccure.local'),
(N'65B000000000000000000008', N'derya.koc@demo.doccure.local'),
(N'65B000000000000000000009', N'selin.aydin@demo.doccure.local'),
(N'65B000000000000000000010', N'emre.kurt@demo.doccure.local'),
(N'65B000000000000000000011', N'ebru.sen@demo.doccure.local'),
(N'65B000000000000000000012', N'oguz.yalcin@demo.doccure.local'),
(N'65B000000000000000000013', N'busra.gunduz@demo.doccure.local'),
(N'65B000000000000000000014', N'kaan.yuce@demo.doccure.local'),
(N'65B000000000000000000015', N'melis.akin@demo.doccure.local');

;WITH VisitSource AS
(
    SELECT TOP (15)
        p.Id AS PatientId,
        a.AppointmentDate AS VisitDate,
        COALESCE(NULLIF(ad.Notes, N''), ad.Diagnosis) AS VisitNote,
        TRY_CONVERT(uniqueidentifier, u.Id) AS DoctorIdentityId,
        a.AppointmentId
    FROM DoccureAppointmentDb.dbo.DemoSeedAppointments marker
    INNER JOIN DoccureAppointmentDb.dbo.Appointments a ON a.AppointmentId = marker.AppointmentId
    INNER JOIN DoccureAppointmentDb.dbo.AppointmentDetails ad ON ad.AppointmentId = a.AppointmentId
    INNER JOIN DoccurePatientDb.dbo.Patients p ON p.AppUserId = a.PatientId AND p.Status = 1
    INNER JOIN @DoctorIdentityMap dm ON dm.DoctorId = a.DoctorId
    INNER JOIN DoccureIdentityDb.dbo.AspNetUsers u ON u.Email = dm.DoctorEmail
    WHERE a.Status = N'Completed'
    ORDER BY a.AppointmentDate DESC, a.AppointmentId DESC
)
INSERT INTO DoccurePatientDb.dbo.PatientVisits (Id, PatientId, VisitDate, VisitNote, DoctorId)
SELECT NEWID(), v.PatientId, v.VisitDate, v.VisitNote, v.DoctorIdentityId
FROM VisitSource v
WHERE v.DoctorIdentityId IS NOT NULL
  AND NOT EXISTS
  (
      SELECT 1 FROM DoccurePatientDb.dbo.PatientVisits existing
      WHERE existing.PatientId = v.PatientId
        AND existing.VisitDate = v.VisitDate
        AND existing.DoctorId = v.DoctorIdentityId
  );

/*
   The current QueueService schema defines AppointmentId as an IDENTITY column
   (EF Core's integer-key convention). Demo projections must preserve the
   AppointmentService key, so enable IDENTITY_INSERT for this one insert only.
   The ON/OFF statements execute on the same sqlcmd session.
*/
SET IDENTITY_INSERT DoccureQueueDb.dbo.ScheduledAppointments ON;

INSERT INTO DoccureQueueDb.dbo.ScheduledAppointments
    (AppointmentId, EventId, DoctorId, BranchId, PatientId, AppointmentDate, Price, Status,
     ReceivedAtUtc, LastEventOccurredOnUtc)
SELECT a.AppointmentId, NEWID(), a.DoctorId, a.BranchId, a.PatientId,
       a.AppointmentDate, a.Price, a.Status, SYSUTCDATETIME(), SYSUTCDATETIME()
FROM DoccureAppointmentDb.dbo.DemoSeedAppointments marker
INNER JOIN DoccureAppointmentDb.dbo.Appointments a ON a.AppointmentId = marker.AppointmentId
WHERE NOT EXISTS
(
    SELECT 1 FROM DoccureQueueDb.dbo.ScheduledAppointments existing
    WHERE existing.AppointmentId = a.AppointmentId
);

SET IDENTITY_INSERT DoccureQueueDb.dbo.ScheduledAppointments OFF;

COMMIT TRANSACTION;

/* Summary counts to make the seed run auditable. */
SELECT N'Demo patient profiles' AS Dataset, COUNT(*) AS Total
FROM DoccurePatientDb.dbo.Patients WHERE TcKimlikNo LIKE N'DEMO-PT-%'
UNION ALL
SELECT N'Demo appointments', COUNT(*) FROM DoccureAppointmentDb.dbo.DemoSeedAppointments
UNION ALL
SELECT N'Demo completed appointments', COUNT(*)
FROM DoccureAppointmentDb.dbo.DemoSeedAppointments marker
INNER JOIN DoccureAppointmentDb.dbo.Appointments a ON a.AppointmentId = marker.AppointmentId
WHERE a.Status = N'Completed'
UNION ALL
SELECT N'Demo prescriptions', COUNT(*)
FROM DoccurePrescriptionDb.dbo.Prescriptions p
INNER JOIN DoccureAppointmentDb.dbo.DemoSeedAppointments a ON a.AppointmentId = p.AppointmentId
UNION ALL
SELECT N'Demo medicines', COUNT(*) FROM PharmacyDb.dbo.Medicines WHERE Barcode LIKE N'DCC-MED-%'
UNION ALL
SELECT N'Demo market products', COUNT(*) FROM DoccureMarketDb.dbo.Products WHERE ProductName IN (SELECT ProductName FROM @Products)
UNION ALL
SELECT N'Demo orders', COUNT(*) FROM DoccureOrderDb.dbo.DemoSeedOrders
UNION ALL
SELECT N'Demo queue rows', COUNT(*) FROM DoccureQueueDb.dbo.DemoSeedQueues
UNION ALL
SELECT N'Demo patient visit history', COUNT(*) FROM DoccurePatientDb.dbo.PatientVisits;
