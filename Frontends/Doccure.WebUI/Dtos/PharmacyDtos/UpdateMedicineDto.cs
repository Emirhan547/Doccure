using System.ComponentModel.DataAnnotations;

namespace Doccure.WebUI.Dtos.PharmacyDtos;

public sealed class UpdateMedicineDto
{
    [Range(1, int.MaxValue)]
    public int MedicineId { get; set; }

    [Required, StringLength(150)]
    public string MedicineName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Barcode { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Range(1, int.MaxValue)]
    public int CriticalStockLevel { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }

    [DataType(DataType.Date)]
    public DateTime ExpirationDate { get; set; }

    public bool Status { get; set; }
}
