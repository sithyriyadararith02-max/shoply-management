using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mart_management
{
    [BsonIgnoreExtraElements]
    public class Product 
    {
        [BsonId]

        private ObjectId Id { get; set; }
        [BsonElement("productId")] public string productId { get; set; }
        [BsonElement("productName")] public string productName { get; set; }
        [BsonElement("category")] public string category { get; set; }
        [BsonElement("brand")] public string brand { get; set; }
        [BsonElement("price")] public double price { get; set; }
        [BsonElement("stock")] public int stock { get; set; }
        [BsonElement("expiryDate")] public string expiryDate { get; set; }
        [BsonElement("status")] public string status { get; set; }


    }
}
