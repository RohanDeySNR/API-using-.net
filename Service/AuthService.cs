using DAccess.Data;
using DAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Service;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        // Find employee by email
        var employee = await _db.Employees
                                .Include(e => e.Role)
                                .FirstOrDefaultAsync(e => e.Email == request.Email
                                                       && e.IsActive == true);
        if (employee == null) return null;

        // Verify password
        var isValid = PasswordHelper.VerifyPassword(request.Password,
                                                     employee.PasswordHash,
                                                     employee.PasswordSalt);
        if (!isValid) return null;

        // Generate JWT token
        var token = GenerateToken(employee);

        return new LoginResponse
        {
            Token = token,
            EmployeeName = employee.Name,
            RoleName = employee.Role?.Name ?? "",
            EmployeeId = employee.Id
        };
    }

    private string GenerateToken(Employee employee)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]!;
        var issuer = jwtSettings["Issuer"]!;
        var audience = jwtSettings["Audience"]!;
        var expiry = int.Parse(jwtSettings["ExpiryInMinutes"]!);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Claims — data stored inside the token
        var claims = new[]
        {
            new Claim("EmployeeId", employee.Id.ToString()),
            new Claim("RoleId", employee.RoleId.ToString()),
            new Claim("RoleName", employee.Role?.Name ?? ""),
            new Claim("ParentId", employee.ParentId?.ToString() ?? ""),
            new Claim(ClaimTypes.Email, employee.Email)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}