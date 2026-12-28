/* Updates only product image paths. Product IDs, prices, inventory, orders and other data remain unchanged. */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @ProductImages TABLE (ProductName nvarchar(200) NOT NULL PRIMARY KEY, ImageUrl nvarchar(500) NOT NULL);
INSERT INTO @ProductImages (ProductName, ImageUrl) VALUES
    (N'Dijital ateş ölçer', N'/product_images/product-01.webp'),
    (N'Otomatik üst koldan tansiyon ölçer', N'/product_images/product-02.webp'),
    (N'Parmak tipi pulse oksimetre', N'/product_images/product-03.webp'),
    (N'Soğuk-sıcak jel kompres', N'/product_images/product-04.webp'),
    (N'Steril gazlı bez 10''lu', N'/product_images/product-05.webp'),
    (N'Elastik bandaj 8 cm', N'/product_images/product-08.webp'),
    (N'Hidrofil pamuk 100 g', N'/product_images/product-11.svg'),
    (N'Antiseptik cilt temizleme solüsyonu', N'/product_images/product-21.svg'),
    (N'Tek kullanımlık cerrahi maske 50''li', N'/product_images/product-07.webp'),
    (N'Nitril muayene eldiveni 100''lü', N'/product_images/product-06.webp'),
    (N'Bilek destek bandı', N'/product_images/product-09.webp'),
    (N'Diz destekliği - orta destek', N'/product_images/product-12.svg'),
    (N'Ortopedik tabanlık', N'/product_images/product-10.webp'),
    (N'Nemlendirici dermokozmetik losyon', N'/product_images/product-14.svg'),
    (N'Nazik yüz temizleme jeli', N'/product_images/product-15.svg'),
    (N'Göz çevresi bakım mendili', N'/product_images/product-16.svg'),
    (N'Suni gözyaşı damlası 10 ml', N'/product_images/product-17.svg'),
    (N'Yetişkin hasta altı örtüsü 10''lu', N'/product_images/product-18.svg'),
    (N'Koltuk altı koltuk değneği çifti', N'/product_images/product-19.svg'),
    (N'İlk yardım çantası - ev tipi', N'/product_images/product-20.svg');

UPDATE product
SET product.ImageUrl = image.ImageUrl
FROM DoccureMarketDb.dbo.Products AS product
INNER JOIN @ProductImages AS image ON image.ProductName = product.ProductName;

SELECT @@ROWCOUNT AS UpdatedProductImageCount;
