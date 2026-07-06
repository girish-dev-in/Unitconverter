using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConverter.Api.Contracts.Requests;
using UnitConverter.Api.Contracts.Responses;

namespace UnitConverter.Api.Tests;

public class ConversionsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ConversionsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Convert_ValidRequest_Returns200WithCorrectResult()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new ConvertRequest { FromUnit = "m", ToUnit = "ft", Value = 10m };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/conversions", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ConvertResponse>();
        Assert.NotNull(result);
        Assert.Equal("m", result.FromUnit);
        Assert.Equal("ft", result.ToUnit);
        Assert.Equal(10m, result.InputValue);
        Assert.True(Math.Abs(result.ConvertedValue - 32.8084m) < 0.001m);
    }

    [Fact]
    public async Task Convert_MissingFromUnit_Returns400()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new ConvertRequest { FromUnit = "", ToUnit = "ft", Value = 10m };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/conversions", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Convert_UnknownUnitCode_Returns400()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new ConvertRequest { FromUnit = "xyz", ToUnit = "ft", Value = 10m };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/conversions", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("unit", content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetUnits_NoFilter_Returns200WithAllUnits()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/units");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<List<UnitResponse>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetUnits_FilterByLength_Returns200WithLengthUnitsOnly()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/units?category=Length");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<List<UnitResponse>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, unit => Assert.Equal("Length", unit.Category));
    }

    [Fact]
    public async Task GetCategories_Returns200WithAllCategories()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/categories");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<List<string>>();
        Assert.NotNull(result);
        Assert.Contains("Length", result);
        Assert.Contains("Temperature", result);
        Assert.Contains("Weight", result);
    }
}
