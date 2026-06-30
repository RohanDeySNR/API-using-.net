namespace DAccess.Models;

public class ApiResponse<T>
{
    public T? Data { get; set; }
    public string Message { get; set; } = "";
    public bool Success { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "") => new()
    {
        Data = data,
        Message = message,
        Success = true
    };

    public static ApiResponse<T> Fail(string message) => new()
    {
        Data = default,
        Message = message,
        Success = false
    };
}