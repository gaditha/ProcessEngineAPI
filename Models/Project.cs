using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TestGadith.Models
{
    /// <summary>
    /// מייצג פרויקט במערכת ניהול התהליכים
    /// </summary>
    public class Project
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("processName")]
        public string ProcessName { get; set; } = string.Empty;

        [BsonElement("processDescription")]
        public string ProcessDescription { get; set; } = string.Empty;

        [BsonElement("stages")]
        public List<string> Stages { get; set; } = new List<string>();

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}