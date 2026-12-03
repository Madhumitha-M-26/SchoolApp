using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

[ApiController, Route("api/auth")]
public class AuthController : ControllerBase {
    private readonly IUserRepository _users; private readonly IConfiguration _cfg;
    public AuthController(IUserRepository users, IConfiguration cfg) { _users = users; _cfg = cfg; }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto d) {
        if (d == null || string.IsNullOrWhiteSpace(d.Name) || string.IsNullOrWhiteSpace(d.Email) || string.IsNullOrWhiteSpace(d.Password))
            return BadRequest("Name, email and password are required.");
        if (d.Designation != "Teacher" && d.Designation != "Student") return BadRequest("Designation must be Teacher or Student.");
        try {
            if (await _users.GetByEmailAsync(d.Email) != null) return Conflict("Email already registered.");
            await _users.CreateAsync(new User { Name = d.Name, Dob = d.Dob, Designation = d.Designation, Email = d.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(d.Password) });
            return Ok(new { message = "Registered" });
        } catch (SqlException) { return StatusCode(500, "Database error."); }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto d) {
        try {
            var u = d == null ? null : await _users.GetByEmailAsync(d.Email);
            if (u == null || !BCrypt.Net.BCrypt.Verify(d!.Password, u.PasswordHash)) return Unauthorized("Invalid email or password.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
            var token = new JwtSecurityToken(claims: new[] {
                    new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Name, u.Name), new Claim(ClaimTypes.Role, u.Designation) },
                expires: DateTime.UtcNow.AddHours(2), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), role = u.Designation, name = u.Name });
        } catch (SqlException) { return StatusCode(500, "Database error."); }
    }
}
