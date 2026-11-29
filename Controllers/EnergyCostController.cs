using Microsoft.AspNetCore.Mvc;
using EnergyCostCalculator.DTOs;
using EnergyCostCalculator.Services;

namespace EnergyCostCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnergyCostController : ControllerBase
{
    private readonly EnergyCostService _energyCostService;

    public EnergyCostController(EnergyCostService energyCostService)
    {
        _energyCostService = energyCostService;
    }

    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] CalculateCostRequest request)
    {
        var tariff = _energyCostService.GetTariff(
            request.CountryCode,
            request.EnergyType);

        if (tariff == null)
        {
            return NotFound("No tariff found for the requested country and energy type.");
        }

        var totalCost = _energyCostService.CalculateCost(
            request.ConsumptionKwh,
            tariff);

        var response = new CalculateCostResponse
        {
            CountryCode = request.CountryCode,
            ConsumptionKwh = request.ConsumptionKwh,
            PricePerKwh = tariff.PricePerKwh,
            TotalCost = totalCost,
            Currency = tariff.Currency
        };

        return Ok(response);
    }
}