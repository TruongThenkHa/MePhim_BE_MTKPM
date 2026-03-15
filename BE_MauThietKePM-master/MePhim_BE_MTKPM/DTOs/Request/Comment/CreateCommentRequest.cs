namespace MePhim_BE_MTKPM.DTOs.Request.Comment;

public class CreateCommentRequest
{
    public string MovieSlug { get; set; } = string.Empty;
    public string EpisodeSlug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
