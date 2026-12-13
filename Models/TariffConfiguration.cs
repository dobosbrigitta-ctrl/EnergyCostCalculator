namespace EnergyCostCalculator.Models;

// Represents the energy tariff configuration for a specific country and energy type.
public class TariffConfiguration
{
    // The two-letter country code associated with the tariff (e.g. FI, NO).
    public string CountryCode { get; set; } = string.Empty;

    // The type of energy to which the tariff applies (e.g. Electricity, Gas).
    public EnergyType EnergyType { get; set; }

    // The price of one kilowatt-hour of energy.
    public decimal PricePerKwh { get; set; }

    // The currency used for the tariff (e.g. EUR, NOK).
    public string Currency { get; set; } = string.Empty;
}