using MongoDB.Driver;

namespace mart_management
{
    public class MongoDBConnection
    {
        private IMongoDatabase database;

        public MongoDBConnection()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("Mart_management");
        }

        public IMongoCollection<Product> GetProducts()
        {
            return database.GetCollection<Product>("products");
        }

        public IMongoCollection<Employees> GetEmployees()
        {
            return database.GetCollection<Employees>("employees");
        }
        public IMongoCollection<Customer> GetCustomers()
            {
            return database.GetCollection<Customer>("customers");
            }
        public IMongoCollection<Inventory> GetInventory()
        {
            return database.GetCollection<Inventory>("inventory");
        }
        public IMongoCollection<Sales> GetSales()
        {
            return database.GetCollection<Sales>("sales");
        }
        public IMongoCollection<Supplies> GetSupplies()
        {
            return database.GetCollection<Supplies>("supplies");
        }

    }
}