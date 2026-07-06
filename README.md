# Unit Converter API

## Overview

A production-quality ASP.NET Core Web API for converting numerical values between units of measurement (length, temperature, weight/mass). The API provides a clean, scalable abstraction over unit conversions using a base-unit + factor/offset strategy that supports hundreds of units without requiring per-pair conversion logic.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022 (or Visual Studio Code with C# extension)

## Running Locally

### Build and Restore Dependencies
```bash
dotnet restore
dotnet build
```

### Run the API
```bash
dotnet run --project src/UnitConverter.Api
```

The API will start on `http://localhost:5000` (or `https://localhost:5001`).

**Swagger UI** is available at `/swagger` for interactive API exploration.

### Running Tests
```bash
dotnet test
```

This runs all unit tests in the `tests/` folder.

## Example Requests

### Successful Conversion
Convert 10 meters to feet:
```bash
curl -X POST "http://localhost:5000/api/v1/conversions" \
  -H "Content-Type: application/json" \
  -d '{"fromUnit":"m","toUnit":"ft","value":10}'
```

Response:
```json
{
  "fromUnit": "m",
  "toUnit": "ft",
  "inputValue": 10,
  "convertedValue": 32.8084
}
```

### Error Case - Unknown Unit
```bash
curl -X POST "http://localhost:5000/api/v1/conversions" \
  -H "Content-Type: application/json" \
  -d '{"fromUnit":"xyz","toUnit":"m","value":10}'
```

Response (400 Bad Request):
```json
{
  "type": "https://api.example.com/errors/unit-not-found",
  "title": "Unit Not Found",
  "status": 400,
  "detail": "Unit code 'xyz' is not recognized."
}
```

### Query Available Units
```bash
curl "http://localhost:5000/api/v1/units"
```

### Filter Units by Category
```bash
curl "http://localhost:5000/api/v1/units?category=Length"
```

### List All Categories
```bash
curl "http://localhost:5000/api/v1/categories"
```

## Architecture & Design Decisions

### Layered Architecture

The solution follows a clean, multi-layer architecture:

- **Domain** (`UnitConverter.Domain`): Pure POCOs and enums with zero external dependencies.
  - `UnitCategory`: Enum for length, temperature, and weight categories.
  - `UnitDefinition`: Model for units with factor/offset for linear conversions.
  - `ConversionResult`: Model for conversion operation results.

- **Application** (`UnitConverter.Application`): Business logic layer.
  - `IUnitRepository`: Interface for unit data access.
  - `IUnitConversionService`: Interface for conversion operations.
  - `UnitConversionService`: Orchestrates conversions using the repository and domain models.
  - Custom exceptions for domain-specific errors.

- **Infrastructure** (`UnitConverter.Infrastructure`): Data access and external service implementations.
  - `InMemoryUnitRepository`: In-memory repository backed by seed data (singleton lifetime).
  - `UnitSeedData`: Static seed data for all supported units.

- **API** (`UnitConverter.Api`): HTTP layer with ASP.NET Core controllers.
  - Three controllers: `ConversionsController`, `UnitsController`, `CategoriesController`.
  - Request/response contracts for type safety and documentation.
  - FluentValidation for request validation.
  - Global exception handling middleware for consistent error responses.
  - Swagger/OpenAPI documentation enabled.

### Conversion Strategy: Base Unit + Factor/Offset

Each unit category has a designated **base unit**:
- **Length**: Meter
- **Weight**: Kilogram
- **Temperature**: Celsius

All conversions follow this formula:
- **To base**: `baseValue = (value * ToBaseFactor) + ToBaseOffset`
- **From base**: `value = (baseValue - ToBaseOffset) / ToBaseFactor`

This approach scales elegantly. Adding a new unit only requires specifying its factor/offset to the base, without new logic for converting between every pair. For example:
- Converting 10 meters to feet: 10 * 1 (to base) → 10 meters base → 10 / 0.3048 (from base) ≈ 32.81 feet.
- The same pipeline handles any two units in the same category.

### Temperature Handling

Temperature conversions include an **offset** because the Celsius/Fahrenheit relationship is affine (not purely linear):
- Celsius → Kelvin: `K = C + 273.15`
- Fahrenheit → Celsius: `C = (F - 32) / 1.8`

To fit the shared linear formula, Fahrenheit is configured with:
- `ToBaseFactor = 1/1.8 ≈ 0.5555556`
- `ToBaseOffset = -32/1.8 ≈ -17.7777778`

This ensures correct round-trips (e.g., 32°F → 0°C → 32°F).

### How to Add a New Unit

1. Open `src/UnitConverter.Infrastructure/Data/UnitSeedData.cs`.
2. Add a new `UnitDefinition` to the `GetSeedUnits()` list:
   ```csharp
   new()
   {
       Code = "dam",                    // Decameter
       DisplayName = "Decameter",
       Category = UnitCategory.Length,
       ToBaseFactor = 10m,              // 10 meters = 1 decameter
       ToBaseOffset = 0m
   }
   ```
3. Rebuild and restart the API. The unit is immediately available.

**No changes to the conversion engine are needed.**

### How to Add a New Category

1. Add the category to `src/UnitConverter.Domain/Enums/UnitCategory.cs`.
2. Add seed units for that category in `UnitSeedData.GetSeedUnits()`, designating one as the base unit (factor = 1, offset = 0).
3. Rebuild. The category is automatically available in all endpoints.

**The conversion engine requires no changes — it works for any category.**

### Why Not Use UnitsNet?

In production, adopting a mature library like [UnitsNet](https://github.com/angularsen/UnitsNet) would likely be preferable for comprehensive coverage and battle-tested conversions. This implementation was built from scratch to demonstrate:
- Clean architecture and layering.
- The mathematical elegance of the base-unit strategy.
- How to design a maintainable, testable API.

For a learning project or lightweight internal service, this custom implementation is ideal.

## Possible Future Improvements

- **Database Persistence**: Replace `InMemoryUnitRepository` with a database-backed implementation (e.g., Entity Framework Core with SQL Server or PostgreSQL).
- **Admin Endpoints**: Add endpoints to create, update, and delete units and categories (with appropriate authentication).
- **Rate Limiting**: Implement rate limiting to prevent abuse.
- **Versioning**: Extend the `/v1/` versioning strategy with header-based or URL-based versioning for future API revisions.
- **Caching**: Add response caching for frequently requested units or categories.
- **Observability**: Integrate structured logging, distributed tracing, and metrics (e.g., using Application Insights or OpenTelemetry).
- **Localization**: Support for displaying unit names in different languages.
- **Batch Conversions**: Endpoint to perform multiple conversions in a single request.
- **Historical Conversions**: Log and replay past conversions for audit trails.

## License

This project is provided as-is for educational and internal use.
