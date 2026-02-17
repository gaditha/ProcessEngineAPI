using MediatR;
using TestGadith.Models;

namespace TestGadith.Commands
{
    public record UpdateProjectCommand(
        string Id,
        string ProcessName,
        string ProcessDescription,
        List<string> Stages
    ) : IRequest<Project?>;
}
