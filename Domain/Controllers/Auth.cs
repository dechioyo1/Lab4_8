using Microsoft.AspNetCore.Mvc;
using MIA_Lab4_4.Models;
using MIA_Lab4_4.Services;
using MIA_Lab4_4.Helpers;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MIA_Lab4_4.Controller;

public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}
public class RegisterModel
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

}
public class ProfileUpdateModel
{
    public string Username { get; set; }
    public Roles role { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IProfileService _userService;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordHasher _passwordHasher;

    public AuthController(IProfileService userService, JwtTokenGenerator jwtTokenGenerator, IPasswordHasher passwordHasher)
    {
        _userService = userService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    [Authorize(Roles = $"{nameof(Roles.Admin)}")]

    public async Task<IActionResult> Register(RegisterModel user)
    {
        var existingUser = await _userService.GetByUsernameAsync(user.Username);
        if (existingUser != null)
            return BadRequest("Користувач уже існує.");

        user.Password = _passwordHasher.HashPassword(user.Password);
        Profile dto = new Profile();
        dto.Id = string.Empty;
        dto.Username = user.Username;
        dto.Email = user.Email;
        dto.Password = user.Password;
        dto.Role = Roles.User;
        await _userService.CreateAsync(dto);

        return Ok("Користувач зареєстрований.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        var user = await _userService.GetByUsernameAsync(model.Username);
        if (user == null)
            return Unauthorized("Неправильний нікнейм або пароль.");

        if (!_passwordHasher.Verify(model.Password, user.Password))
            return Unauthorized("Неправильний нікнейм або пароль.");

        var token = _jwtTokenGenerator.Generate(user);
        // Генеруємо refresh token
         var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        // Зберігаємо refresh token у користувача
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _userService.UpdateAsync(user);

        return Ok(new {
            Token = token,
            RefreshToken = refreshToken,
            TokenExpiryTime = DateTime.UtcNow.AddMinutes(60),
            RefreshTokenExpiryTime = user.RefreshTokenExpiryTime
        });
    }
    [Authorize]
    [HttpGet("whoami")]
    public IActionResult WhoAmI()
    {
        var name = User.Identity?.Name;
        var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value);
        return Ok(new { name, roles });
    }
    [Authorize(Roles = $"{nameof(Roles.Admin)}")]
    [HttpPost("roleSet")]
    public async Task<IActionResult> RoleSet(ProfileUpdateModel model)
    {
        var user = await _userService.GetByUsernameAsync(model.Username);
        if (user == null)
            return NotFound("Користувача не існує.");
        user.Role = model.role;
        await _userService.UpdateAsync(user);
        return Ok(new { username = user.Username, roles = user.Role, rolesValue = (int)user.Role });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromHeader(Name = "Authorization")] string authHeader, [FromBody] string refreshToken)
    {
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return BadRequest("Missing or invalid Authorization header");

        var token = authHeader.Substring("Bearer ".Length);

        var principal = _jwtTokenGenerator.GetPrincipalFromExpiredToken(token);

        if (principal == null)
            return BadRequest("Invalid refresh token");

        var id = principal.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

        if (id == null) throw new Exception("Invalid token claims");

        var user = await _userService.GetAsync(id);

        if (user == null ||
            user.RefreshToken != refreshToken ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return Unauthorized("Invalid refresh token");
        }

        var newAccessToken = _jwtTokenGenerator.Generate(user);
        var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _userService.UpdateAsync(user);

        return Ok(new
        {
            token = newAccessToken,
            refreshToken = newRefreshToken,
            TokenExpiryTime = DateTime.UtcNow.AddMinutes(60),
            RefreshTokenExpiryTime = user.RefreshTokenExpiryTime
        });
}
}
