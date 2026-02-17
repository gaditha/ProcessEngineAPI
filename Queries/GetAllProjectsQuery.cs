using MediatR;
using TestGadith.Models;

namespace TestGadith.Queries
{
    public record GetAllProjectsQuery : IRequest<List<Project>>;
}
