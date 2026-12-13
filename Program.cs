using EnergyCostCalculator.Interfaces;
using EnergyCostCalculator.Providers;
using EnergyCostCalculator.Services;

// Creates the application builder and loads the application configuration.
var builder = WebApplication.CreateBuilder(args);

// Registers MVC controllers and configures JSON serialization.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializes enum values as strings instead of numeric values.
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        );
    });

// Registers the tariff provider as a singleton service.
builder.Services.AddSingleton<ITariffProvider, TariffProvider>();

// Registers the energy cost service with a scoped lifetime.
builder.Services.AddScoped<EnergyCostService>();

// Registers OpenAPI document generation services.
builder.Services.AddOpenApi();

// Builds the application.
var app = builder.Build();

// Maps the OpenAPI endpoint only in the development environment.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirects HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Enables authorization middleware.
app.UseAuthorization();

// Maps controller endpoints to HTTP routes.
app.MapControllers();

// Starts the application.
app.Run();