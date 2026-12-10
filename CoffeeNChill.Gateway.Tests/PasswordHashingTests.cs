namespace CoffeeNChill.Gateway.Tests;

/// <summary>Checks the BCrypt behaviour the Users table relies on.</summary>
public class PasswordHashingTests
{
    [Fact]
    public void Hash_IsNotThePlainPassword_AndUsesBCryptFormat()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        Assert.NotEqual("Password123!", hash);
        Assert.StartsWith("$2", hash);
    }

    [Fact]
    public void Verify_AcceptsCorrectPassword_RejectsWrongOne()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", hash));
        Assert.False(BCrypt.Net.BCrypt.Verify("WrongPassword!", hash));
    }

    [Fact]
    public void SamePassword_ProducesDifferentHashes_BecauseOfSalt()
    {
        Assert.NotEqual(BCrypt.Net.BCrypt.HashPassword("Password123!"),
                        BCrypt.Net.BCrypt.HashPassword("Password123!"));
    }
}
