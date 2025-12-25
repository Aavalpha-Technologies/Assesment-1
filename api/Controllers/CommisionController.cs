using AvalphaTechnologies.CommissionCalculator.Model.DTO;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommissionController : ControllerBase
    {
        // Business rules
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        [HttpPost("calculate")]
        public ActionResult<CommissionResponseDto> Calculate(
            [FromBody] CommissionCalculationRequestDto request)
        {
            // Validation
            if (request.LocalSalesCount < 0 ||
                request.ForeignSalesCount < 0 ||
                request.AverageSaleAmount < 0)
            {
                return BadRequest("All inputs must be non-negative.");
            }

            if (request.LocalSalesCount > 1_000_000 ||
                request.ForeignSalesCount > 1_000_000)
            {
                return BadRequest("Sales count exceeds allowed limit.");
            }

            // Avalpha commission
            var avalphaLocal =
                request.LocalSalesCount * request.AverageSaleAmount * AvalphaLocalRate;

            var avalphaForeign =
                request.ForeignSalesCount * request.AverageSaleAmount * AvalphaForeignRate;

            // Competitor commission
            var competitorLocal =
                request.LocalSalesCount * request.AverageSaleAmount * CompetitorLocalRate;

            var competitorForeign =
                request.ForeignSalesCount * request.AverageSaleAmount * CompetitorForeignRate;

            var response = new CommissionResponseDto
            {
                Avalpha = new CommissionBreakdownDto
                {
                    Local = avalphaLocal,
                    Foreign = avalphaForeign,
                    Total = avalphaLocal + avalphaForeign
                },
                Competitor = new CommissionBreakdownDto
                {
                    Local = competitorLocal,
                    Foreign = competitorForeign,
                    Total = competitorLocal + competitorForeign
                }
            };

            return Ok(response);
        }
    }

    //public class CommissionCalculationRequest
    //{
    //    public int LocalSalesCount { get; set; }
    //    public int ForeignSalesCount { get; set; }
    //    public decimal AverageSaleAmount { get; set; }
    //}

    //public class CommissionCalculationResponse
    //{
    //    public decimal AvalphaTechnologiesCommissionAmount { get; set; }

    //    public decimal CompetitorCommissionAmount { get; set; }
    //}
}
