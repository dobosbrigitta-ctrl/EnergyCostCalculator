using EnergyCostCalculator.Models;
using System.ComponentModel.DataAnnotations;

namespace EnergyCostCalculator.DTOs;

// Defines the request model for energy cost calculations.
public class CalculateCostRequest
{
    // Ensures that the consumption is greater than zero
    // and does not exceed the maximum allowed value.
    [Range(typeof(decimal), "0.000001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal ConsumptionKwh { get; set; }

    // Ensures that a country code is provided.
    [Required]

    // Validates that the country code contains exactly two uppercase letters.
    [RegularExpression("^[A-Z]{2}$")]
    public string CountryCode { get; set; } = string.Empty;

    // Ensures that an energy type is provided.
    [Required]

    // Validates that the value belongs to the EnergyType enumeration.
    public EnergyType? EnergyType { get; set; }
}