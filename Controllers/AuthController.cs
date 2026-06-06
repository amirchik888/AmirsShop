using Microsoft.AspNetCore.Mvc;
using AmirsShop.Data;
using AmirsShop.Models;
using AmirsShop.Services;

namespace AmirsShop.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    private readonly JwtService _jwt;

    public AuthController(AppDbContext db)
    {
        _db = db;

        _jwt = new JwtService();
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public IActionResult Register(User user)
    {
        // Намеренно нет проверки сложности пароля
        // Намеренно нет проверки существующего username
        user.PasswordHash =
    BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
        _db.Users.Add(user);

        _db.SaveChanges();

        return Ok(new
        {
            message = "User created",
            user
        });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public IActionResult Login(User request)
    {
    var user = _db.Users.FirstOrDefault(
    x => x.Username == request.Username);

    if (user == null)
    return Unauthorized();

if (!BCrypt.Net.BCrypt.Verify(
        request.PasswordHash,
        user.PasswordHash))
{
    return Unauthorized();
}
        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid credentials"
            });
        }

        var token = _jwt.Generate(user);

        return Ok(new
        {
            token,
            userId = user.Id,
            role = user.Role
        });
    }
}