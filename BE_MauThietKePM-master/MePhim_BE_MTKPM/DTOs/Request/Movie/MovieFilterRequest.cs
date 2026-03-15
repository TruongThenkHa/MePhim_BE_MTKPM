namespace MePhim_BE_MTKPM.DTOs.Request.Movie;

public class MovieFilterRequest
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 24;
    public string? Q { get; set; }           // keyword search
    public string? Category { get; set; }    // category slug
    public string? Country { get; set; }     // country slug
    public int? Year { get; set; }
    public string Sort { get; set; } = "modified.time";
    public string Order { get; set; } = "desc"; // "asc" | "desc"
}

public class CategoryFilterRequest
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 24;
    public string SortField { get; set; } = "modified.time";
    public string SortType { get; set; } = "desc";
}
