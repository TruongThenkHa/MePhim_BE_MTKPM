namespace MePhim_BE_MTKPM.DTOs.Response.Movie;

public class MovieItemResponse
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int Year { get; set; }
    public string? ThumbUrl { get; set; }
    public string? PosterUrl { get; set; }
    public string? Quality { get; set; }
    public DateTime? ModifiedTime { get; set; }
}

public class MovieDetailResponse
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? OriginName { get; set; }
    public string? Slug { get; set; }
    public int Year { get; set; }
    public string? ThumbUrl { get; set; }
    public string? PosterUrl { get; set; }
    public string? Quality { get; set; }
    public string? Lang { get; set; }
    public string? Type { get; set; }
    public long View { get; set; }
    public List<string> Actor { get; set; } = new();
    public List<CategoryItemResponse> Category { get; set; } = new();
    public List<CategoryItemResponse> Country { get; set; } = new();
    public double? VoteAverage { get; set; }
    public DateTime? ModifiedTime { get; set; }
}

public class CategoryItemResponse
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Slug { get; set; }
}

public class PagedMovieResponse
{
    public List<MovieItemResponse> Movies { get; set; } = new();
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int Limit { get; set; }
}
