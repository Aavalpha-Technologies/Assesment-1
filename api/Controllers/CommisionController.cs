using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Services;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private readonly CommissionCalculatorService _service;

        public CommisionController(CommissionCalculatorService service)
        {
            _service = service;
        }

        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [HttpPost]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = _service.Calculate(request);
            return Ok(result);
        }
    }
}
