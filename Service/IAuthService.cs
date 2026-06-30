using DAccess.Models;

namespace Service;

public interface IAuthService
{
    Task<LoginResponse?> Login(LoginRequest request);
}