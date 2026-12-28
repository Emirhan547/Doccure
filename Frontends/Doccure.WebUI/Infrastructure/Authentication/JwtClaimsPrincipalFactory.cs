using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Doccure.WebUI.Infrastructure.Authentication;

/// <summary>
/// Builds the WebUI cookie principal from the JWT payload returned directly by
/// the trusted Identity API over the configured API Gateway connection.
/// The API services still validate the original JWT signature and authorization.
/// </summary>
public static class JwtClaimsPrincipalFactory
{
    public static ClaimsPrincipal Create(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var parts = accessToken.Split('.');
        if (parts.Length != 3)
        {
            throw new InvalidDataException("Identity API geçersiz bir access token döndürdü.");
        }

        var payload = parts[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

        using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
        var root = document.RootElement;
        var claims = new List<Claim>();

        AddStringClaim(root, "name", ClaimTypes.GivenName, claims);
        AddStringClaim(root, "surname", ClaimTypes.Surname, claims);
        AddStringClaimFromAny(root, [ClaimTypes.Email, "email"], ClaimTypes.Email, claims);
        AddStringClaimFromAny(root, [ClaimTypes.NameIdentifier, "nameid", "sub"], ClaimTypes.NameIdentifier, claims);

        var displayName = GetString(root, "name");
        var surname = GetString(root, "surname");
        var fullName = string.Join(" ", new[] { displayName, surname }
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        if (!string.IsNullOrWhiteSpace(fullName))
        {
            claims.Add(new Claim(ClaimTypes.Name, fullName));
        }

        AddRoles(root, claims);

        if (!claims.Any(claim => claim.Type == ClaimTypes.Role))
        {
            throw new InvalidDataException("Access token içerisinde kullanıcı rolü bulunamadı.");
        }

        var identity = new ClaimsIdentity(
            claims,
            authenticationType: "Doccure.WebUI.Cookie",
            nameType: ClaimTypes.Name,
            roleType: ClaimTypes.Role);

        return new ClaimsPrincipal(identity);
    }

    private static void AddStringClaim(
        JsonElement root,
        string jsonName,
        string claimType,
        ICollection<Claim> claims)
    {
        var value = GetString(root, jsonName);
        if (!string.IsNullOrWhiteSpace(value))
        {
            claims.Add(new Claim(claimType, value));
        }
    }

    private static void AddStringClaimFromAny(
        JsonElement root,
        IEnumerable<string> propertyNames,
        string claimType,
        ICollection<Claim> claims)
    {
        foreach (var propertyName in propertyNames)
        {
            var value = GetString(root, propertyName);
            if (!string.IsNullOrWhiteSpace(value))
            {
                claims.Add(new Claim(claimType, value));
                return;
            }
        }
    }

    private static string? GetString(JsonElement root, string propertyName)
    {
        return root.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }

    private static void AddRoles(JsonElement root, ICollection<Claim> claims)
    {
        var roleNames = new[]
        {
            ClaimTypes.Role,
            "role",
            "roles"
        };

        foreach (var roleName in roleNames)
        {
            if (!root.TryGetProperty(roleName, out var roleElement))
            {
                continue;
            }

            if (roleElement.ValueKind == JsonValueKind.String)
            {
                var role = roleElement.GetString();
                if (!string.IsNullOrWhiteSpace(role))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            else if (roleElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in roleElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item.GetString()))
                    {
                        claims.Add(new Claim(ClaimTypes.Role, item.GetString()!));
                    }
                }
            }
        }
    }
}
