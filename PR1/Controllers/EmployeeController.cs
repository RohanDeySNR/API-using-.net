using DAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace PR1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    // ── read claims 
    private (int employeeId, string roleName, int? parentId) GetCallerInfo()
    {
        var employeeIdClaim = User.FindFirst("EmployeeId")?.Value;
        var roleName = User.FindFirst("RoleName")?.Value ?? "";
        var parentIdClaim = User.FindFirst("ParentId")?.Value;

        var callerEmployeeId = int.Parse(employeeIdClaim ?? "0");
        int? callerParentId = string.IsNullOrEmpty(parentIdClaim)
                               ? null : int.Parse(parentIdClaim);

        return (callerEmployeeId, roleName, callerParentId);
    }

    // ── GET ALL 
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var (employeeId, roleName, parentId) = GetCallerInfo();
            var data = await _service.GetAll(employeeId, roleName, parentId);
            return Ok(ApiResponse<List<EmployeeDto>>.Ok(data));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }

    // ── GET BY ID 
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var (employeeId, roleName, _) = GetCallerInfo();
            var data = await _service.GetById(id, employeeId, roleName);
            if (data == null)
                return NotFound(ApiResponse<object>.Fail("Employee not found."));
            return Ok(ApiResponse<EmployeeDto>.Ok(data));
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

    // ── CREATE 
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] EmployeeCreateRequest request)
    {
        try
        {
            var (employeeId, roleName, _) = GetCallerInfo();

            if (roleName == "Employee")
                return StatusCode(403, ApiResponse<object>.Fail("You do not have permission to create employees."));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill up the mandatory fields."));

            var data = await _service.Create(request, employeeId, roleName);
            return Ok(ApiResponse<EmployeeDto>.Ok(data, "Information saved successfully."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<object>.Fail(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }


    // ── UPDATE ────────────────────────────────────────────
    [HttpPost("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateRequest request)
    {
        try
        {
            var (employeeId, roleName, _) = GetCallerInfo();

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill up the mandatory fields."));

            var data = await _service.Update(id, request, employeeId, roleName);
            if (data == null)
                return NotFound(ApiResponse<object>.Fail("Employee not found."));
            return Ok(ApiResponse<EmployeeDto>.Ok(data, "Information updated successfully."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<object>.Fail(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
        }
    }



    // ── DELETE ────────────────────────────────────────────
    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var (employeeId, roleName, _) = GetCallerInfo();
            var success = await _service.Delete(id, employeeId, roleName);
            if (!success)
                return NotFound(ApiResponse<object>.Fail("Employee not found."));
            return Ok(ApiResponse<object>.Ok(new { }, "Information deleted successfully."));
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
}