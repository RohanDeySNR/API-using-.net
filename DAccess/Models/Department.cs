using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DAccess.Models;

public partial class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Department name is required.")]
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}