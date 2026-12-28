namespace Doccure.IdentityService.Dtos;

public sealed class InternalUserLookupRequest
{
    public List<string> UserIds { get; set; } = [];
}
