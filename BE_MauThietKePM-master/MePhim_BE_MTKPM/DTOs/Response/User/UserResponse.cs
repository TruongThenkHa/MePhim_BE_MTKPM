namespace MePhim_BE_MTKPM.DTOs.Response.User;

public class UserResponse
{
    public string Id { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public List<string> ListFavorite { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
