using UnitConverter.Application.Exceptions;
using UnitConverter.Application.Interfaces;
using UnitConverter.Domain.Models;

namespace UnitConverter.Application.Services;

/// <summary>
/// Service for performing unit conversions.
/// </summary>
public class UnitConversionService : IUnitConversionService
{
    private readonly IUnitRepository _unitRepository;

    public UnitConversionService(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository;
    }

    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <param name="fromUnitCode">The source unit code.</param>
    /// <param name="toUnitCode">The target unit code.</param>
    /// <param name="value">The value to convert.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="UnitNotFoundException">Thrown when a unit code is not found.</exception>
    /// <exception cref="IncompatibleUnitsException">Thrown when units are from different categories.</exception>
    public ConversionResult Convert(string fromUnitCode, string toUnitCode, decimal value)
    {
        var fromUnit = _unitRepository.GetByCode(fromUnitCode);
        if (fromUnit is null)
        {
            throw new UnitNotFoundException(fromUnitCode);
        }

        var toUnit = _unitRepository.GetByCode(toUnitCode);
        if (toUnit is null)
        {
            throw new UnitNotFoundException(toUnitCode);
        }

        if (fromUnit.Category != toUnit.Category)
        {
            throw new IncompatibleUnitsException(fromUnitCode, fromUnit.Category, toUnitCode, toUnit.Category);
        }

        // Convert to base unit, then from base unit to target unit
        var baseValue = fromUnit.ToBase(value);
        var convertedValue = toUnit.FromBase(baseValue);

        // Round to 6 decimal places
        convertedValue = Math.Round(convertedValue, 6);

        return new ConversionResult
        {
            FromUnit = fromUnitCode,
            ToUnit = toUnitCode,
            InputValue = value,
            ConvertedValue = convertedValue
        };
    }
}
