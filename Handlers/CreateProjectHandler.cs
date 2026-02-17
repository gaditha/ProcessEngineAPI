using MediatR;
using TestGadith.Commands;
using TestGadith.Database;
using TestGadith.Models;

namespace TestGadith.Handlers
{
    public class CreateProjectHandler : IRequestHandler<CreateProjectCommand, Project>
    {
        private readonly IMongoDbContext _context;

        public CreateProjectHandler(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<Project> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
        {
            var project = new Project
            {
                ProcessName = request.ProcessName,
                ProcessDescription = request.ProcessDescription,
                Stages = request.Stages,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Projects.InsertOneAsync(project, cancellationToken: cancellationToken);
            return project;
        }
    }
}
