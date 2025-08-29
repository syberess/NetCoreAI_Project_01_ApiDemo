using Microsoft.Extensions.Options;
using MongoDB.Driver;
using NetCoreAI_Project_01_ApiDemo.Entities;

namespace NetCoreAI_Project_01_ApiDemo.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<Customer> _customers;

        public MongoDbService(IOptions<MongoSettings> mongoOptions)
        {
            var mongoClient = new MongoClient(mongoOptions.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoOptions.Value.Database);
            _customers = mongoDatabase.GetCollection<Customer>("Customers");
        }

        public async Task<List<Customer>> GetAsync() =>
            await _customers.Find(_ => true).ToListAsync();

        public async Task<Customer?> GetAsync(string id) =>
            await _customers.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Customer newCustomer) =>
            await _customers.InsertOneAsync(newCustomer);

        public async Task UpdateAsync(string id, Customer updatedCustomer) =>
            await _customers.ReplaceOneAsync(x => x.Id == id, updatedCustomer);

        public async Task RemoveAsync(string id) =>
            await _customers.DeleteOneAsync(x => x.Id == id);
    }

    public class MongoSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string Database { get; set; } = null!;
    }
}
