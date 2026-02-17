using MediatR;
using MongoDB.Driver;
using TestGadith.Commands;
using TestGadith.Database;
using TestGadith.Models;

namespace TestGadith.Handlers
{
    public class UpdateProjectHandler : IRequestHandler<UpdateProjectCommand, Project?>
    {
        private readonly IMongoDbContext _context;

        public UpdateProjectHandler(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<Project?> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
        {
            var filter = Builders<Project>.Filter.Eq(p => p.Id, request.Id);
            var update = Builders<Project>.Update
                .Set(p => p.ProcessName, request.ProcessName)
                .Set(p => p.ProcessDescription, request.ProcessDescription)
                .Set(p => p.Stages, request.Stages)
                .Set(p => p.UpdatedAt, DateTime.UtcNow);

            var options = new FindOneAndUpdateOptions<Project>
            {
                ReturnDocument = ReturnDocument.After
            };

            return await _context.Projects.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        }
    }
}
