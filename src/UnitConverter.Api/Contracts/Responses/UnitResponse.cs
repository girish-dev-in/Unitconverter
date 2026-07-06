namespace UnitConverter.Api.Contracts.Responses;

/// <summary>
/// Response model for a unit.
/// </summary>
public class UnitResponse
{
    /// <summary>
    /// The unit code.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// The human-readable display name for the unit.
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// The category the unit belongs to.
    /// </summary>
    public required string Category { get; init; }
}
