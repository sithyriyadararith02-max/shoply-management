using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mart_management
{
    [BsonIgnoreExtraElements]
    public class Supplies
    {
        [BsonId]

        private ObjectId Id { get; set; }

        [BsonElement("supplierId")] public string supplierId { get; set; }
        [BsonElement("supplierName")] public string supplierName { get; set; }
        [BsonElement("contactPerson")] public string contactPerson { get; set; }
        [BsonElement("phone")] public string phone { get; set; }
        [BsonElement("email")] public string email { get; set; }
        [BsonElement("productCategory")] public string productCategory { get; set; }
        [BsonElement("deliveryTime")] public string deliveryTime { get; set; }
        [BsonElement("status")] public string status { get; set; }
    }
}
