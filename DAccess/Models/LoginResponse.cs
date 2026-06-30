namespace DAccess.Models;

public class LoginResponse
{
    public string Token { get; set; } = "";
    public string EmployeeName { get; set; } = "";
    public string RoleName { get; set; } = "";
    public int EmployeeId { get; set; }
}