using System.Collections.Generic; // eded for List<>
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AiClientManager.Models
{
    public class Client
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Company { get; set; } = "";
        public string Notes { get; set; } = "";

        public string Priority { get; set; } = "Medium";
        public string Summary { get; set; } = "";
        public List<string> Keywords { get; set; } = new();
    }
}
