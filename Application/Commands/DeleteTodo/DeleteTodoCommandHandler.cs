using Application.Common.Interfaces;
using Application.Exceptions;
using Domain.Todos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.DeleteTodo
{
    internal class DeleteTodoCommandHandler(IAppDbcontext dbcontext) : IRequestHandler<DeleteTodoCommand>
    {
        public async Task Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
        {

            var todo = await dbcontext.todos.FindAsync([request.Id] , cancellationToken);


            if (todo == null)
            { 
            throw new NotFoundException(nameof(Todo), request.Id);
            }



             dbcontext.todos.Remove(todo);

            await dbcontext.SaveChangeAsync(cancellationToken);


        }

    }
}

