using DAccess.Models;

namespace Service;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAll();
    Task<DepartmentWithEmployeesDto?> GetById(int id, int callerEmployeeId, string callerRoleName);
    Task<DepartmentDto> Create(DepartmentRequest request);
    Task<DepartmentDto?> Update(int id, DepartmentRequest request);
    Task<bool> Delete(int id);
}