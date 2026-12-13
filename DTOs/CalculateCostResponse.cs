using EnergyCostCalculator.Models;

namespace EnergyCostCalculator.DTOs;

// Defines the response model returned after an energy cost calculation.
public class CalculateCostResponse
{
    // The two-letter country code used for the calculation.
    public string CountryCode { get; set; } = string.Empty;

    // The type of energy used for the calculation.
    public EnergyType EnergyType { get; set; }

    // The total energy consumption in kilowatt-hours.
    public decimal ConsumptionKwh { get; set; }

    // The price of one kilowatt-hour of energy.
    public decimal PricePerKwh { get; set; }

    // The calculated total energy cost.
    public decimal TotalCost { get; set; }

    // The currency used for the calculated cost (e.g. EUR, NOK).
    public string Currency { get; set; } = string.Empty;
}