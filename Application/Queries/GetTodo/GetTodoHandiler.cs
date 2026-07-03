using Application.Common.Interfaces;
using Domain.Todos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.GetTodo
{
    internal class GetTodoHandiler(IAppDbcontext dbcontext) : IRequestHandler<GetTodoQuerie, List<Todo>>
    {
        public async Task<List<Todo>> Handle(GetTodoQuerie request, CancellationToken cancellationToken)
        {
            return await dbcontext.todos.ToListAsync(cancellationToken);
        }
    }
}
