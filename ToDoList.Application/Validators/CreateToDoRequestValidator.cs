using FluentValidation;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Validators
{
    public class CreateToDoRequestValidator : AbstractValidator<CreateToDoRequest>
    {
        public CreateToDoRequestValidator()
        {
            RuleFor(x => x.Priority)
                .IsInEnum()
                .WithMessage("Prioridade inválida. Prioridades permitidas [0, 1, 2]");
        }
    }
}
