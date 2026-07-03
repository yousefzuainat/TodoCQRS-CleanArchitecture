using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.CreateTodo
{
    public sealed record CreateTodoCommand(string Title) : IRequest<Guid>
    {

    }
}
