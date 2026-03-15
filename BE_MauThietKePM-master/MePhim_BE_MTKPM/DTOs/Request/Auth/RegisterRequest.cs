namespace MePhim_BE_MTKPM.DTOs.Request.Auth;

public class RegisterRequest
{
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
