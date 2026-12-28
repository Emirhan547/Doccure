using System.ComponentModel.DataAnnotations;

namespace Doccure.WebUI.Dtos.PrescriptionDtos;

public sealed class PrescriptionItemDto
{
    [Required(ErrorMessage = "İlaç adı zorunludur.")]
    [StringLength(200, ErrorMessage = "İlaç adı en fazla 200 karakter olabilir.")]
    public string MedicineName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanım talimatı zorunludur.")]
    [StringLength(500, ErrorMessage = "Kullanım talimatı en fazla 500 karakter olabilir.")]
    public string Usage { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanım süresi zorunludur.")]
    [StringLength(100, ErrorMessage = "Kullanım süresi en fazla 100 karakter olabilir.")]
    public string Duration { get; set; } = string.Empty;
}
