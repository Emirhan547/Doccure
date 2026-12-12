using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Doccure.IdentityService.Context;
using Doccure.IdentityService.Dtos;
using Doccure.IdentityService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Doccure.IdentityService.Services.AuthServices;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    DoccureContext context,
    IConfiguration configuration) : IAuthService
{
    private const string RefreshTokenLoginProvider = "Doccure";
    private const string RefreshTokenNamePrefix = "RefreshToken:";

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Username.Trim(),
            Name = dto.Name.Trim(),
            Surname = dto.Surname.Trim(),
            City = dto.City?.Trim(),
            Email = dto.Email.Trim()
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return false;
        }

        // Self-registration creates a Patient account. Privileged roles are assigned separately.
        var roleResult = await userManager.AddToRoleAsync(user, "Patient");
        if (roleResult.Succeeded)
        {
            return true;
        }

        // Avoid leaving a partially registered account without its default role.
        await userManager.DeleteAsync(user);
        return false;
    }

    public async Task<AuthTokenResponseDto?> LoginAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(dto.Email.Trim());
        if (user is null)
        {
            return null;
        }

        var result = await signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return null;
        }

        return await CreateTokenPairAsync(user, cancellationToken);
    }

    public async Task<AuthTokenResponseDto?> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (!TryParseRefreshToken(refreshToken, out var tokenId, out var secret))
        {
            return null;
        }

        await using var transaction = await context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var tokenName = $"{RefreshTokenNamePrefix}{tokenId:N}";
        var storedToken = await context.UserTokens.SingleOrDefaultAsync(
            token => token.LoginProvider == RefreshTokenLoginProvider && token.Name == tokenName,
            cancellationToken);

        if (storedToken is null || !IsRefreshTokenValid(storedToken.Value, secret))
        {
            return null;
        }

        var user = await userManager.FindByIdAsync(storedToken.UserId);
        if (user is null)
        {
            context.UserTokens.Remove(storedToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        // Rotation: the old refresh token is removed in the same transaction that stores its replacement.
        context.UserTokens.Remove(storedToken);
        var tokenResponse = await CreateTokenPairAsync(user, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return tokenResponse;
    }

    public async Task<bool> RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (!TryParseRefreshToken(refreshToken, out var tokenId, out var secret))
        {
            return false;
        }

        await using var transaction = await context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var tokenName = $"{RefreshTokenNamePrefix}{tokenId:N}";
        var storedToken = await context.UserTokens.SingleOrDefaultAsync(
            token => token.LoginProvider == RefreshTokenLoginProvider && token.Name == tokenName,
            cancellationToken);

        if (storedToken is null || !IsRefreshTokenValid(storedToken.Value, secret))
        {
            return false;
        }

        context.UserTokens.Remove(storedToken);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task<AuthTokenResponseDto> CreateTokenPairAsync(
        AppUser user,
        CancellationToken cancellationToken)
    {
        var jwtSettings = configuration.GetSection("Jwt");
        var signingKey = jwtSettings["Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
        var audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience is not configured.");

        var accessTokenMinutes = int.TryParse(jwtSettings["ExpireMinutes"], out var minutes)
            ? Math.Clamp(minutes, 1, 60)
            : 15;
        var refreshTokenDays = int.TryParse(jwtSettings["RefreshTokenExpireDays"], out var days)
            ? Math.Clamp(days, 1, 90)
            : 14;

        var now = DateTime.UtcNow;
        var accessTokenExpiry = now.AddMinutes(accessTokenMinutes);
        var refreshTokenExpiry = now.AddDays(refreshTokenDays);
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new("name", user.Name ?? string.Empty),
            new("surname", user.Surname ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: accessTokenExpiry,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshTokenId = Guid.NewGuid();
        var refreshTokenSecret = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        var rawRefreshToken = $"{refreshTokenId:N}.{refreshTokenSecret}";

        context.UserTokens.Add(new IdentityUserToken<string>
        {
            UserId = user.Id,
            LoginProvider = RefreshTokenLoginProvider,
            Name = $"{RefreshTokenNamePrefix}{refreshTokenId:N}",
            Value = $"{HashRefreshToken(refreshTokenSecret)}:{refreshTokenExpiry.Ticks.ToString(CultureInfo.InvariantCulture)}"
        });

        await context.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            AccessTokenExpiresAtUtc = accessTokenExpiry,
            RefreshTokenExpiresAtUtc = refreshTokenExpiry
        };
    }

    private static bool TryParseRefreshToken(string? refreshToken, out Guid tokenId, out string secret)
    {
        tokenId = Guid.Empty;
        secret = string.Empty;

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return false;
        }

        var parts = refreshToken.Split('.', 2);
        if (parts.Length != 2 ||
            !Guid.TryParseExact(parts[0], "N", out tokenId) ||
            string.IsNullOrWhiteSpace(parts[1]))
        {
            return false;
        }

        secret = parts[1];
        return true;
    }

    private static bool IsRefreshTokenValid(string? storedValue, string providedSecret)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
        {
            return false;
        }

        var parts = storedValue.Split(':', 2);
        if (parts.Length != 2 ||
            !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var expiryTicks) ||
            expiryTicks <= DateTime.UtcNow.Ticks)
        {
            return false;
        }

        try
        {
            var providedHash = Convert.FromHexString(HashRefreshToken(providedSecret));
            var storedHash = Convert.FromHexString(parts[0]);
            return CryptographicOperations.FixedTimeEquals(providedHash, storedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string HashRefreshToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
