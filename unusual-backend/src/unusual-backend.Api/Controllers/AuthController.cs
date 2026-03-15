using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using unusual_backend.Application.DTOs;
using unusual_backend.Application.Services.IServices;

namespace unusual_backend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        public AuthController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        public sealed class GoogleLoginRequest
        {
            public string IdToken { get; init; } = "";
        }

        public sealed class EmailLoginRequest
        {
            public string Email { get; init; } = "";
            public string Password { get; init; } = "";
        }

        public sealed class AuthResponse
        {
            public string AccessToken { get; init; } = "";
            public string UserId { get; init; } = "";
            public string Email { get; init; } = "";
            public string TargetLanguage { get; init; } = "en";
            public bool IsNewUser { get; init; }
        }

        [HttpPost("google")]
        public async Task<ActionResult<AuthResponse>> GoogleLogin(
            [FromBody] GoogleLoginRequest req,
            CancellationToken ct = default)
        {
            // Validate Google ID token
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _config["Google:ClientId"] }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(req.IdToken, settings);
            }
            catch (InvalidJwtException)
            {
                return Unauthorized("Invalid Google token");
            }

            // Find or create user by email
            var isNewUser = false;
            var user = await _userService.GetByEmailAsync(payload.Email, ct);
            if (user is null)
            {
                isNewUser = true;
                var userId = await _userService.CreateAsync(new UserDTOs.CreateRequest
                {
                    Email = payload.Email,
                    Password = "",
                    TargetLanguage = "en"
                }, ct);
                user = await _userService.GetByIdAsync(userId, ct);
            }

            // Generate JWT
            var token = GenerateJwt(user!);

            return Ok(new AuthResponse
            {
                AccessToken = token,
                UserId = user!.Id.ToString(),
                Email = user.Email,
                TargetLanguage = user.TargetLanguage,
                IsNewUser = isNewUser
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> EmailLogin(
            [FromBody] EmailLoginRequest req,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Email and password are required.");

            var user = await _userService.ValidatePasswordAsync(req.Email, req.Password, ct);
            if (user is null)
                return Unauthorized("Invalid email or password.");

            var token = GenerateJwt(user);

            return Ok(new AuthResponse
            {
                AccessToken = token,
                UserId = user.Id.ToString(),
                Email = user.Email,
                TargetLanguage = user.TargetLanguage,
                IsNewUser = false
            });
        }

        private string GenerateJwt(UserDTOs.Detail user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("userId", user.Id.ToString())
            };

            var expMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "1440");

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
