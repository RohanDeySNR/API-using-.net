namespace DAccess.Models;

public class EmployeeDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string Email { get; set; } = "";
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public int? ParentId { get; set; }
    public bool IsActive { get; set; }
}