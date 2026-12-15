using FluentValidation;

namespace Agenda.Application.Contacts.Search;

internal sealed class SearchContactsQueryValidator : AbstractValidator<SearchContactsQuery>
{
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 100;

    public SearchContactsQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("A página deve ser maior ou igual a 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, MaxPageSize)
            .WithMessage($"O tamanho da página deve estar entre 1 e {MaxPageSize}.");

        RuleFor(query => query.Search)
            .MaximumLength(MaxSearchLength)
            .WithMessage($"A busca deve ter no máximo {MaxSearchLength} caracteres.");

        RuleFor(query => query.SortBy).IsInEnum().WithMessage("Campo de ordenação inválido.");
        RuleFor(query => query.SortDirection).IsInEnum().WithMessage("Direção de ordenação inválida.");
    }
}
