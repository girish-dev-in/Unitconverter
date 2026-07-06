using UnitConverter.Application.Interfaces;
using UnitConverter.Domain.Enums;
using UnitConverter.Domain.Models;
using UnitConverter.Infrastructure.Data;

namespace UnitConverter.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IUnitRepository using seed data.
/// </summary>
public class InMemoryUnitRepository : IUnitRepository
{
    private readonly IReadOnlyList<UnitDefinition> _units;

    public InMemoryUnitRepository()
    {
        _units = UnitSeedData.GetSeedUnits();
    }

    /// <summary>
    /// Retrieves a unit definition by its code (case-insensitive).
    /// </summary>
    /// <param name="code">The unit code.</param>
    /// <returns>The unit definition, or null if not found.</returns>
    public UnitDefinition? GetByCode(string code)
    {
        return _units.FirstOrDefault(u => u.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Retrieves all available unit definitions.
    /// </summary>
    /// <returns>A collection of all unit definitions.</returns>
    public IEnumerable<UnitDefinition> GetAll()
    {
        return _units;
    }

    /// <summary>
    /// Retrieves unit definitions for a specific category.
    /// </summary>
    /// <param name="category">The unit category.</param>
    /// <returns>A collection of unit definitions in the specified category.</returns>
    public IEnumerable<UnitDefinition> GetByCategory(UnitCategory category)
    {
        return _units.Where(u => u.Category == category);
    }
}
