using FluentValidation;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Validators
{
    public class UpdateToDoRequestValidator : AbstractValidator<UpdateToDoRequest>
    {
        public UpdateToDoRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Status inválido. Status permitidos [0, 1, 2]");

            RuleFor(x => x.Priority)
                .IsInEnum()
                .WithMessage("Prioridade inválida. Prioridades permitidas [0, 1, 2]");

            RuleFor(x => x.DueDate)
                .Must(date => date.Date > DateTime.Today)
                .WithMessage("A data de vencimento deve ser pelo menos um dia maior que a data atual");
        }
    }
}
