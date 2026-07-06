using FluentValidation;
using System.Text.Json.Serialization;
using UnitConverter.Api.Contracts.Requests;
using UnitConverter.Api.Middleware;
using UnitConverter.Api.Validation;
using UnitConverter.Application.Interfaces;
using UnitConverter.Application.Services;
using UnitConverter.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Add Swagger/OpenAPI
builder.Services.AddOpenApi();

// Add application services
builder.Services.AddScoped<IUnitConversionService, UnitConversionService>();
builder.Services.AddSingleton<IUnitRepository, InMemoryUnitRepository>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<ConvertRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.MapOpenApi();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
