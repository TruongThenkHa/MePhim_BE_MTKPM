using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MePhim_BE_MTKPM.Models;

[BsonIgnoreExtraElements]
public class Movie
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public required string Name { get; set; }

    [BsonElement("origin_name")]
    public required string OriginName { get; set; }

    [BsonElement("slug")]
    public required string Slug { get; set; }

    [BsonElement("year")]
    public int Year { get; set; }

    [BsonElement("thumb_url")]
    public string? ThumbUrl { get; set; }

    [BsonElement("poster_url")]
    public string? PosterUrl { get; set; }

    [BsonElement("quality")]
    public string? Quality { get; set; }

    [BsonElement("modified")]
    public ModifiedInfo Modified { get; set; } = new();
}

