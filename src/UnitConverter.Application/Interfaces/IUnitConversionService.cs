using UnitConverter.Domain.Models;

namespace UnitConverter.Application.Interfaces;

/// <summary>
/// Service interface for performing unit conversions.
/// </summary>
public interface IUnitConversionService
{
    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <param name="fromUnitCode">The source unit code.</param>
    /// <param name="toUnitCode">The target unit code.</param>
    /// <param name="value">The value to convert.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="UnitNotFoundException">Thrown when a unit code is not found.</exception>
    /// <exception cref="IncompatibleUnitsException">Thrown when units are from different categories.</exception>
    ConversionResult Convert(string fromUnitCode, string toUnitCode, decimal value);
}
