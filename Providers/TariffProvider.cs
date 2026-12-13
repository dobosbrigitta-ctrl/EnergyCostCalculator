using EnergyCostCalculator.Models;
using EnergyCostCalculator.Interfaces;

namespace EnergyCostCalculator.Providers;

public class TariffProvider : ITariffProvider
{
    // Stores the available energy tariffs.
    private readonly List<TariffConfiguration> _tariffs =
    [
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
        }
    ];

    // Finds a tariff matching the specified country and energy type.
    public TariffConfiguration? GetTariff(
        string countryCode,
        EnergyType energyType)
    {
        return _tariffs.FirstOrDefault(t =>
            t.CountryCode == countryCode &&
            t.EnergyType == energyType);
    }
}