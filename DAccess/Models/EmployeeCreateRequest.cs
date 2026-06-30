using System.ComponentModel.DataAnnotations;

namespace DAccess.Models;

public class EmployeeCreateRequest
{
    [Required(ErrorMessage = "Employee name is required.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Department is required.")]
    [Range(1, 1000, ErrorMessage = "Please select a valid department.")]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Role is required.")]
    [Range(1, 10, ErrorMessage = "Please select a valid role.")]
    public int RoleId { get; set; }

    public int? ParentId { get; set; }
}