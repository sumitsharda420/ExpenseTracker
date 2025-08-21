using ExpenseTracker.Api.Contracts;
using ExpenseTracker.Core.Abstractions;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Persistence;
using ExpenseTracker.Infrastructure.Services;
using ExpenseTrackerAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;
    private readonly ExpenseTrackerDbContext _ctx;

    public AuthController(JwtService jwtService, ExpenseTrackerDbContext ctx)
    {
        _jwtService = jwtService;
        _ctx = ctx;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await _ctx.Users.AnyAsync(x => x.Email == req.Email))
            return BadRequest("Email already exists.");

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = AuthService.HashPassword(req.Password)
        };

        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();

        return Ok(new { user.Id, user.Name, user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(x => x.Email == request.Email);
        if (user == null || !AuthService.Verify(request.Password, user.PasswordHash))
            return Unauthorized();

        var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email);
        return Ok(new { Token = token });
    }
}
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}