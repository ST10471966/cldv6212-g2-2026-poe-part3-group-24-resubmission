namespace CoffeeNChill.Gateway.DTOs;

/// <summary>Registration details. Customers register freely; Staff and Admin need a registration code.</summary>
public record RegisterRequestDto(
    [property: Required, EmailAddress, StringLength(254)] string Email,
    [property: Required, StringLength(100, MinimumLength = 8)] string Password,
    [property: Required, StringLength(100, MinimumLength = 2)] string FullName,
    [property: Required, RegularExpression("^(Admin|Staff|Customer)$", ErrorMessage = "Role must be Admin, Staff or Customer.")] string Role,
    string? RegistrationCode = null);

public record RegisterResponseDto(string Message, string Email, string Role);

public record LoginRequestDto(
    [property: Required, EmailAddress] string Email,
    [property: Required] string Password);

/// <summary>Returned on successful login. Send the token as <c>Authorization: Bearer {token}</c>.</summary>
public record LoginResponseDto(string Token, DateTime ExpiresAtUtc, string Email, string FullName, string Role);

public record MeResponseDto(string? Name, string? Email, string? Role);
