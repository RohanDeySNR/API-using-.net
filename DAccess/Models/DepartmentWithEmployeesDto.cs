namespace DAccess.Models;

public class DepartmentWithEmployeesDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public List<EmployeeInDepartmentDto> Employees { get; set; } = new List<EmployeeInDepartmentDto>();
}