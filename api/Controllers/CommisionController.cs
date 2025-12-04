using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.CommissionCalculator.DTOs;
using AvalphaTechnologies.CommissionCalculator.Interfaces;
using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _commissionService;

        public CommissionController(ICommissionService commissionService)
        {
            _commissionService = commissionService;
        }

        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(400)]
        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required." });

            if (request.LocalSalesCount < 0 || request.ForeignSalesCount < 0 || request.AverageSaleAmount < 0)
                return BadRequest(new { error = "Values must be ≥ 0." });

            if (request.LocalSalesCount > 100000 || request.ForeignSalesCount > 100000 || request.AverageSaleAmount > 1000000)
                return BadRequest(new { error = "Values exceed sensible upper bounds." });

            try
            {
                var input = new CommissionInput
                {
                    LocalSalesCount = request.LocalSalesCount,
                    ForeignSalesCount = request.ForeignSalesCount,
                    AverageSaleAmount = request.AverageSaleAmount
                };

                var result = _commissionService.Calculate(input);

                var response = new CommissionCalculationResponse
                {
                    AvalphaTechnologiesCommissionAmount = result.AvalphaLocal + result.AvalphaForeign,
                    CompetitorCommissionAmount = result.CompetitorLocal + result.CompetitorForeign
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Internal server error: " + ex.Message });
            }
        }
    }
}
