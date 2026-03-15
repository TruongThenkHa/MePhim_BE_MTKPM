using MongoDB.Bson.Serialization.Attributes;

public class ModifiedInfo
{
    [BsonElement("time")]
    public DateTime Time { get; set; }
}