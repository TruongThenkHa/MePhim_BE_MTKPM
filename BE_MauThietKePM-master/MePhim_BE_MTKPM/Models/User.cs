using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MePhim_BE_MTKPM.Models;

[BsonIgnoreExtraElements]
public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("fullname")]
    public required string Fullname { get; set; }

    [BsonElement("email")]
    public required string Email { get; set; }

    [BsonElement("password")]
    public required string PasswordHash { get; set; }

    [BsonElement("role")]
    public string Role { get; set; } = "user";

    [BsonElement("avatar")]
    public string? Avatar { get; set; }

    [BsonElement("listFavorite")]
    public List<string> ListFavorite { get; set; } = new();

    [BsonElement("refreshToken")]
    public string? RefreshToken { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}