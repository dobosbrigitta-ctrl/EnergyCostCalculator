using EnergyCostCalculator.Models;
using System.Linq;

namespace EnergyCostCalculator.Services;

public class EnergyCostService
{
    private readonly IReadOnlyList<TariffConfiguration> _tariffs;

    public EnergyCostService(IReadOnlyList<TariffConfiguration> tariffs)
    {
        _tariffs = tariffs;
    }
    public TariffConfiguration? GetTariff(string countryCode, EnergyType energyType)
{
    return _tariffs.FirstOrDefault(t =>
        t.CountryCode == countryCode &&
        t.EnergyType == energyType);
}
public decimal CalculateCost(decimal consumptionKwh, TariffConfiguration tariff)
{
    return consumptionKwh * tariff.PricePerKwh;
}
}