using Application.Common.Interfaces;
using Application.Exceptions;
using Domain.Todos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.UpdateTdo
{
    internal class UpdateTodoCommandHandler(IAppDbcontext dbcontext) : IRequestHandler<UpdateTodoCommand>
    {
        public async Task Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
        {

            var todo = await dbcontext.todos.FindAsync([request.Id] , cancellationToken);


            if (todo == null)
            { 
            throw new NotFoundException(nameof(Todo), request.Id);
            }


            todo.Title = request.Title;
            todo.IsCompluted = request.IsCompluted;


            await dbcontext.SaveChangeAsync(cancellationToken);


        }

    }
}