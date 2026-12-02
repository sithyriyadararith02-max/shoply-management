using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mart_management
{
    [BsonIgnoreExtraElements]
    public class Employees
    {
        [BsonId]
        private ObjectId Id { get; set; }

        [BsonElement("employeeId")] public string employeeId { get; set; }
        [BsonElement("name")] public string name { get; set; }
        [BsonElement("role")] public string role { get; set; }
        [BsonElement("gender")] public string gender { get; set; }
        [BsonElement("phone")] public string phone { get; set; }
        [BsonElement("salary")] public int salary { get; set; }
        [BsonElement("shift")] public string shift { get; set; }
        [BsonElement("status")] public string status { get; set; }
    }
}