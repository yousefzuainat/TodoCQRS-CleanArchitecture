using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.UpdateTdo
{
    public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
    {
        public UpdateTodoCommandValidator()
        {
          

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");


        }
    }
}
