using Doccure.PharmacyService.Context;
using Doccure.PharmacyService.Dtos.MedicineDtos;
using Doccure.PharmacyService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PharmacyService.Services.MedicineServices;

public class MedicineService(PharmacyContext _context) : IMedicineService
{
    
    public async Task<List<ResultMedicineDto>> GetAllMedicineAsync()
    {
        var values = await _context.Medicines.ToListAsync();
        return values.Adapt<List<ResultMedicineDto>>();
    }

    public async Task<GetByIdMedicineDto> GetByIdMedicineAsync(int id)
    {
        var value = await _context.Medicines.FindAsync(id);
        return value.Adapt<GetByIdMedicineDto>();
    }

    public async Task CreateMedicineAsync(CreateMedicineDto createMedicineDto)
    {
        var value =createMedicineDto.Adapt<Medicine>();
        await _context.Medicines.AddAsync(value);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMedicineAsync(UpdateMedicineDto updateMedicineDto)
    {
        var value = await _context.Medicines.FirstOrDefaultAsync(x => x.MedicineId == updateMedicineDto.MedicineId);
        updateMedicineDto.Adapt(value);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMedicineAsync(int id)
    {
        var value = await _context.Medicines.FindAsync(id);
        _context.Medicines.Remove(value);
        await _context.SaveChangesAsync();
    }
}
