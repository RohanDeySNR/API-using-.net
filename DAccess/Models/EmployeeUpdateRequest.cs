using System.ComponentModel.DataAnnotations;

namespace DAccess.Models;

public class EmployeeUpdateRequest
{
    [Required(ErrorMessage = "Employee name is required.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Department is required.")]
    [Range(1, 1000, ErrorMessage = "Please select a valid department.")]
    public int DepartmentId { get; set; }
}