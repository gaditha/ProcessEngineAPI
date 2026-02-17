using MediatR;
using MongoDB.Driver;
using TestGadith.Commands;
using TestGadith.Database;
using TestGadith.Models;

namespace TestGadith.Handlers
{
    public class DeleteProjectHandler : IRequestHandler<DeleteProjectCommand, bool>
    {
        private readonly IMongoDbContext _context;

        public DeleteProjectHandler(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
        {
            var filter = Builders<Project>.Filter.Eq(p => p.Id, request.Id);
            var result = await _context.Projects.DeleteOneAsync(filter, cancellationToken);
            return result.DeletedCount > 0;
        }
    }
}
