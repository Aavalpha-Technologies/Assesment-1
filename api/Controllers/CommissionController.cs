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
        public CommissionController(ICommissionService commissionService) { 
            _commisssionService = commissionService;
        }

        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            var validationError = CommissionRequestValidator.Validate(calculationRequest);
            if (validationError != null)
            {
                return BadRequest(new { error = validationError });
            }
            var result = _commisssionService.Calculate(calculationRequest);
            return Ok(new { message = "Results fetched successfully",result });
        }
    }
}
