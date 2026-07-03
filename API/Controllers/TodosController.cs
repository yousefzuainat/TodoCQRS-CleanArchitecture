using API.Request;
using Application.Commands.CreateTodo;
using Application.Commands.DeleteTodo;
using Application.Commands.UpdateTdo;
using Application.Queries.GetTodo;
using Application.Queries.GetTodoById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController(IMediator mediator): ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
         
           var result = await mediator.Send(new GetTodoQuerie());
           return  Ok(result);
        }

        [HttpGet("{todo:guid}",Name = "GetTodoById")]
        public async Task<IActionResult> GetTodosById(Guid todo)
        {
            var result = await mediator.Send(new GetTodoQuerieById(todo));
            return result is not null ? Ok(result) : NotFound();
        }



        [HttpPost]
        public async Task<IActionResult> post(CreateTodRequest request )
        {
            var command = new CreateTodoCommand(request.Title);
            var result = await mediator.Send(command);
            return CreatedAtRoute("GetTodoById", new { todo = result }, result);

        }



        [HttpPut("{todo:guid}")]
        public async Task<IActionResult> Put(Guid todo, UpdateTodRequest request)
        {
            var command = new UpdateTodoCommand(todo, request.Title, request.IsCompleted );
            await mediator.Send(command);
            return NoContent();
        }


        [HttpDelete("{todo:guid}")]
        public async Task<IActionResult> Delete(Guid todo   )
        {
            var command = new DeleteTodoCommand(todo);
            await mediator.Send(command);
            return NoContent();
        }

    }
}
