namespace Doccure.PharmacyService.Dtos.MedicineDtos;

public sealed record CreateMedicineDto(string MedicineName,
                                      string Barcode,
                                      int Stock,
                                      int CriticalStockLevel,
                                      decimal UnitPrice,
                                      DateTime ExpirationDate,
                                      bool Status);
    