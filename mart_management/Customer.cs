using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace mart_management
{

    [BsonIgnoreExtraElements]
    public class Customer
    {
        [BsonId]
        private ObjectId Id { get; set; }

        [BsonElement("customerId")] public string customerId { get; set; }
        [BsonElement("name")] public string name { get; set; }
        [BsonElement("gender")] public string gender { get; set; }
        [BsonElement("phone")] public string phone { get; set; }
        [BsonElement("membershipType")] public string membershipType { get; set; }
        [BsonElement("points")] public int points { get; set; }
        [BsonElement("city")] public string city { get; set; }
        [BsonElement("lastVisit")] public string lastVisit { get; set; }
    }
}
