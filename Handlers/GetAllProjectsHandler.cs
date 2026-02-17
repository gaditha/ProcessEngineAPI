using MediatR;
using MongoDB.Driver;
using TestGadith.Database;
using TestGadith.Models;
using TestGadith.Queries;

namespace TestGadith.Handlers
{
    public class GetAllProjectsHandler : IRequestHandler<GetAllProjectsQuery, List<Project>>
    {
        private readonly IMongoDbContext _context;

        public GetAllProjectsHandler(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Projects.Find(_ => true).ToListAsync(cancellationToken);
        }
    }
}
