using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace mart_management
{

    [BsonIgnoreExtraElements]
    public class Inventory
    {
        [BsonId]
        private ObjectId Id { get; set; }

        [BsonElement("inventoryId")] public string inventoryId { get; set; }
        [BsonElement("productId")] public string productId { get; set; }
        [BsonElement("warehouse")] public string warehouse { get; set; }
        [BsonElement("quantityInStock")] public int quantityInStock { get; set; }
        [BsonElement("reorderLevel")] public int reorderlevel { get; set; }
        [BsonElement("lastRestockDate")] public string lastRestockDate { get; set; }
        [BsonElement("condition")] public string condition { get; set; }

    }
}
