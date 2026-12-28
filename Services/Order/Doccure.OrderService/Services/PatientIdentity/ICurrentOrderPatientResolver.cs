namespace Doccure.OrderService.Services.PatientIdentity;

public interface ICurrentOrderPatientResolver
{
    Task<int> ResolveAsync(CancellationToken cancellationToken = default);
}
