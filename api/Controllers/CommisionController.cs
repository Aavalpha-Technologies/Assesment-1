using AvalphaTechnologies.CommissionCalculator.DTO;
using AvalphaTechnologies.CommissionCalculator.Services;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {

        private readonly ICommissionService _services;



        public CommisionController(ICommissionService services)
        {
            _services = services;
        }


        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(400)]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest calculationRequest)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (calculationRequest.LocalSalesCount + calculationRequest.ForeignSalesCount > 100000)
            {
                return BadRequest(new { error = "Combined sales count is unrealistically high" });
            }

            var response = _services.Calculate(calculationRequest);

            return Ok(response);

        }
    }

}

