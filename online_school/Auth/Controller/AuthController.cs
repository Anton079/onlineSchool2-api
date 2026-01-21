using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_school.Auth.Services;
using System.ComponentModel.DataAnnotations;

namespace online_school.Auth.Controller
{
    public record LoginResponse(string Token, DateTime ExpiresAt, string Role);

    public record LoginRequest
    {
        [Required]
        public string Username { get; init; } = string.Empty;

        [Required]
        public string Password { get; init; } = string.Empty;
    }

    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserAuthenticator _authenticator;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserAuthenticator authenticator, IJwtTokenGenerator tokenGenerator, ILogger<AuthController> logger)
        {
            _authenticator = authenticator;
            _tokenGenerator = tokenGenerator;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _authenticator.AuthenticateAsync(request.Username, request.Password, cancellationToken);
            if (user is null)
            {
                _logger.LogInformation("Invalid login attempt for {Username}", request.Username);
                return Unauthorized("Invalid credentials");
            }

            var generated = _tokenGenerator.GenerateToken(user);
            return Ok(new LoginResponse(generated.Token, generated.ExpiresAt, user.Role));
        }
    }
}
