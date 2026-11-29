using EnergyCostCalculator.Models;
using EnergyCostCalculator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<EnergyCostService>();
builder.Services.AddOpenApi();

List<TariffConfiguration> tariffs = new()
{
    new TariffConfiguration
    {
        CountryCode = "FI",
        EnergyType = EnergyType.Electricity,
        PricePerKwh = 0.12m,
        Currency = "EUR"
    },
    new TariffConfiguration
    {
        CountryCode = "NO",
        EnergyType = EnergyType.Electricity,
        PricePerKwh = 0.15m,
        Currency = "NOK"
    },
    new TariffConfiguration
    {
        CountryCode = "FI",
        EnergyType = EnergyType.Gas,
        PricePerKwh = 0.08m,
        Currency = "EUR"
    }
};

builder.Services.AddSingleton<IReadOnlyList<TariffConfiguration>>(tariffs.AsReadOnly());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();