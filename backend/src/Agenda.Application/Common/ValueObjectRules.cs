using Agenda.Domain.Abstractions;
using FluentValidation;
using FluentValidation.Results;

namespace Agenda.Application.Common;

internal static class ValueObjectRules
{
    public static IRuleBuilderOptionsConditions<T, string> MustBeValid<T, TValueObject>(
        this IRuleBuilder<T, string> ruleBuilder,
        Func<string?, Result<TValueObject>> factory) =>
        ruleBuilder.Custom((value, context) =>
        {
            var result = factory(value);

            if (result.IsFailure)
            {
                context.AddFailure(new ValidationFailure(context.PropertyPath, result.Error.Message)
                {
                    ErrorCode = result.Error.Code
                });
            }
        });
}
