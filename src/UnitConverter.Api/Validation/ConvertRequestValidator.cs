using FluentValidation;
using UnitConverter.Api.Contracts.Requests;

namespace UnitConverter.Api.Validation;

/// <summary>
/// Validator for ConvertRequest.
/// </summary>
public class ConvertRequestValidator : AbstractValidator<ConvertRequest>
{
    /// <summary>
    /// Initializes a new instance of the ConvertRequestValidator class.
    /// </summary>
    public ConvertRequestValidator()
    {
        RuleFor(x => x.FromUnit)
            .NotEmpty()
            .WithMessage("FromUnit is required.");

        RuleFor(x => x.ToUnit)
            .NotEmpty()
            .WithMessage("ToUnit is required.");

        RuleFor(x => x.Value)
            .GreaterThan(decimal.MinValue)
            .WithMessage("Value must be a valid decimal number.");
    }
}
