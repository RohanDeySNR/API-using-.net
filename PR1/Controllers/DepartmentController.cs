using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DAccess.Models;
using Service;

namespace PR1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentController(IDepartmentService service)
    {
        _service = service;
    }

    private (int employeeId, string roleName) GetCallerInfo()
    {
        var employeeIdClaim = User.FindFirst("EmployeeId")?.Value;
        var roleName = User.FindFirst("RoleName")?.Value ?? "";
        var callerEmployeeId = int.Parse(employeeIdClaim ?? "0");
        return (callerEmployeeId, roleName);
    }

    // ── GET ALL — everyone can see department list ─────────
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var data = await _service.GetAll();
            return Ok(ApiResponse<List<DepartmentDto>>.Ok(data));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }

    // ── GET BY ID — Admin full view, TL own dept only, Employee forbidden ──
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var (employeeId, roleName) = GetCallerInfo();
            var data = await _service.GetById(id, employeeId, roleName);
            if (data == null)
                return NotFound(ApiResponse<object>.Fail("Department not found."));
            return Ok(ApiResponse<DepartmentWithEmployeesDto>.Ok(data));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }

    // ── CREATE — Admin only ────────────────────────────────
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] DepartmentRequest request)
    {
        try
        {
            var (_, roleName) = GetCallerInfo();

            if (roleName != "Admin")
                return StatusCode(403, ApiResponse<object>.Fail("Only Admin can create departments."));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill up the mandatory fields."));

            var data = await _service.Create(request);
            return Ok(ApiResponse<DepartmentDto>.Ok(data, "Information saved successfully."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }

    // ── UPDATE — Admin only ────────────────────────────────
    [HttpPost("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DepartmentRequest request)
    {
        try
        {
            var (_, roleName) = GetCallerInfo();

            if (roleName != "Admin")
                return StatusCode(403, ApiResponse<object>.Fail("Only Admin can update departments."));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill up the mandatory fields."));

            var data = await _service.Update(id, request);
            if (data == null)
                return NotFound(ApiResponse<object>.Fail("Department not found."));
            return Ok(ApiResponse<DepartmentDto>.Ok(data, "Information updated successfully."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }

    // ── DELETE — Admin only ────────────────────────────────
    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var (_, roleName) = GetCallerInfo();

            if (roleName != "Admin")
                return StatusCode(403, ApiResponse<object>.Fail("Only Admin can delete departments."));

            var success = await _service.Delete(id);
            if (!success)
                return NotFound(ApiResponse<object>.Fail("Department not found."));
            return Ok(ApiResponse<object>.Ok(new { }, "Information deleted successfully."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }
}