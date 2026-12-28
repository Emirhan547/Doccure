namespace Doccure.WebUI.Dtos.PharmacyDtos;

public sealed class GetByIdMedicineDto
{
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int CriticalStockLevel { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool Status { get; set; }
}
