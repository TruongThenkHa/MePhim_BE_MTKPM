namespace MePhim_BE_MTKPM.DTOs.Response.Comment;

public class CommentResponse
{
    public string Id { get; set; } = string.Empty;
    public string MovieSlug { get; set; } = string.Empty;
    public string EpisodeSlug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? User { get; set; }
    public string? Avatar { get; set; }
    public bool IsVip { get; set; }
    public DateTime CreatedAt { get; set; }
}
