using DAccess.Data;
using DAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Service;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    private static EmployeeDto ToDto(Employee e) => new()
    {
        EmployeeId = e.Id,
        EmployeeName = e.Name,
        Email = e.Email,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name ?? "",
        RoleId = e.RoleId,
        RoleName = e.Role?.Name ?? "",
        ParentId = e.ParentId,
        IsActive = e.IsActive
    };

    // ── GET ALL ──────────────────────────────────────────────
    public async Task<List<EmployeeDto>> GetAll(int callerEmployeeId, string callerRoleName, int? callerParentId)
    {
        IQueryable<Employee> query = _db.Employees
                                        .Include(e => e.Department)
                                        .Include(e => e.Role)
                                        .Where(e => e.IsActive == true);

        if (callerRoleName == "Admin")
        {
            // Admin sees everyone
        }
        else if (callerRoleName == "TL")
        {
            query = query.Where(e => e.ParentId == callerEmployeeId);
        }
        else
        {
            query = query.Where(e => e.Id == callerEmployeeId);
        }

        var employees = await query.ToListAsync();
        return employees.Select(ToDto).ToList();
    }

    // ── GET BY ID ────────────────────────────────────────────
    public async Task<EmployeeDto?> GetById(int id, int callerEmployeeId, string callerRoleName)
    {
        var employee = await _db.Employees
                                .Include(e => e.Department)
                                .Include(e => e.Role)
                                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive == true);

        if (employee == null) return null;

        if (callerRoleName == "Admin")
        {
            return ToDto(employee);
        }
        else if (callerRoleName == "TL")
        {
            if (employee.ParentId != callerEmployeeId)
                throw new UnauthorizedAccessException("You can only view your direct reports.");
            return ToDto(employee);
        }
        else
        {
            if (employee.Id != callerEmployeeId)
                throw new UnauthorizedAccessException("You can only view your own profile.");
            return ToDto(employee);
        }
    }

    // ── CREATE ───────────────────────────────────────────────
    public async Task<EmployeeDto> Create(EmployeeCreateRequest request, int callerEmployeeId, string callerRoleName)
    {
        if (callerRoleName == "TL")
        {
            if (request.RoleId != 3)
                throw new UnauthorizedAccessException("TL can only create employees, not TL or Admin.");

            if (request.ParentId != callerEmployeeId)
                throw new UnauthorizedAccessException("TL can only create employees under themselves.");
        }

        var departmentExists = await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId);
        if (!departmentExists)
            throw new KeyNotFoundException($"Department with ID {request.DepartmentId} does not exist.");

        var roleExists = await _db.Roles.AnyAsync(r => r.Id == request.RoleId && r.IsActive == true);
        if (!roleExists)
            throw new KeyNotFoundException($"Role with ID {request.RoleId} does not exist.");

        var salt = PasswordHelper.GenerateSalt();
        var hash = PasswordHelper.HashPassword(request.Password, salt);

        var employee = new Employee
        {
            Name = request.Name,
            Email = request.Email,
            DepartmentId = request.DepartmentId,
            RoleId = request.RoleId,
            ParentId = request.ParentId,
            PasswordHash = hash,
            PasswordSalt = salt,
            IsActive = true
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        var created = await _db.Employees
                               .Include(e => e.Department)
                               .Include(e => e.Role)
                               .FirstAsync(e => e.Id == employee.Id);
        return ToDto(created);
    }

    // ── UPDATE 
    public async Task<EmployeeDto?> Update(int id, EmployeeUpdateRequest request, int callerEmployeeId, string callerRoleName)
    {
        var employee = await _db.Employees
                                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive == true);
        if (employee == null) return null;

        if (callerRoleName == "Admin")
        {
            var departmentExists = await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId);
            if (!departmentExists)
                throw new KeyNotFoundException($"Department with ID {request.DepartmentId} does not exist.");

            employee.Name = request.Name;
            employee.Email = request.Email;
            employee.DepartmentId = request.DepartmentId;
        }
        else if (callerRoleName == "TL")
        {
            if (employee.ParentId != callerEmployeeId)
                throw new UnauthorizedAccessException("You can only update your direct reports.");

            var departmentExists = await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId);
            if (!departmentExists)
                throw new KeyNotFoundException($"Department with ID {request.DepartmentId} does not exist.");

            employee.Name = request.Name;
            employee.Email = request.Email;
            employee.DepartmentId = request.DepartmentId;
        }
        else
        {
            // Employee — only allowed to update themselves, only Name and Email
            if (employee.Id != callerEmployeeId)
                throw new UnauthorizedAccessException("You can only update your own profile.");

            employee.Name = request.Name;
            employee.Email = request.Email;
            // request.DepartmentId is intentionally ignored here — even if sent, it's never applied
        }

        await _db.SaveChangesAsync();

        var result = await _db.Employees
                              .Include(e => e.Department)
                              .Include(e => e.Role)
                              .FirstAsync(e => e.Id == id);
        return ToDto(result);
    }

    // ── DELETE ───────────────────────────────────────────────
    public async Task<bool> Delete(int id, int callerEmployeeId, string callerRoleName)
    {
        var employee = await _db.Employees
                                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive == true);
        if (employee == null) return false;

        if (callerRoleName == "Admin")
        {
            // Admin can delete anyone
        }
        else if (callerRoleName == "TL")
        {
            if (employee.ParentId != callerEmployeeId)
                throw new UnauthorizedAccessException("You can only delete your direct reports.");
        }
        else
        {
            throw new UnauthorizedAccessException("You do not have permission to delete.");
        }

        employee.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }
}