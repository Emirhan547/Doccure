namespace Doccure.MarketService.Services.PatientIdentity;

public interface ICurrentPatientResolver
{
    Task<int> ResolveAsync(CancellationToken cancellationToken = default);
}
