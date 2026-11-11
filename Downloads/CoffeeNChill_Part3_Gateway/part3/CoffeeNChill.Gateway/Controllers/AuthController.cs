namespace CoffeeNChill.Gateway.Controllers;

/// <summary>Registration, login and token inspection.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(UserService users) : ControllerBase
{
    /// <summary>Creates an account. Passwords are stored as BCrypt hashes in the Users table.</summary>
    /// <remarks>Customers can register freely. Staff and Admin accounts require a valid <c>registrationCode</c>.</remarks>
    [HttpPost("register"), AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponseDto>> Register(RegisterRequestDto request)
    {
        var result = await users.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Validates credentials and returns a signed JWT (Name, Email and Role claims, 2 hour expiry).</summary>
    [HttpPost("login"), AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
        => Ok(await users.LoginAsync(request));

    /// <summary>Returns the identity inside the supplied token. Handy for testing authorization.</summary>
    [HttpGet("me"), Authorize]
    [ProducesResponseType(typeof(MeResponseDto), StatusCodes.Status200OK)]
    public ActionResult<MeResponseDto> Me()
        => Ok(new MeResponseDto(User.Identity?.Name, User.FindFirstValue(ClaimTypes.Email), User.FindFirstValue(ClaimTypes.Role)));
}
