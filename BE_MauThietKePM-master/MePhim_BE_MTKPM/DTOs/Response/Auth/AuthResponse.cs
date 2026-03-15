namespace MePhim_BE_MTKPM.DTOs.Response.Auth;

public class UserAuthInfo
{
    public string Id { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public List<string> ListFavorite { get; set; } = new();
}

public class AuthResponse
{
    public UserAuthInfo User { get; set; } = new();
    public string AccessToken { get; set; } = string.Empty;
}
