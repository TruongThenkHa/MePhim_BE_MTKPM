using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MePhim_BE_MTKPM.Models;

[BsonIgnoreExtraElements]
public class Comment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("movieSlug")]
    public required string MovieSlug { get; set; }

    [BsonElement("episodeSlug")]
    public required string EpisodeSlug { get; set; }

    [BsonElement("content")]
    public required string Content { get; set; }

    [BsonElement("user")]
    public string? User { get; set; }

    [BsonElement("avatar")]
    public string? Avatar { get; set; }

    [BsonElement("userId")]
    public string? UserId { get; set; }

    [BsonElement("isVip")]
    public bool IsVip { get; set; } = false;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}