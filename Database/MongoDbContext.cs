using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TestGadith.Models;

namespace TestGadith.Database
{
    public class MongoDbContext : IMongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<Project> Projects =>
            _database.GetCollection<Project>(nameof(Projects));
    }
}
