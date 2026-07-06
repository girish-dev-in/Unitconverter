namespace UnitConverter.Domain.Models;

/// <summary>
/// Represents the result of a unit conversion operation.
/// </summary>
public class ConversionResult
{
    /// <summary>
    /// The source unit code.
    /// </summary>
    public required string FromUnit { get; init; }

    /// <summary>
    /// The target unit code.
    /// </summary>
    public required string ToUnit { get; init; }

    /// <summary>
    /// The input value in the source unit.
    /// </summary>
    public required decimal InputValue { get; init; }

    /// <summary>
    /// The converted value in the target unit.
    /// </summary>
    public required decimal ConvertedValue { get; init; }
}
