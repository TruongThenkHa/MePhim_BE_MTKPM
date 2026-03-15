using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MePhim_BE_MTKPM.Models;

[BsonIgnoreExtraElements]
public class MovieDetail
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("origin_name")]
    public string? OriginName { get; set; }

    [BsonElement("slug")]
    public string? Slug { get; set; }

    [BsonElement("year")]
    [BsonIgnoreIfDefault]
    public int Year { get; set; }

    [BsonElement("thumb_url")]
    public string? ThumbUrl { get; set; }

    [BsonElement("poster_url")]
    public string? PosterUrl { get; set; }

    [BsonElement("quality")]
    public string? Quality { get; set; }

    [BsonElement("lang")]
    public string? Lang { get; set; }

    [BsonElement("type")]
    public string? Type { get; set; }

    [BsonElement("view")]
    [BsonIgnoreIfDefault]
    public long View { get; set; }

    [BsonElement("actor")]
    public List<string> Actor { get; set; } = new();

    [BsonElement("category")]
    public List<CategoryItem> Category { get; set; } = new();

    [BsonElement("country")]
    public List<CategoryItem> Country { get; set; } = new();

    [BsonElement("tmdb")]
    [BsonIgnoreIfNull]
    public TmdbInfo? Tmdb { get; set; }

    [BsonElement("modified")]
    [BsonIgnoreIfNull]
    public ModifiedInfo? Modified { get; set; }
}

[BsonIgnoreExtraElements]
public class CategoryItem
{
    [BsonElement("id")]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("slug")]
    public string? Slug { get; set; }
}

[BsonIgnoreExtraElements]
public class TmdbInfo
{
    [BsonElement("vote_average")]
    [BsonIgnoreIfDefault]
    public double VoteAverage { get; set; }
}

