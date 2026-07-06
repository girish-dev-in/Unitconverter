namespace UnitConverter.Api.Contracts.Requests;

/// <summary>
/// Request model for converting a value from one unit to another.
/// </summary>
public class ConvertRequest
{
    /// <summary>
    /// The source unit code.
    /// </summary>
    public string FromUnit { get; set; } = string.Empty;

    /// <summary>
    /// The target unit code.
    /// </summary>
    public string ToUnit { get; set; } = string.Empty;

    /// <summary>
    /// The value to convert.
    /// </summary>
    public decimal Value { get; set; }
}
