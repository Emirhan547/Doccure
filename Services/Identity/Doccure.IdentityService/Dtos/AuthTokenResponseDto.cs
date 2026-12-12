namespace Doccure.IdentityService.Dtos
{
    public sealed class AuthTokenResponseDto
    {
        public required string AccessToken { get; init; }
        public required string RefreshToken { get; init; }
        public string TokenType { get; init; } = "Bearer";
        public DateTime AccessTokenExpiresAtUtc { get; init; }
        public DateTime RefreshTokenExpiresAtUtc { get; init; }
    }
}
