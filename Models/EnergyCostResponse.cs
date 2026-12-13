namespace EnergyCostCalculator.Models;

// Represents the result of an energy cost calculation.
public class EnergyCostResponse
{
    // The two-letter country code used for the calculation.
    public string CountryCode { get; set; } = string.Empty;

    // The total energy consumption in kilowatt-hours.
    public decimal ConsumptionKwh { get; set; }

    // The price of one kilowatt-hour of energy.
    public decimal PricePerKwh { get; set; }

    // The calculated total energy cost.
    public decimal TotalCost { get; set; }

    // The currency used for the calculation (e.g. EUR, NOK).
    public string Currency { get; set; } = string.Empty;
}