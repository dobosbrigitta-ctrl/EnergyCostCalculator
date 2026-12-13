using Microsoft.AspNetCore.Mvc;
using EnergyCostCalculator.DTOs;
using EnergyCostCalculator.Services;

namespace EnergyCostCalculator.Controllers;

// Defines the API controller for energy cost calculations.
[ApiController]
[Route("api/[controller]")]
public class EnergyCostController : ControllerBase
{
    // Provides access to the energy cost calculation service.
    private readonly EnergyCostService _energyCostService;

    // Initializes the controller with the required energy cost service.
    public EnergyCostController(EnergyCostService energyCostService)
    {
        _energyCostService = energyCostService;
    }

    // Handles HTTP POST requests for calculating energy costs.
    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] CalculateCostRequest request)
    {
        // Checks whether a valid energy type has been provided.
        if (request.EnergyType is not { } energyType)
        {
            // Returns HTTP 400 Bad Request if the energy type is missing.
            return BadRequest("EnergyType is required.");
        }

        try
        {
            // Calls the service to calculate the energy cost.
            var response = _energyCostService.Calculate(
                request.CountryCode,
                energyType,
                request.ConsumptionKwh);

            // Returns HTTP 200 OK with the calculation result.
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            // Returns HTTP 404 Not Found if no matching tariff exists.
            return NotFound(ex.Message);
        }
    }
}

