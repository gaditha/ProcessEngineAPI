using MediatR;
using TestGadith.Models;

namespace TestGadith.Commands
{
    public record CreateProjectCommand(
        string ProcessName,
        string ProcessDescription,
        List<string> Stages
    ) : IRequest<Project>;
}
