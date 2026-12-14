
using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly AppDbContext _context;

    public AuthController(
        AuthService authService,
        AppDbContext context)
    {
        _authService = authService;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);

        if (response == null)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        return Ok(response);
    }

    [HttpGet("printers")]
    [Authorize(Roles = "ProductionManager,Printer")]
    public async Task<IActionResult> GetPrinters()
    {
        var printers = await _context.Users
            .Where(user => user.Role == "Printer")
            .Select(user => new
            {
                id = user.Id,
                name = user.Name
            })
            .ToListAsync();

        return Ok(printers);
    }
}
