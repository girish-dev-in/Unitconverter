using Microsoft.AspNetCore.Mvc;
using UnitConverter.Domain.Enums;

namespace UnitConverter.Api.Controllers;

/// <summary>
/// Provides endpoints for querying available unit categories.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class CategoriesController : ControllerBase
{
    /// <summary>
    /// Gets all supported unit categories.
    /// </summary>
    /// <returns>A list of category names.</returns>
    /// <response code="200">Returns the list of categories.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        var categories = Enum.GetNames(typeof(UnitCategory));
        return Ok(categories);
    }
}
