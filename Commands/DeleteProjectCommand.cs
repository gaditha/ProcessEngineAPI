using MediatR;

namespace TestGadith.Commands
{
    public record DeleteProjectCommand(string Id) : IRequest<bool>;
}
