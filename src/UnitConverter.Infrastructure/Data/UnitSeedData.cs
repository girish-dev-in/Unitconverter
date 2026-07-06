using UnitConverter.Domain.Enums;
using UnitConverter.Domain.Models;

namespace UnitConverter.Infrastructure.Data;

/// <summary>
/// Provides seed data for all supported units.
/// </summary>
public static class UnitSeedData
{
    /// <summary>
    /// Gets the complete set of seed units for all categories.
    /// </summary>
    /// <returns>A read-only list of unit definitions.</returns>
    public static IReadOnlyList<UnitDefinition> GetSeedUnits()
    {
        return new List<UnitDefinition>
        {
            // Length units (base = Meter)
            new()
            {
                Code = "m",
                DisplayName = "Meter",
                Category = UnitCategory.Length,
                ToBaseFactor = 1m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "km",
                DisplayName = "Kilometer",
                Category = UnitCategory.Length,
                ToBaseFactor = 1000m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "cm",
                DisplayName = "Centimeter",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.01m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "mm",
                DisplayName = "Millimeter",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.001m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "ft",
                DisplayName = "Foot",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.3048m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "in",
                DisplayName = "Inch",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.0254m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "yd",
                DisplayName = "Yard",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.9144m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "mi",
                DisplayName = "Mile",
                Category = UnitCategory.Length,
                ToBaseFactor = 1609.344m,
                ToBaseOffset = 0m
            },

            // Weight units (base = Kilogram)
            new()
            {
                Code = "kg",
                DisplayName = "Kilogram",
                Category = UnitCategory.Weight,
                ToBaseFactor = 1m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "g",
                DisplayName = "Gram",
                Category = UnitCategory.Weight,
                ToBaseFactor = 0.001m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "mg",
                DisplayName = "Milligram",
                Category = UnitCategory.Weight,
                ToBaseFactor = 0.000001m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "lb",
                DisplayName = "Pound",
                Category = UnitCategory.Weight,
                ToBaseFactor = 0.45359237m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "oz",
                DisplayName = "Ounce",
                Category = UnitCategory.Weight,
                ToBaseFactor = 0.028349523125m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "t",
                DisplayName = "Metric Ton",
                Category = UnitCategory.Weight,
                ToBaseFactor = 1000m,
                ToBaseOffset = 0m
            },

            // Temperature units (base = Celsius)
            // For Celsius: baseValue = (value * 1) + 0
            new()
            {
                Code = "C",
                DisplayName = "Celsius",
                Category = UnitCategory.Temperature,
                ToBaseFactor = 1m,
                ToBaseOffset = 0m
            },
            // For Fahrenheit: C = (F - 32) / 1.8
            // So to convert F to base (Celsius): baseValue = (F - 32) / 1.8 = F * (1/1.8) - 32/1.8
            // Therefore: ToBaseFactor = 1/1.8 ≈ 0.5555556, ToBaseOffset = -32/1.8 ≈ -17.7777778
            new()
            {
                Code = "F",
                DisplayName = "Fahrenheit",
                Category = UnitCategory.Temperature,
                ToBaseFactor = 0.5555555555555556m, // 1/1.8
                ToBaseOffset = -17.7777777777777778m // -32/1.8
            },
            // For Kelvin: K = C + 273.15
            // So to convert K to base (Celsius): baseValue = K - 273.15
            // Therefore: ToBaseFactor = 1, ToBaseOffset = -273.15
            new()
            {
                Code = "K",
                DisplayName = "Kelvin",
                Category = UnitCategory.Temperature,
                ToBaseFactor = 1m,
                ToBaseOffset = -273.15m
            }
        }.AsReadOnly();
    }
}
