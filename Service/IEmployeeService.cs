using DAccess.Models;

namespace Service;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAll(int callerEmployeeId, string callerRoleName, int? callerParentId);
    Task<EmployeeDto?> GetById(int id, int callerEmployeeId, string callerRoleName);
    Task<EmployeeDto> Create(EmployeeCreateRequest request, int callerEmployeeId, string callerRoleName);
    Task<EmployeeDto?> Update(int id, EmployeeUpdateRequest request, int callerEmployeeId, string callerRoleName);
    Task<bool> Delete(int id, int callerEmployeeId, string callerRoleName);
}