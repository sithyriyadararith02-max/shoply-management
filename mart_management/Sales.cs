using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace mart_management
{
    [BsonIgnoreExtraElements]
    public class SaleItem
    {
        [BsonElement("productId")] public string productId { get; set; }
        [BsonElement("quantity")] public int quantity { get; set; }
        [BsonElement("price")] public double price { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class Sales
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("saleId")] public string saleId { get; set; }
        [BsonElement("saleDate")] public string saleDate { get; set; }
        [BsonElement("customerId")] public string customerId { get; set; }
        [BsonElement("employeeId")] public string employeeId { get; set; }
        [BsonElement("items")] public List<SaleItem> items { get; set; } = new List<SaleItem>();
        [BsonElement("totalAmount")] public double totalAmount { get; set; }
        [BsonElement("paymentMethod")] public string paymentMethod { get; set; }
        [BsonElement("discount")] public double discount { get; set; }
    }
}