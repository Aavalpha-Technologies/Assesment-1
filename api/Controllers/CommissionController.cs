using avalpha.models.Requests;
using avalpha.models.Responses;
using avalpha.services.Interfaces;
using avalpha.validators;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _commisssionService;
        private readonly ILogger<CommissionController> _logger;
        public CommissionController(ICommissionService commissionService, ILogger<CommissionController> logger)
        {
            _commisssionService = commissionService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest calculationRequest)
        {
            _logger.LogInformation("Commission calculation request received {@Request}", calculationRequest);

            var validationError = CommissionRequestValidator.Validate(calculationRequest);
            if (validationError != null)
            {
                return BadRequest(new { error = validationError });
            }

            var result = _commisssionService.Calculate(calculationRequest);

            _logger.LogInformation("Commission calculation completed {@Response}", result);

            return Ok(result);
        }

    }
}
