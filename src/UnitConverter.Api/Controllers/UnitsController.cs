using Microsoft.AspNetCore.Mvc;
using UnitConverter.Api.Contracts.Responses;
using UnitConverter.Application.Exceptions;
using UnitConverter.Application.Interfaces;
using UnitConverter.Domain.Enums;
using UnitConverter.Domain.Models;

namespace UnitConverter.Api.Controllers;

/// <summary>
/// Provides endpoints for querying available units.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class UnitsController : ControllerBase
{
    private readonly IUnitRepository _unitRepository;

    /// <summary>
    /// Initializes a new instance of the UnitsController class.
    /// </summary>
    /// <param name="unitRepository">The unit repository.</param>
    public UnitsController(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository;
    }

    /// <summary>
    /// Gets all supported units, optionally filtered by category.
    /// </summary>
    /// <param name="category">Optional unit category to filter by (case-insensitive).</param>
    /// <returns>A list of supported units.</returns>
    /// <response code="200">Returns the list of units.</response>
    /// <response code="400">Invalid category value.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UnitResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetUnits([FromQuery] string? category = null)
    {
        IEnumerable<UnitDefinition> units;

        if (!string.IsNullOrEmpty(category))
        {
            if (!Enum.TryParse<UnitCategory>(category, ignoreCase: true, out var parsedCategory))
            {
                return BadRequest(new { detail = $"Invalid category '{category}'. Valid categories are: {string.Join(", ", Enum.GetNames(typeof(UnitCategory)))}" });
            }

            units = _unitRepository.GetByCategory(parsedCategory);
        }
        else
        {
            units = _unitRepository.GetAll();
        }

        var response = units.Select(u => new UnitResponse
        {
            Code = u.Code,
            DisplayName = u.DisplayName,
            Category = u.Category.ToString()
        }).ToList();

        return Ok(response);
    }
}
