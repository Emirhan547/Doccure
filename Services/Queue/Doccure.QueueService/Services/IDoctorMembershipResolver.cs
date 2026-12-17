namespace Doccure.QueueService.Services;

public sealed record DoctorMembership(string DoctorId, string BranchId);

public interface IDoctorMembershipResolver
{
    Task<DoctorMembership?> ResolveAsync(
        string? accessToken,
        CancellationToken cancellationToken = default);
}
