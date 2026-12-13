using EnergyCostCalculator.Models;

namespace EnergyCostCalculator.Interfaces;

// Defines the contract for retrieving energy tariff configurations.
public interface ITariffProvider
{
    // Retrieves the tariff configuration for the specified country and energy type.
    // Returns null if no matching tariff configuration is found.
    TariffConfiguration? GetTariff(
        string countryCode,    // The two-letter country code (e.g. FI, NO).
        EnergyType energyType  // The type of energy (e.g. Electricity, Gas).
    );
}