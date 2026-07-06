using UnitConverter.Domain.Enums;

namespace UnitConverter.Domain.Models;

/// <summary>
/// Represents the definition of a unit including its conversion factor and offset to/from a base unit.
/// Conversion formula (to base): baseValue = (value * ToBaseFactor) + ToBaseOffset
/// Conversion formula (from base): value = (baseValue - ToBaseOffset) / ToBaseFactor
/// </summary>
public class UnitDefinition
{
    /// <summary>
    /// The unit code (e.g., "m", "ft", "C", "F", "kg", "lb").
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// The human-readable display name for the unit (e.g., "Meter", "Fahrenheit").
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// The category this unit belongs to.
    /// </summary>
    public required UnitCategory Category { get; init; }

    /// <summary>
    /// The factor to multiply by when converting to the base unit.
    /// </summary>
    public required decimal ToBaseFactor { get; init; }

    /// <summary>
    /// The offset to add when converting to the base unit. Defaults to 0.
    /// </summary>
    public decimal ToBaseOffset { get; init; } = 0m;

    /// <summary>
    /// Converts a value from this unit to the base unit of its category.
    /// </summary>
    /// <param name="value">The value in this unit.</param>
    /// <returns>The equivalent value in the base unit.</returns>
    public decimal ToBase(decimal value)
    {
        return (value * ToBaseFactor) + ToBaseOffset;
    }

    /// <summary>
    /// Converts a base unit value to this unit.
    /// </summary>
    /// <param name="baseValue">The value in the base unit.</param>
    /// <returns>The equivalent value in this unit.</returns>
    public decimal FromBase(decimal baseValue)
    {
        return (baseValue - ToBaseOffset) / ToBaseFactor;
    }
}
