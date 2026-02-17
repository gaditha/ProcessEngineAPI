using MediatR;
using TestGadith.Models;

namespace TestGadith.Queries
{
    public record GetProjectByIdQuery(string Id) : IRequest<Project?>;
}
