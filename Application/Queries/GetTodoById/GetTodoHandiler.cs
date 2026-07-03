using Application.Common.Interfaces;
using Domain.Todos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.GetTodoById
{
    internal class GetTodoHandilerById(IAppDbcontext dbcontext) : IRequestHandler<GetTodoQuerieById, Todo?>
    {
        public async Task<Todo?> Handle(GetTodoQuerieById request, CancellationToken cancellationToken)
        {
            return await dbcontext.todos.FindAsync([request.id], cancellationToken);
        }
    }
}
