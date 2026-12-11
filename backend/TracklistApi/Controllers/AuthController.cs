using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TracklistApi.Data;
using TracklistApi.DTOs;
using TracklistApi.Models;
using TracklistApi.Services;

namespace TracklistApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TrackListContext _db;
    private readonly TokenService _tokenService;
    private readonly IPasswordHasher<User> _hasher;

    public AuthController(TrackListContext db, TokenService tokenService, IPasswordHasher<User> hasher)
    {
        _db = db;
        _tokenService = tokenService;
        _hasher = hasher;
    }

    /// <summary>regisztrá egy felhasználót es visszaad egy login tokent</summary>
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();

        if (await _db.Users.AnyAsync(u => u.Username == username))
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Ez a felhasználónév már foglalt!");

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Ehhez az email címhez már tartozik fiók");

        var user = new User
        {
            Username = username,
            Email = email,
            Role = "user",
            CreatedAt = DateTime.Now,
            LastLoginAt = DateTime.Now,
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, BuildAuthResponse(user));
    }

    /// <summary>bejelentkeztet egy felhasználót, email vagy username</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var login = request.UsernameOrEmail.Trim();
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == login || u.Email == login);

        if (user == null)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Hibás felhasználónév vagy jelszó!");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Hibás felhasználónév vagy jelszó!");

        if (user.BannedUntil != null && user.BannedUntil > DateTime.Now)
            return Problem(statusCode: StatusCodes.Status403Forbidden,
                detail: $"A fiókod ki van tiltva eddig: {user.BannedUntil:yyyy.MM.dd HH:mm} >>>:(");

        user.LastLoginAt = DateTime.Now;
        await _db.SaveChangesAsync();

        return Ok(BuildAuthResponse(user));
    }

    /// <summary>visszaadja a bejelentkezett usert ha megkapja a tokenjét</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        if (!uint.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id))
            return Unauthorized();

        var user = await _db.Users.FindAsync(id);
        if (user == null)
            return Unauthorized();

        return Ok(ToUserDto(user));
    }

    private AuthResponse BuildAuthResponse(User user)
    {
        var (token, expiresAt) = _tokenService.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = ToUserDto(user),
        };
    }

    private static UserDto ToUserDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        Bio = user.Bio,
        ProfilePictureUrl = user.ProfilePictureUrl,
        Role = user.Role,
        CreatedAt = user.CreatedAt,
    };
}
