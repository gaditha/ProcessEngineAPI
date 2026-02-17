using MediatR;
using MongoDB.Driver;
using TestGadith.Database;
using TestGadith.Models;
using TestGadith.Queries;

namespace TestGadith.Handlers
{
    public class GetProjectByIdHandler : IRequestHandler<GetProjectByIdQuery, Project?>
    {
        private readonly IMongoDbContext _context;

        public GetProjectByIdHandler(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<Project?> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
        {
            var filter = Builders<Project>.Filter.Eq(p => p.Id, request.Id);
            return await _context.Projects.Find(filter).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
