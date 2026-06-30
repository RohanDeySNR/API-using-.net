using DAccess.Data;
using DAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Service;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _db;

    public DepartmentService(AppDbContext db)
    {
        _db = db;
    }

    private static DepartmentDto ToDto(Department d) => new()
    {
        DepartmentId = d.Id,
        DepartmentName = d.Name
    };

    public async Task<List<DepartmentDto>> GetAll()
    {
        var departments = await _db.Departments.ToListAsync();
        return departments.Select(ToDto).ToList();
    }

    public async Task<DepartmentWithEmployeesDto?> GetById(int id, int callerEmployeeId, string callerRoleName)
    {
        var department = await _db.Departments
                                  .Include(d => d.Employees)
                                  .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null) return null;

        if (callerRoleName == "Admin")
        {
            // Admin sees full department with ALL employees
            return new DepartmentWithEmployeesDto
            {
                DepartmentId = department.Id,
                DepartmentName = department.Name,
                Employees = department.Employees
                                           .Where(e => e.IsActive == true)
                                           .Select(e => new EmployeeInDepartmentDto
                                           {
                                               EmployeeId = e.Id,
                                               EmployeeName = e.Name,
                                               Email = e.Email
                                           }).ToList()
            };
        }
        else if (callerRoleName == "TL")
        {
            // TL can only see their own department
            var tlEmployee = await _db.Employees.FindAsync(callerEmployeeId);
            if (tlEmployee == null || tlEmployee.DepartmentId != id)
                throw new UnauthorizedAccessException("You can only view your own department.");

            // TL sees only their direct reports in the department
            return new DepartmentWithEmployeesDto
            {
                DepartmentId = department.Id,
                DepartmentName = department.Name,
                Employees = department.Employees
                                           .Where(e => e.IsActive == true && e.ParentId == callerEmployeeId)
                                           .Select(e => new EmployeeInDepartmentDto
                                           {
                                               EmployeeId = e.Id,
                                               EmployeeName = e.Name,
                                               Email = e.Email
                                           }).ToList()
            };
        }
        else
        {
            // Employee cannot view department details
            throw new UnauthorizedAccessException("You do not have permission to view department details.");
        }
    }

    public async Task<DepartmentDto> Create(DepartmentRequest request)
    {
        var department = new Department
        {
            Name = request.Name
        };

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();
        return ToDto(department);
    }

    public async Task<DepartmentDto?> Update(int id, DepartmentRequest request)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null) return null;
        department.Name = request.Name;
        await _db.SaveChangesAsync();
        return ToDto(department);
    }

    public async Task<bool> Delete(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null) return false;

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        return true;
    }
}