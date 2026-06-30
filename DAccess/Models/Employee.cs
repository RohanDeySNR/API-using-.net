using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DAccess.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Employee name is required.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Department is required.")]
    [Range(1, 999999, ErrorMessage = "Please select a valid department.")]
    public int DepartmentId { get; set; }

    public bool IsActive { get; set; }

    public string PasswordHash { get; set; } = null!;
    public string PasswordSalt { get; set; } = null!;

    [Range(1, 999999, ErrorMessage = "Please select a valid role.")]
    public int RoleId { get; set; }

    public int? ParentId { get; set; }

    [JsonIgnore]
    public virtual ICollection<Employee> InverseParent { get; set; } = new List<Employee>();

    [JsonIgnore]
    public virtual Employee? Parent { get; set; }

    [JsonIgnore]
    public virtual Role? Role { get; set; }

    [JsonIgnore]
    public virtual Department? Department { get; set; }
}