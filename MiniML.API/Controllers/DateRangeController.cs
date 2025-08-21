using Microsoft.AspNetCore.Mvc;
using MiniML.API.Models;
using MiniML.API.Services;

namespace MiniML.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DateRangeController : ControllerBase
{
    private readonly IDateRangeValidationService _dateRangeValidationService;
    private readonly ILogger<DateRangeController> _logger;

    public DateRangeController(IDateRangeValidationService dateRangeValidationService, ILogger<DateRangeController> logger)
    {
        _dateRangeValidationService = dateRangeValidationService;
        _logger = logger;
    }

    [HttpPost("validate-ranges")]
    public async Task<ActionResult<DateRangeValidationResponse>> ValidateDateRanges([FromBody] DateRangeValidationRequest request)
    {
        try
        {
            _logger.LogInformation("Validating date ranges: Training {TrainingStart}-{TrainingEnd}, Testing {TestingStart}-{TestingEnd}, Simulation {SimulationStart}-{SimulationEnd}",
                request.TrainingPeriod.StartDate, request.TrainingPeriod.EndDate,
                request.TestingPeriod.StartDate, request.TestingPeriod.EndDate,
                request.SimulationPeriod.StartDate, request.SimulationPeriod.EndDate);

            var result = await _dateRangeValidationService.ValidateDateRangesAsync(request);

            if (result.IsValid)
            {
                _logger.LogInformation("Date ranges validation successful");
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("Date ranges validation failed: {Message}", result.Message);
                return BadRequest(result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating date ranges");
            return StatusCode(500, new DateRangeValidationResponse
            {
                IsValid = false,
                Message = "An internal server error occurred while validating date ranges."
            });
        }
    }

    [HttpGet("health")]
    public ActionResult Health()
    {
        return Ok(new { Status = "Healthy", Service = "DateRange Validation", Timestamp = DateTime.UtcNow });
    }
}
