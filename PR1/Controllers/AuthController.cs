using Microsoft.AspNetCore.Mvc;
using DAccess.Models;
using Service;

namespace PR1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill up the mandatory fields."));

            var response = await _service.Login(request);
            if (response == null)
                return Unauthorized(ApiResponse<object>.Fail("Invalid email or password."));

            return Ok(ApiResponse<LoginResponse>.Ok(response, "Login successful."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }
    [HttpPost("generate-hash")]
    public IActionResult GenerateHash([FromBody] string password)
    {
        var salt = PasswordHelper.GenerateSalt();
        var hash = PasswordHelper.HashPassword(password, salt);
        return Ok(new { salt, hash });
    }
}