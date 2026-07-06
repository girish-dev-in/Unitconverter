using UnitConverter.Domain.Enums;

namespace UnitConverter.Application.Exceptions;

/// <summary>
/// Exception thrown when an attempt is made to convert between incompatible unit categories.
/// </summary>
public class IncompatibleUnitsException : Exception
{
    public IncompatibleUnitsException(string fromUnitCode, UnitCategory fromCategory, string toUnitCode, UnitCategory toCategory)
        : base($"Cannot convert between units of different categories: '{fromUnitCode}' ({fromCategory}) and '{toUnitCode}' ({toCategory}).")
    {
        FromUnitCode = fromUnitCode;
        FromCategory = fromCategory;
        ToUnitCode = toUnitCode;
        ToCategory = toCategory;
    }

    public string FromUnitCode { get; }
    public UnitCategory FromCategory { get; }
    public string ToUnitCode { get; }
    public UnitCategory ToCategory { get; }
}
