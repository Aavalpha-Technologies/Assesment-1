using Microsoft.AspNetCore.Mvc;
using CommissionCalculator.Models;
using CommissionCalculator.Services;

namespace CommissionCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommissionController : ControllerBase
{
    private readonly ICommissionService _commissionService;
    private readonly ILogger<CommissionController> _logger;

    public CommissionController(
        ICommissionService commissionService,
        ILogger<CommissionController> logger)
    {
        _commissionService = commissionService;
        _logger = logger;
    }

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CommissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<CommissionResponse> CalculateCommission(
        [FromBody] CommissionRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var response = _commissionService.CalculateCommission(request);
            
            _logger.LogInformation(
                "Commission calculated successfully. Local: {LocalSales}, Foreign: {ForeignSales}, Avg: {AvgAmount}",
                request.LocalSalesCount, request.ForeignSalesCount, request.AverageSaleAmount);
            
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid commission calculation request");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating commission");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while calculating commission" });
        }
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}