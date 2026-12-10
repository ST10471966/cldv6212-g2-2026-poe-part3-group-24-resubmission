using System.Security.Claims;
using System.Text;
using CoffeeNChill.Gateway.Models;
using CoffeeNChill.Gateway.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CoffeeNChill.Gateway.Tests;

public class TokenServiceTests
{
    private const string Key = "unit-test-signing-key-that-is-at-least-32-chars";
    private const string Issuer = "CoffeeNChill.Gateway";
    private const string Audience = "CoffeeNChill.Clients";

    private static TokenService CreateService() =>
        new(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = Key,
            ["Jwt:Issuer"] = Issuer,
            ["Jwt:Audience"] = Audience,
            ["Jwt:ExpiryMinutes"] = "120"
        }).Build());

    private static UserEntity StaffUser() => new()
    {
        PartitionKey = Roles.Staff,
        RowKey = "barista@coffeenchill.ac.za",
        FullName = "Barista One",
        PasswordHash = "irrelevant"
    };

    private static TokenValidationParameters ValidationParameters() => new()
    {
        ValidIssuer = Issuer,
        ValidAudience = Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key))
    };

    [Fact]
    public async Task Create_ReturnsValidToken_WithNameEmailAndRoleClaims()
    {
        var (token, _) = CreateService().Create(StaffUser());

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, ValidationParameters());

        Assert.True(result.IsValid);
        Assert.Equal("Barista One", result.ClaimsIdentity.FindFirst(ClaimTypes.Name)?.Value);
        Assert.Equal("barista@coffeenchill.ac.za", result.ClaimsIdentity.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal(Roles.Staff, result.ClaimsIdentity.FindFirst(ClaimTypes.Role)?.Value);
    }

    [Fact]
    public void Create_SetsExpiryRoughlyTwoHoursAhead()
    {
        var (_, expires) = CreateService().Create(StaffUser());

        var minutesAhead = (expires - DateTime.UtcNow).TotalMinutes;
        Assert.InRange(minutesAhead, 118, 121);
    }

    [Fact]
    public async Task Token_SignedWithDifferentKey_IsRejected()
    {
        var (token, _) = CreateService().Create(StaffUser());
        var wrongKey = ValidationParameters();
        wrongKey.IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("a-completely-different-key-of-32-plus-chars"));

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, wrongKey);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Create_WithoutKey_Throws()
    {
        var service = new TokenService(new ConfigurationBuilder().Build());

        Assert.Throws<InvalidOperationException>(() => service.Create(StaffUser()));
    }
}
