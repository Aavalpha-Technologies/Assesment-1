using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Services;
using AvalphaTechnologies.CommissionCalculator.Validators;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _service;

        public CommissionController(ICommissionService service)
        {
            _service = service;
        }

        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
        {
            var error = CommissionRequestValidator.Validate(request);
            if (error != null)
                return BadRequest(new { error });

            var result = _service.Calculate(request);
            return Ok(result);
        }
    }
}
