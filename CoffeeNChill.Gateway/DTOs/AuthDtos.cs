namespace CoffeeNChill.Gateway.DTOs;

/// <summary>Registration details. Customers register freely; Staff and Admin need a registration code.</summary>
public class RegisterRequestDto
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; init; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; init; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 2)] public string FullName { get; init; } = string.Empty;
    [Required, RegularExpression("^(Admin|Staff|Customer)$", ErrorMessage = "Role must be Admin, Staff or Customer.")] public string Role { get; init; } = string.Empty;
    public string? RegistrationCode { get; init; }
}

public record RegisterResponseDto(string Message, string Email, string Role);

public class LoginRequestDto
{
    [Required, EmailAddress] public string Email { get; init; } = string.Empty;
    [Required] public string Password { get; init; } = string.Empty;
}

/// <summary>Returned on successful login. Send the token as <c>Authorization: Bearer {token}</c>.</summary>
public record LoginResponseDto(string Token, DateTime ExpiresAtUtc, string Email, string FullName, string Role);

public record MeResponseDto(string? Name, string? Email, string? Role);
