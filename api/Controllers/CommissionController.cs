using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Models.Commision.Responses;
using AvalphaTechnologies.CommissionCalculator.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommissionController : ControllerBase
    {
       
        private readonly IMediator _mediator;
        private readonly ILogger<CommissionController> _logger;
        public CommissionController(IMediator mediator, ILogger<CommissionController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost]
        [Route("calculate")]
        public async Task<IActionResult> Calculate([FromBody] CommissionCalculationRequest request)
        {
            try
            {
               var response  = await _mediator.Send(new CalculateCommissionQuery { ForeignSalesCount = request.ForeignSalesCount ,AverageSaleAmount =  request.AverageSaleAmount });
               return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { error = "An unexpected error occurred." });
            }
            
        }
    }



}
