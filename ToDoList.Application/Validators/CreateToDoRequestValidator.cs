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

            RuleFor(x => x.DueDate)
                .Must(date => date.Date > DateTime.Today)
                .WithMessage("A data de vencimento deve ser pelo menos um dia maior que a data atual");
        }
    }
}
