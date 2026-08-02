using FluentValidation;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Validators
{
    public class ImportToDoRequestValidator : AbstractValidator<ImportToDoRequest>
    {
        public ImportToDoRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("O título é obrigatório.")
                .MaximumLength(100)
                .WithMessage("O título deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.Description))
                .WithMessage("A descrição deve ter no máximo 500 caracteres.");

            RuleFor(x => x.DueDate)
                .Must(date => date.Date > DateTime.Today)
                .WithMessage("A data de vencimento deve ser pelo menos um dia maior que a data atual");

            RuleFor(x => x.Priority)
                .IsInEnum()
                .WithMessage("Prioridade inválida. Prioridades permitidas [0, 1, 2]");
        }
    }
}
