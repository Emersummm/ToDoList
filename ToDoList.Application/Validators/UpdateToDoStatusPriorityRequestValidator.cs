using FluentValidation;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Validators
{
    public class UpdateToDoStatusPriorityRequestValidator: AbstractValidator<UpdateToDoStatusRequest>
    {
        public UpdateToDoStatusPriorityRequestValidator()
        {
            RuleFor(x => x)
                .Must(x => x.Status.HasValue || x.Priority.HasValue)
                .WithMessage("Informe ao menos Status ou Priority.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Status inválido. Status permitidos [0, 1, 2]");

            RuleFor(x => x.Priority)
                .IsInEnum()
                .When(x => x.Priority.HasValue)
                .WithMessage("Prioridade inválida. Prioridades permitidas [0, 1, 2]");
        }
    }
}
