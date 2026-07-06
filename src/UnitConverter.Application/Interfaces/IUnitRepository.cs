using UnitConverter.Domain.Enums;
using UnitConverter.Domain.Models;

namespace UnitConverter.Application.Interfaces;

/// <summary>
/// Repository interface for accessing unit definitions.
/// </summary>
public interface IUnitRepository
{
    /// <summary>
    /// Retrieves a unit definition by its code (case-insensitive).
    /// </summary>
    /// <param name="code">The unit code.</param>
    /// <returns>The unit definition, or null if not found.</returns>
    UnitDefinition? GetByCode(string code);

    /// <summary>
    /// Retrieves all available unit definitions.
    /// </summary>
    /// <returns>A collection of all unit definitions.</returns>
    IEnumerable<UnitDefinition> GetAll();

    /// <summary>
    /// Retrieves unit definitions for a specific category.
    /// </summary>
    /// <param name="category">The unit category.</param>
    /// <returns>A collection of unit definitions in the specified category.</returns>
    IEnumerable<UnitDefinition> GetByCategory(UnitCategory category);
}
