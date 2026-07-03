using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.UpdateTdo
{
    public sealed record UpdateTodoCommand(Guid Id, string Title, bool IsCompluted) : IRequest;
   
}
