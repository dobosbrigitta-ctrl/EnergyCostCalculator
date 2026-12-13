using EnergyCostCalculator.Models;
using EnergyCostCalculator.Interfaces;

namespace EnergyCostCalculator.Services;

// Implements the energy cost calculation service.
public class EnergyCostService
{
    // Provides access to energy tariff configurations.
    private readonly ITariffProvider _tariffProvider;

    // Initializes the service with the required tariff provider.
    // Dependency injection supplies the ITariffProvider implementation.
    public EnergyCostService(ITariffProvider tariffProvider)
    {
        _tariffProvider = tariffProvider;
    }

    // Calculates the total energy cost based on the selected tariff.
    public EnergyCostResponse Calculate(
        string countryCode,       // The two-letter country code (e.g. FI, NO).
        EnergyType energyType,    // The type of energy (e.g. Electricity, Gas).
        decimal consumptionKwh)   // The energy consumption amount in kWh.
    {
        // Retrieves the tariff configuration for the specified country and energy type.
        var tariff = _tariffProvider.GetTariff(countryCode, energyType);

        // Checks whether a matching tariff configuration exists.
        if (tariff is null)
        {
            // Throws an exception if no matching tariff is found.
            throw new InvalidOperationException(
                $"No tariff found for country {countryCode} and energy type {energyType}.");
        }

        // Creates and returns the energy cost calculation result.
        return new EnergyCostResponse
        {
            CountryCode = countryCode,
            ConsumptionKwh = consumptionKwh,
            PricePerKwh = tariff.PricePerKwh,
            TotalCost = consumptionKwh * tariff.PricePerKwh,
            Currency = tariff.Currency
        };
    }
}