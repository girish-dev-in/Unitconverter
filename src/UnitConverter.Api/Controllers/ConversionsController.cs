using Microsoft.AspNetCore.Mvc;
using UnitConverter.Api.Contracts.Requests;
using UnitConverter.Api.Contracts.Responses;
using UnitConverter.Application.Interfaces;

namespace UnitConverter.Api.Controllers;

/// <summary>
/// Provides endpoints for performing unit conversions.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class ConversionsController : ControllerBase
{
    private readonly IUnitConversionService _conversionService;

    /// <summary>
    /// Initializes a new instance of the ConversionsController class.
    /// </summary>
    /// <param name="conversionService">The unit conversion service.</param>
    public ConversionsController(IUnitConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion request containing source unit, target unit, and value.</param>
    /// <returns>The conversion result with the converted value.</returns>
    /// <response code="200">Conversion successful.</response>
    /// <response code="400">Invalid request (missing fields, unknown units, or incompatible categories).</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConvertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConvertRequest request)
    {
        var result = _conversionService.Convert(request.FromUnit, request.ToUnit, request.Value);

        var response = new ConvertResponse
        {
            FromUnit = result.FromUnit,
            ToUnit = result.ToUnit,
            InputValue = result.InputValue,
            ConvertedValue = result.ConvertedValue
        };

        return Ok(response);
    }
}
