using FluentValidation;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Validators
{
    public class FilterToDoRequestValidator : AbstractValidator<FilterToDoRequest>
    {
        private const int MaxPageSize = 100;

        public FilterToDoRequestValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("O número da página deve ser maior que zero.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                .WithMessage("O tamanho da página deve ser maior que zero.")
                .LessThanOrEqualTo(MaxPageSize)
                .WithMessage($"O tamanho máximo da página é {MaxPageSize}.");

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
