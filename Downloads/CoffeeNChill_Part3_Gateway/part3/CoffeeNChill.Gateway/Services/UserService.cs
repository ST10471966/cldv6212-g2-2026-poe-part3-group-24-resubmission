using System.Security.Cryptography;
using System.Text;
using Azure.Data.Tables;

namespace CoffeeNChill.Gateway.Services;

/// <summary>Registration and login against the Users Azure Table (PartitionKey = Role, RowKey = Email).</summary>
public class UserService(TableServiceClient tables, TokenService tokens, IConfiguration config)
{
    // Verified against when the email is unknown, so response time does not reveal which emails exist.
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("not-a-real-password");

    private readonly TableClient _table = tables.GetTableClient("Users");
    private bool _ready;

    public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto req)
    {
        await EnsureTableAsync();

        // Public sign-up creates Customers only; Staff/Admin need the registration code from configuration.
        if (req.Role != Roles.Customer)
        {
            var expected = config["Registration:StaffCode"];
            var supplied = req.RegistrationCode ?? string.Empty;
            var valid = !string.IsNullOrEmpty(expected) &&
                        CryptographicOperations.FixedTimeEquals(
                            Encoding.UTF8.GetBytes(supplied), Encoding.UTF8.GetBytes(expected));
            if (!valid)
                throw new ForbiddenException("A valid registration code is required for Staff and Admin accounts.");
        }

        var email = req.Email.Trim().ToLowerInvariant();
        if (await FindByEmailAsync(email) is not null)
            throw new ConflictException("An account with this email already exists.");

        var user = new UserEntity
        {
            PartitionKey = req.Role,
            RowKey = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FullName = req.FullName.Trim(),
            CreatedDate = DateTimeOffset.UtcNow
        };
        await _table.AddEntityAsync(user);

        return new RegisterResponseDto("Account created.", email, req.Role);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto req)
    {
        await EnsureTableAsync();

        var user = await FindByEmailAsync(req.Email.Trim().ToLowerInvariant());
        var passwordOk = BCrypt.Net.BCrypt.Verify(req.Password, user?.PasswordHash ?? DummyHash);
        if (user is null || !passwordOk)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (token, expires) = tokens.Create(user);
        return new LoginResponseDto(token, expires, user.RowKey, user.FullName, user.PartitionKey);
    }

    private async Task<UserEntity?> FindByEmailAsync(string email)
    {
        // Email is the RowKey, so search every role partition.
        await foreach (var user in _table.QueryAsync<UserEntity>(TableClient.CreateQueryFilter($"RowKey eq {email}")))
            return user;
        return null;
    }

    private async Task EnsureTableAsync()
    {
        if (_ready) return;
        await _table.CreateIfNotExistsAsync();
        _ready = true;
    }
}
