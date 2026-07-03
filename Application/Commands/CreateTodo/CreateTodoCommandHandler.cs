using Application.Common.Interfaces;
using Domain.Todos;
using MediatR;


namespace Application.Commands.CreateTodo
{
    public sealed class CreateTodoCommandHandler(IAppDbcontext dbcontext) : IRequestHandler<CreateTodoCommand , Guid>
    {
        public async Task<Guid> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new Todo
            {
                id = Guid.NewGuid(),
                Title = request.Title,
            };

            dbcontext.todos.Add(todo);

            await dbcontext.SaveChangeAsync(cancellationToken);

            return todo.id;

        }
    }
}
