using UnitConverter.Application.Exceptions;
using UnitConverter.Application.Interfaces;
using UnitConverter.Application.Services;
using UnitConverter.Domain.Enums;
using UnitConverter.Domain.Models;

namespace UnitConverter.Application.Tests;

public class UnitConversionServiceTests
{
    private IUnitRepository CreateTestRepository()
    {
        var units = new List<UnitDefinition>
        {
            // Length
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
                Code = "ft",
                DisplayName = "Foot",
                Category = UnitCategory.Length,
                ToBaseFactor = 0.3048m,
                ToBaseOffset = 0m
            },

            // Weight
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
                Code = "lb",
                DisplayName = "Pound",
                Category = UnitCategory.Weight,
                ToBaseFactor = 0.45359237m,
                ToBaseOffset = 0m
            },

            // Temperature
            new()
            {
                Code = "C",
                DisplayName = "Celsius",
                Category = UnitCategory.Temperature,
                ToBaseFactor = 1m,
                ToBaseOffset = 0m
            },
            new()
            {
                Code = "F",
                DisplayName = "Fahrenheit",
                Category = UnitCategory.Temperature,
                ToBaseFactor = 0.5555555555555556m,
                ToBaseOffset = -17.7777777777777778m
            }
        };

        return new FakeUnitRepository(units);
    }

    [Fact]
    public void Convert_MeterToFoot_ReturnsCorrectValue()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("m", "ft", 10m);

        // Assert
        Assert.Equal("m", result.FromUnit);
        Assert.Equal("ft", result.ToUnit);
        Assert.Equal(10m, result.InputValue);
        Assert.Equal(32.808399m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_CelsiusToFahrenheit_ReturnsCorrectValue()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("C", "F", 0m);

        // Assert
        Assert.Equal("C", result.FromUnit);
        Assert.Equal("F", result.ToUnit);
        Assert.Equal(0m, result.InputValue);
        Assert.Equal(32m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_FahrenheitToCelsius_ReturnsCorrectValue()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("F", "C", 32m);

        // Assert
        Assert.Equal("F", result.FromUnit);
        Assert.Equal("C", result.ToUnit);
        Assert.Equal(32m, result.InputValue);
        Assert.Equal(0m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_BoilingPoint_212FEqualsCelsius100()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("F", "C", 212m);

        // Assert
        Assert.Equal(100m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_KilogramToPound_ReturnsCorrectValue()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("kg", "lb", 1m);

        // Assert
        Assert.Equal("kg", result.FromUnit);
        Assert.Equal("lb", result.ToUnit);
        Assert.Equal(1m, result.InputValue);
        Assert.Equal(2.204623m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_SameUnit_ReturnsInputUnchanged()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("m", "m", 42m);

        // Assert
        Assert.Equal(42m, result.ConvertedValue);
    }

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsUnitNotFoundException()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act & Assert
        var exception = Assert.Throws<UnitNotFoundException>(() => service.Convert("xyz", "m", 10m));
        Assert.Equal("xyz", exception.UnitCode);
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsUnitNotFoundException()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act & Assert
        var exception = Assert.Throws<UnitNotFoundException>(() => service.Convert("m", "xyz", 10m));
        Assert.Equal("xyz", exception.UnitCode);
    }

    [Fact]
    public void Convert_IncompatibleCategories_ThrowsIncompatibleUnitsException()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act & Assert
        var exception = Assert.Throws<IncompatibleUnitsException>(() => service.Convert("m", "kg", 10m));
        Assert.Equal("m", exception.FromUnitCode);
        Assert.Equal("kg", exception.ToUnitCode);
    }

    [Fact]
    public void Convert_CaseInsensitiveUnitCode_ResolvesCorrectly()
    {
        // Arrange
        var service = new UnitConversionService(CreateTestRepository());

        // Act
        var result = service.Convert("M", "FT", 10m);

        // Assert
        Assert.Equal(32.808399m, result.ConvertedValue);
    }
}

/// <summary>
/// Fake repository for testing.
/// </summary>
internal class FakeUnitRepository : IUnitRepository
{
    private readonly IReadOnlyList<UnitDefinition> _units;

    public FakeUnitRepository(IEnumerable<UnitDefinition> units)
    {
        _units = units.ToList().AsReadOnly();
    }

    public UnitDefinition? GetByCode(string code)
    {
        return _units.FirstOrDefault(u => u.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<UnitDefinition> GetAll()
    {
        return _units;
    }

    public IEnumerable<UnitDefinition> GetByCategory(UnitCategory category)
    {
        return _units.Where(u => u.Category == category);
    }
}
