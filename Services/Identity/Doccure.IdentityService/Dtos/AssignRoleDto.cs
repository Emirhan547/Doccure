namespace Doccure.IdentityService.Dtos
{
    public sealed class AssignRoleDto
    {
        public string UserId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}
