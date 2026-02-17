using MongoDB.Driver;
using TestGadith.Models;

namespace TestGadith.Database
{
    public interface IMongoDbContext
    {
        IMongoCollection<Project> Projects { get; }
    }
}
