/* Builds 15 realistic Redis carts (3 products per patient) from seeded SQL identities and product IDs. */
SET NOCOUNT ON;
SELECT
    CONVERT(varchar(12), patient.Id) + '|' +
    CONVERT(varchar(12), product.ProductId) + '|' +
    REPLACE(product.ProductName, N'|', N'/') + '|' +
    CONVERT(varchar(30), CONVERT(decimal(18,2), product.Price)) + '|' +
    CONVERT(varchar(10), cart.Quantity)
FROM (VALUES
(N'elif.karaca@demo.doccure.local', N'Dijital ateş ölçer', 1),
(N'elif.karaca@demo.doccure.local', N'Steril gazlı bez 10''lu', 2),
(N'elif.karaca@demo.doccure.local', N'İlk yardım çantası - ev tipi', 1),
(N'burak.aydin@demo.doccure.local', N'Otomatik üst koldan tansiyon ölçer', 1),
(N'burak.aydin@demo.doccure.local', N'Nitril muayene eldiveni 100''lü', 1),
(N'burak.aydin@demo.doccure.local', N'Antiseptik cilt temizleme solüsyonu', 1),
(N'zeynep.yildiz@demo.doccure.local', N'Nemlendirici dermokozmetik losyon', 1),
(N'zeynep.yildiz@demo.doccure.local', N'Nazik yüz temizleme jeli', 1),
(N'zeynep.yildiz@demo.doccure.local', N'Göz çevresi bakım mendili', 1),
(N'cemre.aksoy@demo.doccure.local', N'Soğuk-sıcak jel kompres', 1),
(N'cemre.aksoy@demo.doccure.local', N'Hidrofil pamuk 100 g', 2),
(N'cemre.aksoy@demo.doccure.local', N'Yetişkin hasta altı örtüsü 10''lu', 1),
(N'deniz.arslan@demo.doccure.local', N'Elastik bandaj 8 cm', 2),
(N'deniz.arslan@demo.doccure.local', N'Diz destekliği - orta destek', 1),
(N'deniz.arslan@demo.doccure.local', N'Ortopedik tabanlık', 1),
(N'mehmet.yalcin@demo.doccure.local', N'Dijital ateş ölçer', 1),
(N'mehmet.yalcin@demo.doccure.local', N'Parmak tipi pulse oksimetre', 1),
(N'mehmet.yalcin@demo.doccure.local', N'Soğuk-sıcak jel kompres', 1),
(N'selin.koc@demo.doccure.local', N'Göz çevresi bakım mendili', 1),
(N'selin.koc@demo.doccure.local', N'Suni gözyaşı damlası 10 ml', 1),
(N'selin.koc@demo.doccure.local', N'Nazik yüz temizleme jeli', 1),
(N'ece.demir@demo.doccure.local', N'Otomatik üst koldan tansiyon ölçer', 1),
(N'ece.demir@demo.doccure.local', N'Hidrofil pamuk 100 g', 1),
(N'ece.demir@demo.doccure.local', N'Tek kullanımlık cerrahi maske 50''li', 2),
(N'onur.sahin@demo.doccure.local', N'İlk yardım çantası - ev tipi', 1),
(N'onur.sahin@demo.doccure.local', N'Antiseptik cilt temizleme solüsyonu', 1),
(N'onur.sahin@demo.doccure.local', N'Steril gazlı bez 10''lu', 2),
(N'derya.kurt@demo.doccure.local', N'Suni gözyaşı damlası 10 ml', 1),
(N'derya.kurt@demo.doccure.local', N'Göz çevresi bakım mendili', 1),
(N'derya.kurt@demo.doccure.local', N'Nazik yüz temizleme jeli', 1),
(N'kerem.polat@demo.doccure.local', N'Diz destekliği - orta destek', 1),
(N'kerem.polat@demo.doccure.local', N'Koltuk altı koltuk değneği çifti', 1),
(N'kerem.polat@demo.doccure.local', N'Elastik bandaj 8 cm', 1),
(N'asli.cetin@demo.doccure.local', N'Nemlendirici dermokozmetik losyon', 1),
(N'asli.cetin@demo.doccure.local', N'Nazik yüz temizleme jeli', 1),
(N'asli.cetin@demo.doccure.local', N'Tek kullanımlık cerrahi maske 50''li', 1),
(N'nilay.ergin@demo.doccure.local', N'Dijital ateş ölçer', 1),
(N'nilay.ergin@demo.doccure.local', N'Parmak tipi pulse oksimetre', 1),
(N'nilay.ergin@demo.doccure.local', N'İlk yardım çantası - ev tipi', 1),
(N'oguzhan.kaya@demo.doccure.local', N'Bilek destek bandı', 1),
(N'oguzhan.kaya@demo.doccure.local', N'Ortopedik tabanlık', 1),
(N'oguzhan.kaya@demo.doccure.local', N'Nitril muayene eldiveni 100''lü', 1),
(N'merve.gunes@demo.doccure.local', N'Otomatik üst koldan tansiyon ölçer', 1),
(N'merve.gunes@demo.doccure.local', N'Suni gözyaşı damlası 10 ml', 1),
(N'merve.gunes@demo.doccure.local', N'Yetişkin hasta altı örtüsü 10''lu', 1)
) AS cart(PatientEmail, ProductName, Quantity)
INNER JOIN DoccureIdentityDb.dbo.AspNetUsers AS identityUser
    ON identityUser.Email = cart.PatientEmail
INNER JOIN DoccurePatientDb.dbo.Patients AS patient
    ON patient.AppUserId = identityUser.Id AND patient.Status = 1
INNER JOIN DoccureMarketDb.dbo.Products AS product
    ON product.ProductName = cart.ProductName AND product.Status = 1
ORDER BY patient.Id, product.ProductId;
