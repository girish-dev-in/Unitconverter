namespace UnitConverter.Api.Contracts.Responses;

/// <summary>
/// Response model for a successful unit conversion.
/// </summary>
public class ConvertResponse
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
