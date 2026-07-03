using Domain.Todos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Queries.GetTodoById
{
    public sealed record GetTodoQuerieById(Guid id) : IRequest<Todo?>
    {
    }
}
