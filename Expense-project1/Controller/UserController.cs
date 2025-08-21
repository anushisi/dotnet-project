using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MyApp.Application.DTOs;
using MyApp.Application.Services.Interfaces;
using Myapp.Infrastructure.Entities;
using Myapp.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace expensetrackerapi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly ExpenseTrackerDbContext _db;
    private readonly IUserService _userService;
    private readonly IConfiguration _config;
    private readonly ILogger<UserController> _logger;

    public UserController(
        ExpenseTrackerDbContext db,
        IUserService userService,
        IConfiguration config,
        ILogger<UserController> logger)
    {
        _db = db;
        _userService = userService;
        _config = config;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto request)
    {
        try
        {
            if (!IsValidEmail(request.Email))
                return BadRequest(new { message = "Invalid email format." });

            if (await _db.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "User with this email already exists." });

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User registered successfully!" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration failed");
            return Problem("An error occurred while registering the user.");
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel request)
    {
        try
        {
            var (accessToken, refreshToken) = await _userService.LoginAsync(request.Email, request.Password);

            if (accessToken == null || refreshToken == null)
            {
                _logger.LogWarning("Unauthorized login attempt for email: {Email}", request.Email);
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(new
            {
                message = "Login successful!",
                accessToken,
                refreshToken,
                status = 200
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed");
            return Problem("An error occurred during login.");
        }
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var token = await _userService.RefreshAccessTokenAsync(request.RefreshToken);
            if (token == null)
                return Unauthorized(new { message = "Invalid or expired refresh token." });

            return Ok(new { accessToken = token });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh failed");
            return Problem("An error occurred while refreshing the token.");
        }
    }

    [Authorize]
    [HttpPost("api/User/reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] MyApp.Application.DTOs.ResetPasswordRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.NewPassword) || string.IsNullOrWhiteSpace(request.ConfirmNewPassword))
                return BadRequest(new { message = "All fields are required." });

            if (request.NewPassword != request.ConfirmNewPassword)
                return BadRequest(new { message = "Passwords do not match." });

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { message = "User email not found in token." });

            var result = await _userService.ResetPasswordAsync(email, request.NewPassword);

            if (!result)
                return BadRequest(new { message = "Failed to reset password." });

            return Ok(new { message = "Password updated successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password reset failed");
            return StatusCode(500, new
            {
                message = "An error occurred while resetting the password.",
                error = ex.Message 
            });
        }

    }



    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _db.Users
            .Select(u => new { u.Id, u.Username, u.Email })
            .ToListAsync();

        if (!users.Any())
            return NotFound(new { message = "No users found." });

        return Ok(users);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _db.Users
            .Where(u => u.Id == id)
            .Select(u => new { u.Id, u.Username, u.Email })
            .FirstOrDefaultAsync();

        if (user == null)
            return NotFound(new { message = "User not found." });

        return Ok(user);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateModel request)
    {
        try
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            user.Username = request.Username;
            user.Email = request.Email;

            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User updated successfully!" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update failed");
            return Problem("An error occurred while updating the user.");
        }
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully!" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete failed");
            return Problem("An error occurred while deleting the user.");
        }
    }

    private static bool IsValidEmail(string email)
    {
        var emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return System.Text.RegularExpressions.Regex.IsMatch(email, emailRegex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }
}
