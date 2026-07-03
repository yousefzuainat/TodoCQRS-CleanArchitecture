using Domain.Todos;
using MediatR;

namespace Application.Queries.GetTodo
{
    public sealed record GetTodoQuerie() : IRequest<List<Todo>>
    {
    }
}
